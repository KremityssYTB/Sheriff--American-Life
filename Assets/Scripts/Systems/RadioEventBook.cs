using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    public enum RadioEventType
    {
        DispatchUpdate,
        UnitStatus,
        ManualMessage
    }

    [Serializable]
    public sealed class RadioEventRecord
    {
        public string eventId;
        public string channel;
        public string unitCallsign;
        public string relatedCallId;
        public RadioEventType eventType;
        public string message;
        public string recordedAt;
    }

    /// <summary>Local text-based radio event ledger. It does not implement voice chat or network radio.</summary>
    public sealed class RadioEventBook : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public int version = 1;
            public int nextSequence = 1;
            public string activeChannel;
            public List<RadioEventRecord> events = new List<RadioEventRecord>();
        }

        private const int SaveVersion = 1;
        private const int MaximumEvents = 200;
        private const int MaximumMessageLength = 160;
        private const string SaveFileName = "radio-events.json";
        private static readonly string[] MarionChannels = { "MARION-PRIMARY", "MARION-TAC" };
        private string activeChannel;

        private int nextSequence = 1;
        private readonly List<RadioEventRecord> events = new List<RadioEventRecord>();
        private CountyDutyState dutyState;
        private DepartmentSelectionManager departmentManager;

        public IReadOnlyList<RadioEventRecord> Events => events;
        public string CurrentChannel =>
            !string.IsNullOrEmpty(activeChannel) ? activeChannel :
            departmentManager != null && departmentManager.CurrentDepartment != null
                ? departmentManager.CurrentDepartment.radioChannel
                : "MARION-PRIMARY";
        public IReadOnlyList<string> AvailableChannels => MarionChannels;
        public event Action<RadioEventRecord> RadioEventAdded;
        public event Action<string> RadioChannelChanged;

        private void Awake()
        {
            dutyState = FindObjectOfType<CountyDutyState>();
            departmentManager = GetComponent<DepartmentSelectionManager>();
            Load();
        }

        public void Configure(CountyDutyState duty, DepartmentSelectionManager department)
        {
            dutyState = duty;
            departmentManager = department;
        }

        public bool SetChannel(string channel)
        {
            if (string.IsNullOrWhiteSpace(channel)) return false;
            string selected = Array.Find(MarionChannels, item =>
                string.Equals(item, channel.Trim(), StringComparison.OrdinalIgnoreCase));
            if (selected == null) return false;
            if (string.Equals(selected, CurrentChannel, StringComparison.Ordinal)) return true;
            activeChannel = selected;
            Save();
            RadioChannelChanged?.Invoke(CurrentChannel);
            return true;
        }

        public bool SendManualMessage(string unitCallsign, string message)
        {
            if (!CanTransmit(unitCallsign, message)) return false;
            AddEvent(unitCallsign.Trim(), null, RadioEventType.ManualMessage, message.Trim());
            return true;
        }

        public bool RecordSystemEvent(string unitCallsign, string relatedCallId, string message)
        {
            if (!CanTransmit(unitCallsign, message)) return false;
            AddEvent(unitCallsign.Trim(), relatedCallId, RadioEventType.DispatchUpdate, message.Trim());
            return true;
        }

        public bool RecordUnitStatus(string unitCallsign, string status)
        {
            if (!CanTransmit(unitCallsign, status)) return false;
            AddEvent(unitCallsign.Trim(), null, RadioEventType.UnitStatus, status.Trim());
            return true;
        }

        private bool CanTransmit(string unitCallsign, string message)
        {
            return dutyState != null && dutyState.IsOnDuty &&
                !string.IsNullOrWhiteSpace(unitCallsign) &&
                !string.IsNullOrWhiteSpace(message);
        }

        private void AddEvent(string unitCallsign, string callId, RadioEventType type, string message)
        {
            if (message.Length > MaximumMessageLength)
                message = message.Substring(0, MaximumMessageLength);
            var record = new RadioEventRecord
            {
                eventId = "RAD-" + nextSequence.ToString("000000"),
                channel = CurrentChannel,
                unitCallsign = unitCallsign,
                relatedCallId = callId,
                eventType = type,
                message = message,
                recordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            nextSequence++;
            events.Add(record);
            if (events.Count > MaximumEvents) events.RemoveAt(0);
            Save();
            RadioEventAdded?.Invoke(record);
        }

        private void Load()
        {
            if (!LocalJsonSave.TryLoad<SaveData>(SaveFileName, out SaveData data)) return;
            if (data.version != SaveVersion || data.events == null)
            {
                LocalJsonSave.PreserveUnsupportedVersion(SaveFileName);
                Debug.LogWarning("Radio event save has an unsupported format; starting an empty radio log.");
                return;
            }
            activeChannel = data.activeChannel;
            if (!string.IsNullOrEmpty(activeChannel) && Array.IndexOf(MarionChannels, activeChannel) < 0)
                activeChannel = null;
            events.Clear();
            events.AddRange(data.events.FindAll(item => item != null && !string.IsNullOrEmpty(item.eventId)));
            if (events.Count > MaximumEvents) events.RemoveRange(0, events.Count - MaximumEvents);
            nextSequence = Mathf.Max(1, data.nextSequence);
            foreach (RadioEventRecord item in events)
                if (item.eventId.StartsWith("RAD-", StringComparison.Ordinal) &&
                    int.TryParse(item.eventId.Substring(4), out int number))
                    nextSequence = Mathf.Max(nextSequence, number + 1);
        }

        private void Save()
        {
            LocalJsonSave.TrySave(SaveFileName, new SaveData
            {
                nextSequence = nextSequence,
                activeChannel = activeChannel,
                events = events
            });
        }
    }
}