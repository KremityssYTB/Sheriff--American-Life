using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    public enum DeputyAppearanceSlot
    {
        Uniform,
        Shirt,
        Trousers,
        Boots,
        Headwear,
        Badge
    }

    public enum DeputyRole
    {
        PatrolDeputy,
        Supervisor,
        Detective
    }

    [Serializable]
    public sealed class AppearanceCatalogOption
    {
        public string optionId;
        public string displayName;
        public DeputyAppearanceSlot slot;
        public string departmentId;
        public DeputyRole role;
        public bool available;
    }

    [Serializable]
    public sealed class AppearanceSelection
    {
        public DeputyAppearanceSlot slot;
        public string optionId;
    }

    [Serializable]
    public sealed class DeputyAppearanceProfile
    {
        public int schemaVersion = 1;
        public string departmentId = "MARION_COUNTY_SHERIFF";
        public DeputyRole role = DeputyRole.PatrolDeputy;
        public List<AppearanceSelection> selections = new List<AppearanceSelection>();
    }

    /// <summary>Profile-scoped appearance metadata. It does not create or render character clothing assets.</summary>
    public sealed class DeputyAppearanceBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public DeputyAppearanceProfile profile = new DeputyAppearanceProfile();
        }

        private const int SaveVersion = 1;
        private const string SaveFileName = "deputy-appearance.json";
        private const string MarionDepartmentId = "MARION_COUNTY_SHERIFF";

        private static readonly AppearanceCatalogOption[] Catalog =
        {
            new AppearanceCatalogOption { optionId = "marion_patrol_uniform", displayName = "Marion County Patrol Uniform", slot = DeputyAppearanceSlot.Uniform, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "marion_lightweight_patrol_uniform", displayName = "Marion Lightweight Patrol Uniform", slot = DeputyAppearanceSlot.Uniform, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "tan_patrol_shirt", displayName = "Tan Patrol Shirt", slot = DeputyAppearanceSlot.Shirt, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "short_sleeve_tan_patrol_shirt", displayName = "Short-Sleeve Tan Patrol Shirt", slot = DeputyAppearanceSlot.Shirt, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "dark_patrol_trousers", displayName = "Dark Patrol Trousers", slot = DeputyAppearanceSlot.Trousers, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "black_duty_boots", displayName = "Black Duty Boots", slot = DeputyAppearanceSlot.Boots, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "marion_sheriff_cap", displayName = "Marion Sheriff Cap", slot = DeputyAppearanceSlot.Headwear, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "marion_sheriff_campaign_hat", displayName = "Marion Sheriff Campaign Hat", slot = DeputyAppearanceSlot.Headwear, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true },
            new AppearanceCatalogOption { optionId = "marion_sheriff_badge", displayName = "Marion Sheriff Badge", slot = DeputyAppearanceSlot.Badge, departmentId = MarionDepartmentId, role = DeputyRole.PatrolDeputy, available = true }
        };

        private DeputyAppearanceProfile profile = new DeputyAppearanceProfile();
        private CountyDutyState dutyState;
        private DepartmentSelectionManager departmentManager;

        public DeputyAppearanceProfile Profile => profile;
        public IReadOnlyList<AppearanceCatalogOption> AvailableCatalog => Catalog;
        public event Action AppearanceChanged;

        private void Awake()
        {
            dutyState = FindObjectOfType<CountyDutyState>();
            departmentManager = GetComponent<DepartmentSelectionManager>();
            Load();
            if (departmentManager != null)
                departmentManager.DepartmentChanged += HandleDepartmentChanged;
        }

        private void OnDestroy()
        {
            if (departmentManager != null)
                departmentManager.DepartmentChanged -= HandleDepartmentChanged;
        }

        public void ConfigureDutyState(CountyDutyState state) => dutyState = state;

        public bool SetRole(DeputyRole role)
        {
            if (IsOnDuty() || role != DeputyRole.PatrolDeputy) return false;
            DeputyRole previousRole = profile.role;
            profile.role = role;
            if (!Save())
            {
                profile.role = previousRole;
                return false;
            }
            AppearanceChanged?.Invoke();
            return true;
        }

        public bool SetAppearance(DeputyAppearanceSlot slot, string optionId)
        {
            if (IsOnDuty()) return false;
            AppearanceCatalogOption option = FindOption(optionId);
            if (option == null || !option.available || option.slot != slot ||
                option.departmentId != profile.departmentId || option.role != profile.role)
                return false;

            AppearanceSelection selection = profile.selections.Find(item => item != null && item.slot == slot);
            bool created = selection == null;
            if (created)
            {
                selection = new AppearanceSelection { slot = slot };
                profile.selections.Add(selection);
            }
            string previousOptionId = selection.optionId;
            selection.optionId = optionId;
            if (!Save())
            {
                if (created) profile.selections.Remove(selection);
                else selection.optionId = previousOptionId;
                return false;
            }
            AppearanceChanged?.Invoke();
            return true;
        }

        public string GetSelectedAppearance(DeputyAppearanceSlot slot)
        {
            AppearanceSelection selection = profile.selections.Find(item => item != null && item.slot == slot);
            AppearanceCatalogOption option = selection != null ? FindOption(selection.optionId) : null;
            return option != null ? option.displayName : "Not selected";
        }

        public string GetSelectedOptionId(DeputyAppearanceSlot slot)
        {
            AppearanceSelection selection = profile.selections.Find(item => item != null && item.slot == slot);
            return selection != null ? selection.optionId : string.Empty;
        }

        private bool IsOnDuty()
        {
            return dutyState != null && dutyState.IsOnDuty;
        }

        private void HandleDepartmentChanged(DepartmentProfile department)
        {
            if (department == null) return;
            profile.departmentId = department.departmentId;
            profile.role = DeputyRole.PatrolDeputy;
            profile.selections.Clear();
            ApplyDefaultAppearance();
            Save();
            AppearanceChanged?.Invoke();
        }

        private AppearanceCatalogOption FindOption(string optionId)
        {
            foreach (AppearanceCatalogOption option in Catalog)
                if (option != null && option.optionId == optionId) return option;
            return null;
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data))
            {
                ApplyDefaultAppearance();
                Save();
                return;
            }
            if (data.version != SaveVersion || data.profile == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Deputy appearance save has an unsupported format; using the default patrol appearance.");
                profile = new DeputyAppearanceProfile();
                ApplyDefaultAppearance();
                Save();
                return;
            }

            profile = data.profile;
            if (profile.selections == null) profile.selections = new List<AppearanceSelection>();
            profile.selections.RemoveAll(selection =>
            {
                if (selection == null) return true;
                AppearanceCatalogOption option = FindOption(selection.optionId);
                return option == null || !option.available || option.slot != selection.slot ||
                    option.departmentId != profile.departmentId || option.role != profile.role;
            });
            if (profile.departmentId != MarionDepartmentId || profile.role != DeputyRole.PatrolDeputy)
            {
                profile.departmentId = MarionDepartmentId;
                profile.role = DeputyRole.PatrolDeputy;
                profile.selections.Clear();
            }
            ApplyMissingDefaults();
            Save();
        }

        private void ApplyDefaultAppearance()
        {
            profile = new DeputyAppearanceProfile
            {
                departmentId = MarionDepartmentId,
                role = DeputyRole.PatrolDeputy,
                selections = new List<AppearanceSelection>()
            };
            ApplyMissingDefaults();
        }

        private void ApplyMissingDefaults()
        {
            foreach (AppearanceCatalogOption option in Catalog)
            {
                if (option == null || !option.available ||
                    option.departmentId != profile.departmentId || option.role != profile.role)
                    continue;
                if (profile.selections.Exists(item => item != null && item.slot == option.slot)) continue;
                profile.selections.Add(new AppearanceSelection
                {
                    slot = option.slot,
                    optionId = option.optionId
                });
            }
        }

        private bool Save()
        {
            return LocalJsonSave.TrySave(SaveFileName, new SaveData { profile = profile });
        }
    }
}