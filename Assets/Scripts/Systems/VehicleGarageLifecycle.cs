using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Profile-backed spawn/return lifecycle for the registered starter vehicle.
    /// Fails closed while no validated drivable prefab is assigned.
    /// </summary>
    public sealed class VehicleGarageLifecycle : MonoBehaviour
    {
        private const string StarterVehicleId = "PLAYER_STARTER_SEDAN";
        private VehiclePrefabReadinessGate readinessGate;
        private VehicleOwnershipBook ownershipBook;
        private ResidentialGarageSlot garageSlot;
        private GameObject spawnedVehicle;
        private Transform ignoredActor;
        private readonly Collider[] clearanceBuffer = new Collider[32];

        public bool HasSpawnedVehicle => spawnedVehicle != null;
        public GameObject SpawnedVehicle => spawnedVehicle;
        public bool CanSpawn
        {
            get
            {
                VehicleOwnershipRecord record = ownershipBook != null
                    ? ownershipBook.Find(StarterVehicleId) : null;
                return readinessGate != null && readinessGate.IsReady &&
                    garageSlot != null && record != null && record.isPlayerOwned &&
                    record.isStored && spawnedVehicle == null;
            }
        }

        public string Status
        {
            get
            {
                if (readinessGate == null || !readinessGate.IsReady)
                    return readinessGate != null ? readinessGate.Status : "Vehicle readiness gate unavailable.";
                VehicleOwnershipRecord record = ownershipBook != null
                    ? ownershipBook.Find(StarterVehicleId) : null;
                if (record == null || !record.isPlayerOwned) return "Starter vehicle ownership record unavailable.";
                if (spawnedVehicle != null) return "Starter vehicle is currently spawned.";
                if (!record.isStored) return "Vehicle registry says the starter vehicle is already out.";
                if (garageSlot == null) return "Home garage slot unavailable.";
                return "Starter vehicle can be spawned.";
            }
        }

        public void Configure(VehiclePrefabReadinessGate gate, VehicleOwnershipBook ownership,
            ResidentialGarageSlot slot, Transform actorToIgnore = null)
        {
            readinessGate = gate;
            ownershipBook = ownership;
            garageSlot = slot;
            ignoredActor = actorToIgnore;
        }

        public bool TrySpawn(out string reason)
        {
            reason = Status;
            if (!CanSpawn) return false;

            GameObject prefab = readinessGate.CandidatePrefab;
            if (prefab == null) return false;

            Vector3 spawnPosition = garageSlot.transform.position + Vector3.up * 0.05f;
            Quaternion spawnRotation = garageSlot.transform.rotation;
            Vector3 clearanceCenter = garageSlot.transform.position + Vector3.up * 1.35f;
            Vector3 halfExtents = new Vector3(2.2f, 1.1f, 4.2f);
            int overlapCount = Physics.OverlapBoxNonAlloc(clearanceCenter, halfExtents,
                clearanceBuffer, spawnRotation, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < overlapCount; i++)
            {
                Collider hit = clearanceBuffer[i];
                if (hit == null) continue;
                if (ignoredActor != null &&
                    (hit.transform == ignoredActor || hit.transform.IsChildOf(ignoredActor)))
                    continue;
                reason = "Driveway spawn area is obstructed.";
                return false;
            }
            if (overlapCount >= clearanceBuffer.Length)
            {
                reason = "Driveway clearance could not be verified safely.";
                return false;
            }

            GameObject instance = Instantiate(prefab, spawnPosition, spawnRotation);
            if (instance == null)
            {
                reason = "Vehicle prefab could not be instantiated.";
                return false;
            }

            if (!ownershipBook.SetStored(StarterVehicleId, false))
            {
                Destroy(instance);
                reason = "Vehicle registry save failed; spawn was cancelled.";
                return false;
            }

            OwnedVehicleUsageTracker usageTracker = instance.GetComponent<OwnedVehicleUsageTracker>();
            if (usageTracker == null) usageTracker = instance.AddComponent<OwnedVehicleUsageTracker>();
            usageTracker.Configure(ownershipBook, StarterVehicleId);

            instance.SetActive(true);
            spawnedVehicle = instance;
            reason = "Starter vehicle spawned.";
            return true;
        }

        public bool TryReturn(out string reason)
        {
            reason = "No spawned starter vehicle is available to return.";
            if (spawnedVehicle == null || garageSlot == null || ownershipBook == null)
                return false;

            if (!garageSlot.IsInRange(spawnedVehicle.transform.position))
            {
                reason = "Bring the starter vehicle back to its home driveway.";
                return false;
            }

            if (!ownershipBook.SetStored(StarterVehicleId, true))
            {
                reason = "Vehicle registry save failed; vehicle remains spawned.";
                return false;
            }

            Destroy(spawnedVehicle);
            spawnedVehicle = null;
            reason = "Starter vehicle returned to the home garage.";
            return true;
        }

        private void OnDestroy()
        {
            if (spawnedVehicle != null)
            {
                if (ownershipBook != null)
                    ownershipBook.SetStored(StarterVehicleId, true);
                Destroy(spawnedVehicle);
                spawnedVehicle = null;
            }
        }
    }
}
