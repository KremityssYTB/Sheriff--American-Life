using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class VehicleOwnershipRecord
    {
        public string vehicleId;
        public string displayName;
        public string ownershipType;
        public string garageId;
        public bool isPlayerOwned;
        public bool isStored;
        public string registeredAt;
    }

    /// <summary>Profile-scoped vehicle ownership and garage metadata; it does not spawn or render vehicles.</summary>
    public sealed class VehicleOwnershipBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public List<VehicleOwnershipRecord> records = new List<VehicleOwnershipRecord>();
        }

        private const int SaveVersion = 1;
        private const string SaveFileName = "vehicle-ownership.json";
        private readonly List<VehicleOwnershipRecord> records = new List<VehicleOwnershipRecord>();

        public IReadOnlyList<VehicleOwnershipRecord> Records => records;
        public int PlayerOwnedVehicleCount => records.FindAll(item => item != null && item.isPlayerOwned).Count;
        public event Action VehiclesChanged;

        private void Awake()
        {
            Load();
            EnsureStarterRecords();
        }

        public VehicleOwnershipRecord Find(string vehicleId)
        {
            return records.Find(item => item != null && item.vehicleId == vehicleId);
        }

        public bool RegisterVehicle(string vehicleId, string displayName, string ownershipType,
            string garageId, bool isPlayerOwned, bool isStored)
        {
            if (string.IsNullOrWhiteSpace(vehicleId) || string.IsNullOrWhiteSpace(displayName) ||
                string.IsNullOrWhiteSpace(ownershipType) || string.IsNullOrWhiteSpace(garageId) ||
                Find(vehicleId) != null) return false;

            var record = new VehicleOwnershipRecord
            {
                vehicleId = vehicleId.Trim(),
                displayName = displayName.Trim(),
                ownershipType = ownershipType.Trim(),
                garageId = garageId.Trim(),
                isPlayerOwned = isPlayerOwned,
                isStored = isStored,
                registeredAt = DateTime.UtcNow.ToString("o")
            };
            records.Add(record);
            if (!Save())
            {
                records.Remove(record);
                return false;
            }
            VehiclesChanged?.Invoke();
            return true;
        }

        public bool SetStored(string vehicleId, bool stored)
        {
            VehicleOwnershipRecord record = Find(vehicleId);
            if (record == null || !record.isPlayerOwned || record.isStored == stored) return false;
            bool previous = record.isStored;
            record.isStored = stored;
            if (!Save())
            {
                record.isStored = previous;
                return false;
            }
            VehiclesChanged?.Invoke();
            return true;
        }

        private void EnsureStarterRecords()
        {
            bool changed = false;
            if (Find("PLAYER_STARTER_SEDAN") == null)
            {
                records.Add(new VehicleOwnershipRecord
                {
                    vehicleId = "PLAYER_STARTER_SEDAN",
                    displayName = "Starter Sedan (Placeholder)",
                    ownershipType = "Player Owned",
                    garageId = "OCALA_STARTER_HOME",
                    isPlayerOwned = true,
                    isStored = true,
                    registeredAt = DateTime.UtcNow.ToString("o")
                });
                changed = true;
            }
            if (Find("MARION_PATROL_SUV") == null)
            {
                records.Add(new VehicleOwnershipRecord
                {
                    vehicleId = "MARION_PATROL_SUV",
                    displayName = "Marion County Sheriff Patrol SUV",
                    ownershipType = "Department Fleet",
                    garageId = "MARION_SHERIFF_STATION",
                    isPlayerOwned = false,
                    isStored = false,
                    registeredAt = DateTime.UtcNow.ToString("o")
                });
                changed = true;
            }
            if (changed) Save();
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data)) return;
            if (data.version != SaveVersion || data.records == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Vehicle ownership save has an unsupported format; rebuilding the starter garage registry.");
                return;
            }
            records.Clear();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (VehicleOwnershipRecord record in data.records)
            {
                if (record == null || string.IsNullOrWhiteSpace(record.vehicleId) ||
                    string.IsNullOrWhiteSpace(record.displayName) ||
                    string.IsNullOrWhiteSpace(record.ownershipType) ||
                    string.IsNullOrWhiteSpace(record.garageId) || !seen.Add(record.vehicleId))
                    continue;
                records.Add(record);
            }
        }

        private bool Save()
        {
            return LocalJsonSave.TrySave(SaveFileName, new SaveData { records = records });
        }
    }
}