using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class CareerExperienceEntry
    {
        public string sourceId;
        public int amount;
        public string reason;
        public string awardedAt;
    }

    [Serializable]
    public sealed class DeputyCareerProfile
    {
        public int schemaVersion = 1;
        public string departmentId = "MARION_COUNTY_SHERIFF";
        public int experiencePoints;
        public int completedShifts;
        public List<string> completedShiftIds = new List<string>();
        public string careerStartedAt;
        public List<CareerExperienceEntry> recentExperience = new List<CareerExperienceEntry>();
    }

    /// <summary>Profile-scoped fictional deputy progression data. It does not alter legal/case records.</summary>
    public sealed class DeputyCareerBook : MonoBehaviour
    {
        private const int SaveVersion = 1;
        private const int MaximumExperience = 1000000;
        private const int MaximumRecentEntries = 200;
        private const string SaveFileName = "deputy-career.json";

        [Serializable]
        private sealed class SaveData
        {
            public int version = SaveVersion;
            public DeputyCareerProfile profile = new DeputyCareerProfile();
        }

        private static readonly string[] RankNames =
        {
            "Deputy Trainee",
            "Deputy I",
            "Deputy II",
            "Corporal",
            "Sergeant",
            "Lieutenant"
        };

        private static readonly int[] RankThresholds = { 0, 100, 300, 600, 1000, 1600 };

        private DeputyCareerProfile profile = new DeputyCareerProfile();
        private DepartmentSelectionManager departmentManager;

        public DeputyCareerProfile Profile => profile;
        public string CurrentRank => RankNames[GetRankIndex(profile.experiencePoints)];
        public int ExperienceToNextRank
        {
            get
            {
                int index = GetRankIndex(profile.experiencePoints);
                return index >= RankThresholds.Length - 1
                    ? 0
                    : Mathf.Max(0, RankThresholds[index + 1] - profile.experiencePoints);
            }
        }

        public event Action CareerChanged;
        public event Action<string> RankChanged;

        private void Awake()
        {
            Load();
            departmentManager = GetComponent<DepartmentSelectionManager>();
            if (departmentManager != null && departmentManager.CurrentDepartment != null)
                profile.departmentId = departmentManager.CurrentDepartment.departmentId;
        }

        private void OnEnable()
        {
            if (departmentManager != null) departmentManager.DepartmentChanged += HandleDepartmentChanged;
        }

        private void OnDisable()
        {
            if (departmentManager != null) departmentManager.DepartmentChanged -= HandleDepartmentChanged;
        }

        private void HandleDepartmentChanged(DepartmentProfile department)
        {
            if (department != null) SetDepartment(department.departmentId);
        }

        public bool AwardExperience(int amount, string reason, string sourceId)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(reason) || string.IsNullOrWhiteSpace(sourceId))
                return false;
            if (profile.recentExperience.Exists(item => item != null && item.sourceId == sourceId))
                return false;

            string oldRank = CurrentRank;
            int safeAmount = Mathf.Min(amount, MaximumExperience - profile.experiencePoints);
            if (safeAmount <= 0) return false;

            profile.experiencePoints += safeAmount;
            profile.recentExperience.Add(new CareerExperienceEntry
            {
                sourceId = sourceId.Trim(),
                amount = safeAmount,
                reason = reason.Trim(),
                awardedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
            while (profile.recentExperience.Count > MaximumRecentEntries)
                profile.recentExperience.RemoveAt(0);

            Save();
            CareerChanged?.Invoke();
            string newRank = CurrentRank;
            if (!string.Equals(oldRank, newRank, StringComparison.Ordinal))
                RankChanged?.Invoke(newRank);
            return true;
        }

        public bool RecordCompletedShift(string shiftId)
        {
            if (string.IsNullOrWhiteSpace(shiftId)) return false;
            if (profile.completedShiftIds == null) profile.completedShiftIds = new List<string>();
            if (profile.completedShiftIds.Contains(shiftId)) return false;
            profile.completedShiftIds.Add(shiftId);
            while (profile.completedShiftIds.Count > 500)
                profile.completedShiftIds.RemoveAt(0);
            profile.completedShifts = Mathf.Max(0, profile.completedShifts) + 1;
            Save();
            CareerChanged?.Invoke();
            return true;
        }

        public int GetAwardedExperience(string sourceId)
        {
            if (string.IsNullOrWhiteSpace(sourceId) || profile.recentExperience == null) return 0;
            CareerExperienceEntry entry = profile.recentExperience.Find(item =>
                item != null && item.sourceId == sourceId);
            return entry != null ? entry.amount : 0;
        }

        public void SetDepartment(string departmentId)
        {
            if (string.IsNullOrWhiteSpace(departmentId) || profile.departmentId == departmentId) return;
            profile.departmentId = departmentId.Trim();
            Save();
            CareerChanged?.Invoke();
        }

        private static int GetRankIndex(int experience)
        {
            int index = 0;
            for (int i = 0; i < RankThresholds.Length; i++)
                if (experience >= RankThresholds[i]) index = i;
            return index;
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data)) return;
            if (data.version != SaveVersion || data.profile == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Deputy career save has an unsupported format; starting with an empty career profile.");
                return;
            }
            profile = data.profile;
            profile.experiencePoints = Mathf.Clamp(profile.experiencePoints, 0, MaximumExperience);
            profile.completedShifts = Mathf.Max(0, profile.completedShifts);
            if (profile.recentExperience == null) profile.recentExperience = new List<CareerExperienceEntry>();
            if (profile.completedShiftIds == null) profile.completedShiftIds = new List<string>();
            while (profile.recentExperience.Count > MaximumRecentEntries)
                profile.recentExperience.RemoveAt(0);
            if (string.IsNullOrEmpty(profile.careerStartedAt))
                profile.careerStartedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(profile.careerStartedAt))
                profile.careerStartedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            LocalJsonSave.TrySave(SaveFileName, new SaveData { profile = profile });
        }
    }
}