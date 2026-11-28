using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    public enum DeputyEquipmentSlot
    {
        Radio,
        Flashlight,
        Restraints,
        Medical,
        BodyCamera,
        ProtectiveVest
    }

    [Serializable]
    public sealed class EquipmentCatalogItem
    {
        public string itemId;
        public string displayName;
        public DeputyEquipmentSlot slot;
    }

    [Serializable]
    public sealed class EquipmentLoadoutEntry
    {
        public DeputyEquipmentSlot slot;
        public string itemId;
    }

    [Serializable]
    public sealed class DeputyEquipmentProfile
    {
        public int schemaVersion = 1;
        public List<string> ownedItemIds = new List<string>();
        public List<EquipmentLoadoutEntry> loadout = new List<EquipmentLoadoutEntry>();
    }

    /// <summary>Profile-scoped inventory/loadout metadata. No gear models, weapons, or animations are created here.</summary>
    public sealed class DeputyEquipmentBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public DeputyEquipmentProfile profile = new DeputyEquipmentProfile();
        }

        private const int SaveVersion = 1;
        private const string SaveFileName = "deputy-equipment.json";

        private static readonly EquipmentCatalogItem[] Catalog =
        {
            new EquipmentCatalogItem { itemId = "radio_standard", displayName = "Standard Radio", slot = DeputyEquipmentSlot.Radio },
            new EquipmentCatalogItem { itemId = "flashlight_standard", displayName = "Standard Flashlight", slot = DeputyEquipmentSlot.Flashlight },
            new EquipmentCatalogItem { itemId = "restraints_standard", displayName = "Handcuffs", slot = DeputyEquipmentSlot.Restraints },
            new EquipmentCatalogItem { itemId = "medical_basic", displayName = "Basic First Aid Kit", slot = DeputyEquipmentSlot.Medical },
            new EquipmentCatalogItem { itemId = "bodycam_standard", displayName = "Body Camera", slot = DeputyEquipmentSlot.BodyCamera },
            new EquipmentCatalogItem { itemId = "vest_standard", displayName = "Protective Vest", slot = DeputyEquipmentSlot.ProtectiveVest }
        };

        private DeputyEquipmentProfile profile = new DeputyEquipmentProfile();
        private CountyDutyState dutyState;

        public DeputyEquipmentProfile Profile => profile;
        public IReadOnlyList<EquipmentCatalogItem> AvailableCatalog => Catalog;
        public event Action EquipmentChanged;

        private void Awake()
        {
            dutyState = FindObjectOfType<CountyDutyState>();
            Load();
        }

        public void ConfigureDutyState(CountyDutyState state) => dutyState = state;

        public EquipmentCatalogItem FindCatalogItem(string itemId)
        {
            foreach (EquipmentCatalogItem item in Catalog)
                if (item != null && item.itemId == itemId) return item;
            return null;
        }

        public string GetEquippedItemId(DeputyEquipmentSlot slot)
        {
            EquipmentLoadoutEntry entry = profile.loadout.Find(item => item != null && item.slot == slot);
            return entry != null ? entry.itemId : string.Empty;
        }

        public bool GrantItem(string itemId)
        {
            if (FindCatalogItem(itemId) == null || profile.ownedItemIds.Contains(itemId)) return false;
            profile.ownedItemIds.Add(itemId);
            Save();
            EquipmentChanged?.Invoke();
            return true;
        }

        public bool SetEquipped(DeputyEquipmentSlot slot, string itemId)
        {
            if (dutyState != null && dutyState.IsOnDuty) return false;
            EquipmentCatalogItem item = FindCatalogItem(itemId);
            if (item == null || item.slot != slot || !profile.ownedItemIds.Contains(itemId)) return false;

            EquipmentLoadoutEntry entry = profile.loadout.Find(value => value != null && value.slot == slot);
            if (entry == null)
            {
                entry = new EquipmentLoadoutEntry { slot = slot };
                profile.loadout.Add(entry);
            }
            if (entry.itemId == itemId) return true;
            entry.itemId = itemId;
            Save();
            EquipmentChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(string itemId)
        {
            if (dutyState != null && dutyState.IsOnDuty) return false;
            if (!profile.ownedItemIds.Remove(itemId)) return false;
            profile.loadout.RemoveAll(item => item != null && item.itemId == itemId);
            Save();
            EquipmentChanged?.Invoke();
            return true;
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data))
            {
                CreateDefaultProfile();
                Save();
                return;
            }
            if (data.version != SaveVersion || data.profile == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Deputy equipment save has an unsupported format; starting with the default loadout.");
                CreateDefaultProfile();
                Save();
                return;
            }

            profile = data.profile;
            if (profile.ownedItemIds == null) profile.ownedItemIds = new List<string>();
            if (profile.loadout == null) profile.loadout = new List<EquipmentLoadoutEntry>();
            profile.ownedItemIds.RemoveAll(id => FindCatalogItem(id) == null);
            profile.loadout.RemoveAll(entry => entry == null ||
                FindCatalogItem(entry.itemId) == null ||
                FindCatalogItem(entry.itemId).slot != entry.slot ||
                !profile.ownedItemIds.Contains(entry.itemId));
            if (profile.ownedItemIds.Count == 0)
            {
                CreateDefaultProfile();
                Save();
            }
        }

        private void CreateDefaultProfile()
        {
            profile = new DeputyEquipmentProfile();
            foreach (EquipmentCatalogItem item in Catalog)
            {
                profile.ownedItemIds.Add(item.itemId);
                profile.loadout.Add(new EquipmentLoadoutEntry
                {
                    slot = item.slot,
                    itemId = item.itemId
                });
            }
        }

        private void Save()
        {
            LocalJsonSave.TrySave(SaveFileName, new SaveData { profile = profile });
        }
    }
}