using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Basic waypoint-driven civilian traffic vehicle with Rigidbody collision reporting.
    /// Designed as a lightweight mobile greybox system, not final driving AI.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CountyTrafficVehicleAgent : MonoBehaviour
    {
        [SerializeField] private Transform[] route;
        [SerializeField] private float targetSpeed = 9f;
        [SerializeField] private float acceleration = 5f;
        [SerializeField] private float braking = 8f;
        [SerializeField] private float steeringRate = 95f;
        [SerializeField] private float waypointRadius = 7f;
        [SerializeField] private float collisionReportSpeed = 3.5f;
        [SerializeField] private WorldIncidentReporter incidentReporter;
        [SerializeField] private TrafficSignalController trafficSignal;
        [SerializeField] private bool eastWestRoad = true;
        [SerializeField] private Vector3 stopLinePosition;
        [SerializeField] private float stopLineDistance = 12f;

        [Header("Optional Four-Way Stop")]
        [SerializeField] private CountyFourWayStopController fourWayStop;
        [SerializeField] private CountyIntersectionRules.Approach stopApproach;
        [SerializeField] private CountyIntersectionRules.Movement stopMovement;
        [SerializeField] private Vector3 stopClearancePosition;
        [SerializeField] private Vector3 pedestrianStopLinePosition;
        [SerializeField] private float stopDetectionDistance = 12f;
        [SerializeField] private float stopPositionTolerance = 2.8f;
        [SerializeField] private float frontBumperOffset = 2.1f;
        [SerializeField] private float stoppedSpeedThreshold = 0.25f;
        [SerializeField] private float minimumStopDwellSeconds = 1.25f;
        [Header("Traffic Following")]
        [SerializeField] private float minimumFollowingDistance = 2.5f;
        [SerializeField] private float followingTimeHeadway = 1.35f;
        [SerializeField] private float followingDetectionDistance = 18f;
        [SerializeField] private float followingProbeRadius = 0.75f;
        [SerializeField] private float minimumObstacleClearance = 2.5f;
        [SerializeField] private bool emergencyVehicle;
        private static readonly RaycastHit[] FollowingHits = new RaycastHit[16];
        private static readonly RaycastHit[] AvoidanceHits = new RaycastHit[12];
        private static readonly Collider[] LaneClearanceHits = new Collider[24];
        [Header("Lane Change Avoidance")]
        [SerializeField] private float avoidanceProbeDistance = 8f;
        [SerializeField] private float laneChangeOffset = 2.7f;
        [SerializeField] private float laneChangeLookAhead = 5.5f;
        private bool stopRegistered;
        private bool hasStopReservation;
        private float activeAvoidanceOffset;
        private float avoidanceHoldUntil;
        private bool trafficStopRequested;
        private bool pulledOver;
        private bool emergencyYieldRequested;
        private Vector3 emergencyYieldPosition;
        private float emergencyYieldDuration = 4f;
        private float emergencyYieldStartedAt;
        private float emergencyYieldStopUntil;
        private Vector3 trafficStopPosition;
        private float evasionUntil;
        private TrafficStopDriverBehavior driverBehavior;
        public bool IsPulledOver => pulledOver;
        public bool HasActiveTrafficStop => trafficStopRequested;
        private float stopDwellStartedAt;

        private Rigidbody body;
        private int waypointIndex;
        private float nextCollisionReportTime;
        private const float CollisionCooldown = 20f;

        public void Configure(Transform[] waypoints, WorldIncidentReporter reporter, float speed,
            TrafficSignalController signal = null, bool isEastWest = true, Vector3 stopLine = default)
        {
            route = waypoints;
            incidentReporter = reporter;
            targetSpeed = Mathf.Max(2f, speed);
            trafficSignal = signal;
            eastWestRoad = isEastWest;
            stopLinePosition = stopLine;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 1150f;
            body.drag = .12f;
            body.angularDrag = 2.5f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void ConfigureEmergencyVehicle(bool enabled)
        {
            emergencyVehicle = enabled;
            if (stopRegistered && fourWayStop != null)
                fourWayStop.RegisterStoppedVehicle(GetInstanceID(), stopApproach,
                    stopMovement, stopDwellStartedAt, emergencyVehicle);
        }

        public void ConfigureFourWayStop(CountyFourWayStopController controller,
            CountyIntersectionRules.Approach approach, CountyIntersectionRules.Movement movement,
            Vector3 stopLine, Vector3 clearancePosition, Vector3 crosswalkStopLine)
        {
            fourWayStop = controller;
            stopApproach = approach;
            stopMovement = movement;
            stopLinePosition = stopLine;
            stopClearancePosition = clearancePosition;
            pedestrianStopLinePosition = crosswalkStopLine;
            stopRegistered = false;
            hasStopReservation = false;
            stopDwellStartedAt = 0f;
        }

        public bool RequestTrafficStop(Vector3 shoulderPosition)
        {
            if (body == null) body = GetComponent<Rigidbody>();
            if (body == null || trafficStopRequested) return false;
            trafficStopPosition = shoulderPosition;
            trafficStopPosition.y = transform.position.y;
            trafficStopRequested = true;
            pulledOver = false;
            driverBehavior = GetComponent<TrafficStopDriverBehavior>();
            evasionUntil = driverBehavior != null ? Time.time + driverBehavior.InitialEvasionSeconds : Time.time;
            body.WakeUp();
            return true;
        }

        public bool RequestEmergencyYield(Vector3 shoulderPosition, float holdSeconds = 4f)
        {
            if (body == null) body = GetComponent<Rigidbody>();
            if (body == null || trafficStopRequested || emergencyYieldRequested) return false;
            shoulderPosition.y = transform.position.y;
            Vector3 clearanceCenter = shoulderPosition + Vector3.up * .8f;
            int count = Physics.OverlapBoxNonAlloc(clearanceCenter, new Vector3(1.1f,.7f,2.1f),
                LaneClearanceHits, transform.rotation, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            if (count >= LaneClearanceHits.Length) return false;
            for (int i = 0; i < count; i++)
            {
                Collider hit = LaneClearanceHits[i];
                if (hit == null || hit.isTrigger || hit.attachedRigidbody == body ||
                    hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                if (hit.bounds.max.y < transform.position.y + .2f) continue;
                return false;
            }
            emergencyYieldPosition = shoulderPosition;
            emergencyYieldDuration = Mathf.Clamp(holdSeconds, 2f, 10f);
            emergencyYieldStartedAt = Time.time;
            emergencyYieldStopUntil = 0f;
            emergencyYieldRequested = true;
            body.WakeUp();
            return true;
        }

        public void ResumeTraffic()
        {
            trafficStopRequested = false;
            emergencyYieldRequested = false;
            emergencyYieldStopUntil = 0f;
            pulledOver = false;
            evasionUntil = 0f;
            if (driverBehavior != null) driverBehavior.ResetStop();
            if (body != null) body.WakeUp();
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            if (trafficStopRequested)
            {
                ProcessTrafficStop();
                return;
            }
            if (emergencyYieldRequested)
            {
                ProcessEmergencyYield();
                return;
            }
            if (route == null || route.Length == 0) return;
            Transform target = route[waypointIndex];
            if (target == null) { AdvanceWaypoint(); return; }

            Vector3 routeTarget = target.position;
            if (TryGetObstacleAvoidanceOffset(out float avoidanceOffset))
                routeTarget += transform.right * avoidanceOffset;

            Vector3 flatDirection = routeTarget - transform.position;
            flatDirection.y = 0f;
            bool waitingAtFourWayStopLine = fourWayStop != null && !hasStopReservation && waypointIndex == 0;
            if (flatDirection.sqrMagnitude <= waypointRadius * waypointRadius && !waitingAtFourWayStopLine)
            {
                AdvanceWaypoint();
                return;
            }

            Vector3 direction = flatDirection.normalized;
            float angle = Vector3.SignedAngle(transform.forward, direction, Vector3.up);
            Quaternion desired = Quaternion.LookRotation(direction, Vector3.up);
            body.MoveRotation(Quaternion.RotateTowards(body.rotation, desired,
                steeringRate * Time.fixedDeltaTime));

            float currentSpeed = Vector3.Dot(body.velocity, transform.forward);
            float speedError = targetSpeed - currentSpeed;
            float followingSpeedLimit = CalculateFollowingSpeedLimit(currentSpeed);
            speedError = Mathf.Min(speedError, followingSpeedLimit - currentSpeed);
            Vector3 toStopLine = stopLinePosition - transform.position;
            toStopLine.y = 0f;
            float distanceToLine = Vector3.Dot(toStopLine, transform.forward);
            bool approachingLine = trafficSignal != null && distanceToLine > 0f && distanceToLine < stopLineDistance;
            if (approachingLine && !trafficSignal.CanProceed(eastWestRoad))
                speedError = -Mathf.Max(0f, currentSpeed);

            if (fourWayStop != null && !hasStopReservation && fourWayStop.IsPedestrianConflictActive)
            {
                float crosswalkDistance = Vector3.Dot(pedestrianStopLinePosition - transform.position, transform.forward);
                if (crosswalkDistance > 0f && crosswalkDistance <= 18f)
                {
                    float crosswalkStopOffset = frontBumperOffset + 0.5f;
                    float safeCrosswalkSpeed = Mathf.Sqrt(2f * braking * Mathf.Max(0f, crosswalkDistance - crosswalkStopOffset));
                    speedError = Mathf.Min(speedError, safeCrosswalkSpeed - currentSpeed);
                    if (crosswalkDistance <= crosswalkStopOffset && Mathf.Abs(currentSpeed) <= stoppedSpeedThreshold)
                        speedError = -Mathf.Max(0f, currentSpeed);
                }
            }

            if (fourWayStop != null && !hasStopReservation)
            {
                float stopDistance = Vector3.Dot(stopLinePosition - transform.position, transform.forward);
                if (stopRegistered && !hasStopReservation &&
                    (stopDistance < -0.5f || Mathf.Abs(currentSpeed) > stoppedSpeedThreshold * 2f))
                {
                    // A vehicle that rolls forward again must lose its queued arrival.
                    fourWayStop.RemoveVehicle(GetInstanceID());
                    stopRegistered = false;
                    stopDwellStartedAt = 0f;
                }

                if (stopDistance > 0f && stopDistance <= stopDetectionDistance)
                {
                    float safeApproachSpeed = Mathf.Sqrt(2f * braking * Mathf.Max(0f, stopDistance - stopPositionTolerance));
                    speedError = Mathf.Min(speedError, safeApproachSpeed - currentSpeed);
                    if (stopDistance <= stopPositionTolerance && Mathf.Abs(currentSpeed) <= stoppedSpeedThreshold)
                    {
                        if (!stopRegistered)
                        {
                            fourWayStop.RegisterStoppedVehicle(GetInstanceID(), stopApproach, stopMovement, Time.time, emergencyVehicle);
                            stopRegistered = true;
                            stopDwellStartedAt = Time.time;
                        }

                        bool completedStopDwell = Time.time - stopDwellStartedAt >= minimumStopDwellSeconds;
                        if (completedStopDwell)
                            hasStopReservation = fourWayStop.TryAcquireIntersection(GetInstanceID());

                        if (!hasStopReservation) speedError = -Mathf.Max(0f, currentSpeed);
                    }
                }
            }

            if (hasStopReservation &&
                Vector3.Distance(transform.position, stopClearancePosition) <= waypointRadius)
            {
                fourWayStop.ReleaseIntersection(GetInstanceID());
                fourWayStop = null;
                hasStopReservation = false;
                stopRegistered = false;
            }
            if (Mathf.Abs(angle) > 65f) speedError = Mathf.Min(speedError, 0f);
            if (speedError >= 0f)
                body.AddForce(transform.forward * Mathf.Min(acceleration, speedError * 2f), ForceMode.Acceleration);
            else
                body.AddForce(-transform.forward * Mathf.Min(braking, -speedError * 2f), ForceMode.Acceleration);

            Vector3 lateral = Vector3.Project(body.velocity, transform.right);
            body.AddForce(-lateral * 1.8f, ForceMode.Acceleration);
        }

        private void ProcessEmergencyYield()
        {
            if (emergencyYieldStopUntil <= 0f && Time.time - emergencyYieldStartedAt > 6f)
            {
                emergencyYieldRequested = false;
                body.WakeUp();
                return;
            }
            if (emergencyYieldStopUntil > 0f && Time.time >= emergencyYieldStopUntil)
            {
                emergencyYieldRequested = false;
                emergencyYieldStopUntil = 0f;
                body.WakeUp();
                return;
            }

            Vector3 offset = emergencyYieldPosition - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            float currentSpeed = Vector3.Dot(body.velocity, transform.forward);
            if (distance > .35f)
            {
                Quaternion desired = Quaternion.LookRotation(offset.normalized, Vector3.up);
                body.MoveRotation(Quaternion.RotateTowards(body.rotation, desired,
                    steeringRate * Time.fixedDeltaTime));
            }

            float desiredSpeed = distance > 1.4f
                ? Mathf.Min(4f, Mathf.Sqrt(2f * braking * Mathf.Max(0f, distance - 1.4f)))
                : 0f;
            float speedError = desiredSpeed - currentSpeed;
            if (speedError >= 0f)
                body.AddForce(transform.forward * Mathf.Min(acceleration, speedError * 2f), ForceMode.Acceleration);
            else
                body.AddForce(-transform.forward * Mathf.Min(braking, -speedError * 2f), ForceMode.Acceleration);

            Vector3 lateral = Vector3.Project(body.velocity, transform.right);
            body.AddForce(-lateral * 2.2f, ForceMode.Acceleration);
            if (distance <= 1.4f && Mathf.Abs(currentSpeed) <= .35f)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.Sleep();
                if (emergencyYieldStopUntil <= 0f)
                    emergencyYieldStopUntil = Time.time + emergencyYieldDuration;
            }
        }

        private void ProcessTrafficStop()
        {
            if (Time.time < evasionUntil)
            {
                // A fleeing driver makes one brief, bounded attempt to leave before the stop AI takes over.
                body.AddForce(transform.forward * acceleration * 1.2f, ForceMode.Acceleration);
                return;
            }

            Vector3 offset = trafficStopPosition - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            float currentSpeed = Vector3.Dot(body.velocity, transform.forward);

            if (distance > 0.35f)
            {
                Vector3 direction = offset.normalized;
                Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
                body.MoveRotation(Quaternion.RotateTowards(
                    body.rotation, desiredRotation, steeringRate * Time.fixedDeltaTime));
            }

            float desiredSpeed = distance > 1.4f
                ? Mathf.Min(4.5f, Mathf.Sqrt(2f * braking * Mathf.Max(0f, distance - 1.4f)))
                : 0f;
            float speedError = desiredSpeed - currentSpeed;

            if (speedError >= 0f)
                body.AddForce(transform.forward * Mathf.Min(acceleration, speedError * 2f), ForceMode.Acceleration);
            else
                body.AddForce(-transform.forward * Mathf.Min(braking, -speedError * 2f), ForceMode.Acceleration);

            Vector3 lateral = Vector3.Project(body.velocity, transform.right);
            body.AddForce(-lateral * 2.2f, ForceMode.Acceleration);

            if (distance <= 1.4f && Mathf.Abs(currentSpeed) <= 0.35f)
            {
                pulledOver = true;
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.Sleep();
            }
        }

        private bool TryGetObstacleAvoidanceOffset(out float offset)
        {
            offset = 0f;
            if (body == null || fourWayStop != null) return false;

            Vector3 toStopLine = stopLinePosition - transform.position;
            toStopLine.y = 0f;
            float distanceToStopLine = Vector3.Dot(toStopLine, transform.forward);
            if (trafficSignal != null && distanceToStopLine > 0f &&
                distanceToStopLine < stopLineDistance * 1.5f)
                return false;

            Vector3 origin = transform.position + Vector3.up * .65f + transform.forward * 2.1f;
            int hitCount = Physics.SphereCastNonAlloc(origin, .85f, transform.forward,
                AvoidanceHits, avoidanceProbeDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = AvoidanceHits[i].collider;
                if (hit == null || hit.isTrigger || hit.attachedRigidbody == body ||
                    hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                if (hit.GetComponentInParent<CountyTrafficVehicleAgent>() == this) continue;
                if (hit.bounds.max.y < transform.position.y + .2f) continue;
                nearestDistance = Mathf.Min(nearestDistance, AvoidanceHits[i].distance);
            }
            if (float.IsPositiveInfinity(nearestDistance) || nearestDistance > avoidanceProbeDistance)
            {
                if (Time.time < avoidanceHoldUntil && Mathf.Abs(activeAvoidanceOffset) > .1f)
                {
                    offset = activeAvoidanceOffset;
                    return true;
                }
                activeAvoidanceOffset = 0f;
                return false;
            }

            float rightOffset = laneChangeOffset;
            float leftOffset = -laneChangeOffset;
            bool rightClear = IsLaneOffsetClear(rightOffset);
            bool leftClear = IsLaneOffsetClear(leftOffset);
            if (!rightClear && !leftClear) return false;

            bool preferRight = (GetInstanceID() & 1) == 0;
            offset = rightClear && leftClear
                ? (preferRight ? rightOffset : leftOffset)
                : (rightClear ? rightOffset : leftOffset);
            activeAvoidanceOffset = offset;
            avoidanceHoldUntil = Time.time + 1.5f;
            return true;
        }

        private bool IsLaneOffsetClear(float offset)
        {
            Vector3 center = transform.position + transform.forward * laneChangeLookAhead +
                transform.right * offset + Vector3.up * .8f;
            int count = Physics.OverlapBoxNonAlloc(center, new Vector3(1.05f,.7f,2.1f),
                LaneClearanceHits, transform.rotation, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            if (count >= LaneClearanceHits.Length) return false;
            for (int i = 0; i < count; i++)
            {
                Collider hit = LaneClearanceHits[i];
                if (hit == null || hit.isTrigger || hit.attachedRigidbody == body ||
                    hit.transform == transform || hit.transform.IsChildOf(transform))
                    continue;
                if (hit.bounds.max.y < transform.position.y + .2f) continue;
                return false;
            }
            return true;
        }

        private float CalculateFollowingSpeedLimit(float currentSpeed)
        {
            Vector3 origin = transform.position + Vector3.up * 0.6f + transform.forward * 2.2f;
            int hitCount = Physics.SphereCastNonAlloc(origin, followingProbeRadius, transform.forward,
                FollowingHits, followingDetectionDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            float nearestGap = float.PositiveInfinity;

            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = FollowingHits[i].collider;
                if (hitCollider == null || hitCollider.isTrigger ||
                    hitCollider.attachedRigidbody == body) continue;

                CountyTrafficVehicleAgent other =
                    hitCollider.GetComponentInParent<CountyTrafficVehicleAgent>();
                if (other != null && other == this) continue;

                Vector3 toObstacle = hitCollider.bounds.center - transform.position;
                toObstacle.y = 0f;
                if (toObstacle.sqrMagnitude > 0.01f &&
                    Vector3.Dot(toObstacle.normalized, transform.forward) < 0.65f) continue;

                // Ignore low ground geometry; retain vehicles and raised/static road obstructions.
                if (other == null && hitCollider.bounds.max.y < transform.position.y + 0.2f)
                    continue;

                float clearance = other != null ? minimumFollowingDistance : minimumObstacleClearance;
                float gap = Mathf.Max(0f, FollowingHits[i].distance - clearance);
                nearestGap = Mathf.Min(nearestGap, gap);
            }

            if (float.IsPositiveInfinity(nearestGap)) return targetSpeed;

            float availableGap = nearestGap;
            float timeHeadwayLimit = availableGap / Mathf.Max(0.25f, followingTimeHeadway);
            float brakingLimit = Mathf.Sqrt(2f * braking * availableGap);
            return Mathf.Min(targetSpeed, timeHeadwayLimit, brakingLimit);
        }

        private void AdvanceWaypoint()
        {
            if (route == null || route.Length == 0) return;
            waypointIndex = (waypointIndex + 1) % route.Length;
        }

        private void OnDisable()
        {
            if (fourWayStop != null) fourWayStop.RemoveVehicle(GetInstanceID());
        }

        private void OnCollisionEnter(Collision collision)
        {
            CountyTrafficVehicleAgent other = collision.collider.GetComponentInParent<CountyTrafficVehicleAgent>();
            if (other == null || other == this || GetInstanceID() > other.GetInstanceID()) return;
            if (Time.time < nextCollisionReportTime || incidentReporter == null) return;

            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < collisionReportSpeed) return;

            nextCollisionReportTime = Time.time + CollisionCooldown;
            other.nextCollisionReportTime = nextCollisionReportTime;
            Vector3 point = collision.contactCount > 0
                ? collision.GetContact(0).point : (transform.position + other.transform.position) * .5f;

            incidentReporter.Report(WorldIncidentType.VehicleCollision,
                "Traffic collision: two county vehicles collided. Estimated impact speed " +
                impactSpeed.ToString("0.0") + " m/s. Injuries unknown.",
                "Two civilian drivers; identities and injury status unconfirmed.", point);
        }
    }
}
