using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>Persists odometer, fuel use, and gradual condition wear for an owned drivable vehicle.</summary>
    public sealed class OwnedVehicleUsageTracker : MonoBehaviour
    {
        private VehicleOwnershipBook ownershipBook;
        private string vehicleId;
        private Vector3 lastPosition;
        private float pendingDistanceKm;
        private float fuelDistanceRemainderKm;
        private float conditionDistanceRemainderKm;
        private bool initialized;

        public void Configure(VehicleOwnershipBook book, string ownedVehicleId)
        {
            ownershipBook = book;
            vehicleId = ownedVehicleId;
            lastPosition = transform.position;
            initialized = true;
        }

        private void FixedUpdate()
        {
            if (ownershipBook == null || string.IsNullOrWhiteSpace(vehicleId)) return;
            Vector3 current = transform.position;
            if (!initialized)
            {
                lastPosition = current;
                initialized = true;
                return;
            }

            Vector3 delta = current - lastPosition;
            lastPosition = current;
            delta.y = 0f;
            float travelledKm = delta.magnitude / 1000f;
            if (float.IsNaN(travelledKm) || float.IsInfinity(travelledKm) || travelledKm <= 0f)
                return;

            pendingDistanceKm += travelledKm;
            if (pendingDistanceKm >= 0.1f) FlushUsage();
        }

        private void FlushUsage()
        {
            if (pendingDistanceKm <= 0f || ownershipBook == null) return;
            float fuelDistance = fuelDistanceRemainderKm + pendingDistanceKm;
            float conditionDistance = conditionDistanceRemainderKm + pendingDistanceKm;
            int fuelUsed = Mathf.FloorToInt(fuelDistance / 15f);
            int conditionLoss = Mathf.FloorToInt(conditionDistance / 30f);

            if (!ownershipBook.RecordDrivingUsage(vehicleId, pendingDistanceKm, fuelUsed, conditionLoss))
                return;

            fuelDistanceRemainderKm = fuelDistance - fuelUsed * 15f;
            conditionDistanceRemainderKm = conditionDistance - conditionLoss * 30f;
            pendingDistanceKm = 0f;
        }

        public void RecordImpact(float relativeImpactSpeed)
        {
            if (ownershipBook == null || string.IsNullOrWhiteSpace(vehicleId) ||
                float.IsNaN(relativeImpactSpeed) || float.IsInfinity(relativeImpactSpeed))
                return;

            int conditionLoss = relativeImpactSpeed >= 18f ? 3 :
                relativeImpactSpeed >= 10f ? 2 :
                relativeImpactSpeed >= 6f ? 1 : 0;
            if (conditionLoss > 0)
                ownershipBook.RecordDrivingUsage(vehicleId, 0f, 0, conditionLoss);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision != null)
                RecordImpact(collision.relativeVelocity.magnitude);
        }

        private void OnDisable()
        {
            FlushUsage();
        }

        private void OnDestroy()
        {
            FlushUsage();
        }
    }
}
