using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    public enum BackupRequestStatus
    {
        Requested,
        Acknowledged,
        EnRoute,
        OnScene,
        Cleared,
        Cancelled
    }

    [Serializable]
    public sealed class BackupRequestRecord
    {
        public string requestId;
        public string requestingUnit;
        public string respondingUnit;
        public string reason;
        public BackupRequestStatus status;
        public Vector3 location;
        public string requestedAt;
        public string updatedAt;
        public string cancellationReason;
    }

    /// <summary>Local backup request and responding-unit state. It does not spawn or network real AI units.</summary>
    public sealed class BackupRequestBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public int nextSequence = 1;
            public List<BackupRequestRecord> requests = new List<BackupRequestRecord>();
        }

        private const int SaveVersion = 1;
        private const int MaximumRequests = 100;
        private const string SaveFileName = "backup-requests.json";

        private int nextSequence = 1;
        private readonly List<BackupRequestRecord> requests = new List<BackupRequestRecord>();
        private CountyDutyState dutyState;
        private DepartmentSelectionManager departmentManager;
        private RadioEventBook radioBook;

        public IReadOnlyList<BackupRequestRecord> Requests => requests;
        public event Action<BackupRequestRecord> BackupChanged;

        private void Awake()
        {
            dutyState = FindObjectOfType<CountyDutyState>();
            departmentManager = GetComponent<DepartmentSelectionManager>();
            radioBook = GetComponent<RadioEventBook>();
            Load();
        }

        public void Configure(CountyDutyState duty, DepartmentSelectionManager department, RadioEventBook radio)
        {
            dutyState = duty;
            departmentManager = department;
            radioBook = radio;
        }

        public BackupRequestRecord RequestBackup(string reason, Vector3 location)
        {
            if (!IsOnDuty() || string.IsNullOrWhiteSpace(reason)) return null;
            string unit = CurrentUnit;
            if (HasActiveRequestForUnit(unit)) return null;

            var request = new BackupRequestRecord
            {
                requestId = "BACKUP-" + nextSequence.ToString("000000"),
                requestingUnit = unit,
                respondingUnit = string.Empty,
                reason = reason.Trim(),
                status = BackupRequestStatus.Requested,
                location = location,
                requestedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                updatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            nextSequence++;
            requests.Insert(0, request);
            if (requests.Count > MaximumRequests) requests.RemoveAt(requests.Count - 1);
            Save();
            if (radioBook != null)
                radioBook.RecordSystemEvent(unit, request.requestId, "Backup requested: " + request.reason);
            BackupChanged?.Invoke(request);
            return request;
        }

        public bool Acknowledge(string requestId, string respondingUnit)
        {
            if (!IsOnDuty() || string.IsNullOrWhiteSpace(respondingUnit)) return false;
            BackupRequestRecord request = Find(requestId);
            if (request == null || request.status != BackupRequestStatus.Requested) return false;
            string responder = respondingUnit.Trim();
            if (string.Equals(responder, request.requestingUnit, StringComparison.OrdinalIgnoreCase)) return false;
            request.respondingUnit = responder;
            request.status = BackupRequestStatus.Acknowledged;
            Update(request, "Backup acknowledged by " + responder);
            return true;
        }

        public bool MarkEnRoute(string requestId)
        {
            BackupRequestRecord request = Find(requestId);
            if (!IsOnDuty() || request == null || request.status != BackupRequestStatus.Acknowledged) return false;
            request.status = BackupRequestStatus.EnRoute;
            Update(request, "Backup unit en route: " + request.respondingUnit);
            return true;
        }

        public bool MarkOnScene(string requestId)
        {
            BackupRequestRecord request = Find(requestId);
            if (!IsOnDuty() || request == null || request.status != BackupRequestStatus.EnRoute) return false;
            request.status = BackupRequestStatus.OnScene;
            Update(request, "Backup unit on scene: " + request.respondingUnit);
            return true;
        }

        public bool MarkCleared(string requestId)
        {
            BackupRequestRecord request = Find(requestId);
            if (!IsOnDuty() || request == null || request.status != BackupRequestStatus.OnScene) return false;
            request.status = BackupRequestStatus.Cleared;
            Update(request, "Backup unit cleared: " + request.respondingUnit);
            return true;
        }

        public bool Cancel(string requestId, string reason)
        {
            BackupRequestRecord request = Find(requestId);
            if (!IsOnDuty() || request == null ||
                (request.status != BackupRequestStatus.Requested &&
                 request.status != BackupRequestStatus.Acknowledged &&
                 request.status != BackupRequestStatus.EnRoute) ||
                string.IsNullOrWhiteSpace(reason))
                return false;
            request.status = BackupRequestStatus.Cancelled;
            request.cancellationReason = reason.Trim();
            Update(request, "Backup cancelled: " + request.cancellationReason);
            return true;
        }

        public bool HasActiveRequestForUnit(string unitCallsign)
        {
            return requests.Exists(item => item != null &&
                string.Equals(item.requestingUnit, unitCallsign, StringComparison.OrdinalIgnoreCase) &&
                (item.status == BackupRequestStatus.Requested ||
                 item.status == BackupRequestStatus.Acknowledged ||
                 item.status == BackupRequestStatus.EnRoute ||
                 item.status == BackupRequestStatus.OnScene));
        }

        public BackupRequestRecord Find(string requestId)
        {
            return requests.Find(item => item != null && item.requestId == requestId);
        }

        private string CurrentUnit =>
            departmentManager != null ? departmentManager.CurrentUnitCallsign : "OCALA-1";

        private bool IsOnDuty() => dutyState != null && dutyState.IsOnDuty;

        private void Update(BackupRequestRecord request, string radioMessage)
        {
            request.updatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Save();
            if (radioBook != null)
                radioBook.RecordSystemEvent(request.requestingUnit, request.requestId, radioMessage);
            BackupChanged?.Invoke(request);
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data)) return;
            if (data.version != SaveVersion || data.requests == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Backup request save has an unsupported format; starting an empty backup log.");
                return;
            }
            requests.Clear();
            requests.AddRange(data.requests.FindAll(item => item != null && !string.IsNullOrEmpty(item.requestId)));
            if (requests.Count > MaximumRequests) requests.RemoveRange(MaximumRequests, requests.Count - MaximumRequests);
            nextSequence = Mathf.Max(1, data.nextSequence);
            foreach (BackupRequestRecord item in requests)
                if (item.requestId.StartsWith("BACKUP-", StringComparison.Ordinal) &&
                    int.TryParse(item.requestId.Substring(7), out int number))
                    nextSequence = Mathf.Max(nextSequence, number + 1);
        }

        private void Save()
        {
            LocalJsonSave.TrySave(SaveFileName, new SaveData
            {
                nextSequence = nextSequence,
                requests = requests
            });
        }
    }
}