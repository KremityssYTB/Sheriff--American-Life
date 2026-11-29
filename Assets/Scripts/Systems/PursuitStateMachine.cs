using UnityEngine;

namespace SheriffAmericanLife
{
    public enum PursuitStatus { Idle, Active, Searching, Terminated }

    /// <summary>
    /// Local single-player pursuit lifecycle for a fleeing traffic-stop subject.
    /// Coordinates state and safe termination; it is not a full pursuit AI.
    /// </summary>
    public sealed class PursuitStateMachine : MonoBehaviour
    {
        [SerializeField] private float visualContactLostDistance = 100f;
        [SerializeField] private float visualContactRegainedDistance = 75f;
        [SerializeField] private float searchTimeoutSeconds = 12f;
        [SerializeField] private float maximumPursuitSeconds = 120f;

        private CountyTrafficVehicleAgent subject;
        private Transform pursuingUnit;
        private CountyDutyState dutyState;
        private float startedAt;
        private float lostContactAt = -1f;

        public PursuitStatus Status { get; private set; } = PursuitStatus.Idle;
        public string LatestMessage { get; private set; } = "No active pursuit.";
        public float ElapsedSeconds => Status == PursuitStatus.Idle ? 0f : Mathf.Max(0f, Time.time - startedAt);
        public float SubjectDistance => subject != null && pursuingUnit != null
            ? Vector3.Distance(subject.transform.position, pursuingUnit.position) : -1f;
        public bool IsInProgress => Status == PursuitStatus.Active || Status == PursuitStatus.Searching;

        public bool Begin(CountyTrafficVehicleAgent target, Transform unit, CountyDutyState duty)
        {
            if (IsInProgress || target == null || unit == null || duty == null || !duty.IsOnDuty)
                return false;
            TrafficStopDriverBehavior behavior = target.GetComponent<TrafficStopDriverBehavior>();
            if (behavior == null || behavior.Disposition != TrafficDriverDisposition.Fleeing)
                return false;

            subject = target;
            pursuingUnit = unit;
            dutyState = duty;
            startedAt = Time.time;
            lostContactAt = -1f;
            Status = PursuitStatus.Active;
            LatestMessage = "Fleeing driver is evading the traffic stop. Maintain visual contact.";
            return true;
        }

        private void Update()
        {
            if (!IsInProgress) return;
            if (subject == null || !subject.isActiveAndEnabled ||
                pursuingUnit == null || !pursuingUnit.gameObject.activeInHierarchy)
            {
                Terminate("Pursuit ended: subject or patrol unit is no longer available.");
                return;
            }
            if (dutyState == null || !dutyState.IsOnDuty)
            {
                Terminate("Pursuit ended: unit is no longer on duty.");
                return;
            }
            if (ElapsedSeconds >= Mathf.Clamp(maximumPursuitSeconds, 15f, 300f))
            {
                Terminate("Pursuit ended at the configured safety time limit.");
                return;
            }
            if (subject.IsPulledOver)
            {
                Terminate("Subject stopped. Continue with the traffic-stop procedure.");
                return;
            }

            float distance = SubjectDistance;
            if (Status == PursuitStatus.Active && distance > Mathf.Max(30f, visualContactLostDistance))
            {
                Status = PursuitStatus.Searching;
                lostContactAt = Time.time;
                LatestMessage = "Visual contact lost. Begin a limited search; do not assume the subject's location.";
                return;
            }
            if (Status == PursuitStatus.Searching)
            {
                if (distance >= 0f && distance <= Mathf.Max(20f, visualContactRegainedDistance))
                {
                    Status = PursuitStatus.Active;
                    lostContactAt = -1f;
                    LatestMessage = "Visual contact regained. Pursuit active.";
                    return;
                }
                if (lostContactAt >= 0f && Time.time - lostContactAt >= Mathf.Clamp(searchTimeoutSeconds, 3f, 30f))
                    Terminate("Pursuit terminated: subject was not located before the search timeout.");
            }
        }

        public void Terminate(string reason)
        {
            if (!IsInProgress) return;
            Status = PursuitStatus.Terminated;
            LatestMessage = string.IsNullOrWhiteSpace(reason) ? "Pursuit terminated." : reason.Trim();
            lostContactAt = -1f;
        }

        public void Reset()
        {
            subject = null;
            pursuingUnit = null;
            dutyState = null;
            startedAt = 0f;
            lostContactAt = -1f;
            Status = PursuitStatus.Idle;
            LatestMessage = "No active pursuit.";
        }
    }
}