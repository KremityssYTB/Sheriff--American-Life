using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    [Serializable]
    public sealed class DepartmentProfile
    {
        public string departmentId;
        public string displayName;
        public string jurisdiction;
        public string defaultUnitCallsign;
        public string radioChannel;
        public bool isPlayable;
    }

    /// <summary>Department-selection foundation. Only Marion County Sheriff is playable in this milestone.</summary>
    public sealed class DepartmentSelectionManager : MonoBehaviour
    {
        [SerializeField] private List<DepartmentProfile> departments = new List<DepartmentProfile>
        {
            new DepartmentProfile
            {
                departmentId = "MARION_COUNTY_SHERIFF",
                displayName = "Marion County Sheriff's Office",
                jurisdiction = "Marion County, Florida",
                defaultUnitCallsign = "OCALA-1",
                radioChannel = "MARION-PRIMARY",
                isPlayable = true
            }
        };

        [SerializeField] private string selectedDepartmentId = "MARION_COUNTY_SHERIFF";

        private string PreferenceKey => "SheriffAmericanLife.Department." + SaveProfileContext.ActiveProfileId;

        private void Awake()
        {
            string saved = PlayerPrefs.GetString(PreferenceKey, selectedDepartmentId);
            if (!SelectDepartment(saved)) SelectDepartment("MARION_COUNTY_SHERIFF");
        }

        public IReadOnlyList<DepartmentProfile> Departments => departments;
        public DepartmentProfile CurrentDepartment =>
            departments.Find(item => item != null && item.departmentId == selectedDepartmentId && item.isPlayable);
        public string CurrentUnitCallsign =>
            CurrentDepartment != null ? CurrentDepartment.defaultUnitCallsign : "OCALA-1";

        public bool SelectDepartment(string departmentId)
        {
            DepartmentProfile selected = departments.Find(item =>
                item != null && item.isPlayable &&
                string.Equals(item.departmentId, departmentId, StringComparison.Ordinal));
            if (selected == null) return false;
            selectedDepartmentId = selected.departmentId;
            PlayerPrefs.SetString(PreferenceKey, selectedDepartmentId);
            PlayerPrefs.Save();
            DepartmentChanged?.Invoke(selected);
            return true;
        }

        public event Action<DepartmentProfile> DepartmentChanged;
    }
}