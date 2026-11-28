using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    public enum PatrolShiftStatus { Active, Completed }

    [Serializable]
    public sealed class PatrolShiftRecord
    {
        public string shiftId;
        public string departmentId;
        public string unitCallsign;
        public string patrolAssignment;
        public string patrolZoneId;
        public string startedAt;
        public string endedAt;
        public PatrolShiftStatus status;
        public int reportsCreated;
        public int callsResolved;
        public int citationsIssued;
        public int bookingsCreated;
        public int backupRequestsCreated;
        public int experienceAwarded;
        public string summary;
        public int reportsAtStart;
        public int citationsAtStart;
        public int bookingsAtStart;
        public int backupRequestsAtStart;
        public int resolvedCallsAtStart;
    }

    /// <summary>Profile-scoped shift lifecycle and summary ledger for the active deputy unit.</summary>
    public sealed class PatrolShiftBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public int nextSequence = 1;
            public PatrolShiftRecord activeShift;
            public List<PatrolShiftRecord> recentShifts = new List<PatrolShiftRecord>();
        }

        private const int SaveVersion = 1;
        private const int MaximumRecentShifts = 100;
        private const string SaveFileName = "patrol-shifts.json";

        private int nextSequence = 1;
        private PatrolShiftRecord activeShift;
        private readonly List<PatrolShiftRecord> recentShifts = new List<PatrolShiftRecord>();
        private DepartmentSelectionManager departmentManager;
        private DeputyCareerBook careerBook;
        private DispatchCallManager dispatch;
        private IncidentReportBook reports;
        private TrafficCitationBook citations;
        private ArrestBookingBook bookings;
        private BackupRequestBook backupBook;
        private PatrolZoneManager patrolZones;
        private RadioEventBook radioBook;
        private Func<bool> dutyBlocker;

        public PatrolShiftRecord ActiveShift => activeShift;
        public IReadOnlyList<PatrolShiftRecord> RecentShifts => recentShifts;
        public event Action ShiftChanged;

        public void ConfigureBackupBook(BackupRequestBook book) => backupBook = book;
        public void ConfigurePatrolZones(PatrolZoneManager zones) => patrolZones = zones;
        public void ConfigureRadioBook(RadioEventBook radio) => radioBook = radio;
        public void ConfigureDutyBlocker(Func<bool> blocker) => dutyBlocker = blocker;

        private void Awake()
        {
            departmentManager = GetComponent<DepartmentSelectionManager>();
            careerBook = GetComponent<DeputyCareerBook>();
            dispatch = GetComponent<DispatchCallManager>();
            reports = GetComponent<IncidentReportBook>();
            citations = GetComponent<TrafficCitationBook>();
            bookings = GetComponent<ArrestBookingBook>();
            backupBook = GetComponent<BackupRequestBook>();
            patrolZones = GetComponent<PatrolZoneManager>();
            radioBook = GetComponent<RadioEventBook>();
            Load();
        }

        public bool StartShift(string unitCallsign, string patrolZoneId = "OCALA_CENTRAL")
        {
            if (string.IsNullOrWhiteSpace(unitCallsign) || string.IsNullOrWhiteSpace(patrolZoneId))
                return false;

            if (activeShift != null && activeShift.status == PatrolShiftStatus.Active)
                return string.Equals(activeShift.unitCallsign, unitCallsign.Trim(), StringComparison.OrdinalIgnoreCase);

            PatrolZone zone = patrolZones != null ? patrolZones.GetZone(patrolZoneId) : null;
            if (patrolZones != null && (zone == null || !zone.isPlayable)) return false;
            DepartmentProfile department = departmentManager != null ? departmentManager.CurrentDepartment : null;
            activeShift = new PatrolShiftRecord
            {
                shiftId = "SHIFT-" + nextSequence.ToString("000000"),
                departmentId = department != null ? department.departmentId : "MARION_COUNTY_SHERIFF",
                unitCallsign = unitCallsign.Trim(),
                patrolZoneId = zone != null ? zone.zoneId : patrolZoneId.Trim(),
                patrolAssignment = zone != null ? zone.displayName : patrolZoneId.Trim(),
                startedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                status = PatrolShiftStatus.Active,
                reportsAtStart = reports != null ? reports.Reports.Count : 0,
                citationsAtStart = citations != null ? citations.Citations.Count : 0,
                bookingsAtStart = bookings != null ? bookings.Records.Count : 0,
                backupRequestsAtStart = backupBook != null ? backupBook.Requests.Count : 0,
                resolvedCallsAtStart = CountResolvedCalls(unitCallsign)
            };
            nextSequence++;
            Save();
            if (radioBook != null) radioBook.RecordUnitStatus(activeShift.unitCallsign,
                "Shift started. Patrol assignment: " + activeShift.patrolAssignment);
            ShiftChanged?.Invoke();
            return true;
        }

        public bool SetPatrolAssignment(string shiftId, string patrolZoneId)
        {
            if (activeShift == null || activeShift.status != PatrolShiftStatus.Active ||
                activeShift.shiftId != shiftId || string.IsNullOrWhiteSpace(patrolZoneId))
                return false;
            PatrolZone zone = patrolZones != null ? patrolZones.GetZone(patrolZoneId) : null;
            if (patrolZones != null && (zone == null || !zone.isPlayable)) return false;
            if (zone != null && !patrolZones.SelectZone(zone.zoneId)) return false;
            activeShift.patrolZoneId = zone != null ? zone.zoneId : patrolZoneId.Trim();
            activeShift.patrolAssignment = zone != null ? zone.displayName : patrolZoneId.Trim();
            if (radioBook != null) radioBook.RecordUnitStatus(activeShift.unitCallsign,
                "Patrol assignment updated: " + activeShift.patrolAssignment);
            Save();
            ShiftChanged?.Invoke();
            return true;
        }

        public bool EndShift(string shiftId)
        {
            if (activeShift == null || activeShift.status != PatrolShiftStatus.Active ||
                activeShift.shiftId != shiftId)
                return false;
            if (dutyBlocker != null && dutyBlocker()) return false;
            if (dispatch != null && dispatch.HasActiveCallsForUnit(activeShift.unitCallsign))
                return false;
            if (backupBook != null && backupBook.HasActiveRequestForUnit(activeShift.unitCallsign))
                return false;

            activeShift.endedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            activeShift.status = PatrolShiftStatus.Completed;
            activeShift.reportsCreated = Mathf.Max(0,
                (reports != null ? reports.Reports.Count : 0) - activeShift.reportsAtStart);
            activeShift.citationsIssued = Mathf.Max(0,
                (citations != null ? citations.Citations.Count : 0) - activeShift.citationsAtStart);
            activeShift.bookingsCreated = Mathf.Max(0,
                (bookings != null ? bookings.Records.Count : 0) - activeShift.bookingsAtStart);
            activeShift.backupRequestsCreated = Mathf.Max(0,
                (backupBook != null ? backupBook.Requests.Count : 0) - activeShift.backupRequestsAtStart);
            activeShift.callsResolved = Mathf.Max(0, CountResolvedCalls(activeShift.unitCallsign) - activeShift.resolvedCallsAtStart);

            int xp = Mathf.Clamp(50 + activeShift.callsResolved * 10, 50, 200);
            if (careerBook != null)
            {
                bool awarded = careerBook.AwardExperience(xp, "Completed patrol shift", activeShift.shiftId);
                activeShift.experienceAwarded = awarded
                    ? xp
                    : careerBook.GetAwardedExperience(activeShift.shiftId);
                careerBook.RecordCompletedShift(activeShift.shiftId);
            }

            activeShift.summary =
                "Shift " + activeShift.shiftId + " completed. Calls resolved: " + activeShift.callsResolved +
                ". Reports: " + activeShift.reportsCreated + ". Citations: " + activeShift.citationsIssued +
                ". Bookings: " + activeShift.bookingsCreated + ". Backup requests: " + activeShift.backupRequestsCreated +
                ". XP: " + activeShift.experienceAwarded + ".";

            if (radioBook != null)
                radioBook.RecordUnitStatus(activeShift.unitCallsign, "Shift ended. " + activeShift.summary);
            recentShifts.Insert(0, activeShift);
            if (recentShifts.Count > MaximumRecentShifts)
                recentShifts.RemoveAt(recentShifts.Count - 1);
            activeShift = null;
            Save();
            ShiftChanged?.Invoke();
            return true;
        }

        private int CountResolvedCalls(string unitCallsign)
        {
            if (dispatch == null) return 0;
            int count = 0;
            foreach (DispatchCall call in dispatch.Calls)
                if (call != null && call.status == DispatchCallStatus.Resolved &&
                    string.Equals(call.assignedUnit, unitCallsign, StringComparison.OrdinalIgnoreCase)) count++;
            return count;
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data)) return;
            if (data.version != SaveVersion || data.recentShifts == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Patrol shift save has an unsupported format; starting a new shift ledger.");
                return;
            }
            nextSequence = Mathf.Max(1, data.nextSequence);
            activeShift = data.activeShift;
            if (activeShift != null && string.IsNullOrWhiteSpace(activeShift.patrolZoneId))
            {
                PatrolZone legacyZone = null;
                if (patrolZones != null)
                    foreach (PatrolZone candidate in patrolZones.Zones)
                        if (candidate != null && candidate.displayName == activeShift.patrolAssignment)
                        {
                            legacyZone = candidate;
                            break;
                        }
                activeShift.patrolZoneId = legacyZone != null ? legacyZone.zoneId : "OCALA_CENTRAL";
            }
            recentShifts.Clear();
            recentShifts.AddRange(data.recentShifts.FindAll(item => item != null));
            if (recentShifts.Count > MaximumRecentShifts)
                recentShifts.RemoveRange(MaximumRecentShifts, recentShifts.Count - MaximumRecentShifts);
            if (activeShift != null && !string.IsNullOrEmpty(activeShift.shiftId) &&
                activeShift.shiftId.StartsWith("SHIFT-", StringComparison.Ordinal) &&
                int.TryParse(activeShift.shiftId.Substring(6), out int activeNumber))
                nextSequence = Mathf.Max(nextSequence, activeNumber + 1);
            foreach (PatrolShiftRecord item in recentShifts)
                if (!string.IsNullOrEmpty(item.shiftId) && item.shiftId.StartsWith("SHIFT-", StringComparison.Ordinal) &&
                    int.TryParse(item.shiftId.Substring(6), out int number))
                    nextSequence = Mathf.Max(nextSequence, number + 1);
        }

        private void Save()
        {
            LocalJsonSave.TrySave(SaveFileName, new SaveData
            {
                nextSequence = nextSequence,
                activeShift = activeShift,
                recentShifts = recentShifts
            });
        }
    }
}