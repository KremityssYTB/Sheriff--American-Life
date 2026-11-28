using System;
using System.Collections.Generic;
using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Data/controller layer for the future touch-screen MDT. Keeps UI presentation
    /// separate from dispatch, report, and witness data systems.
    /// </summary>
    public sealed class MobileMdtController : MonoBehaviour
    {
        private DispatchCallManager dispatch;
        private IncidentReportBook reports;
        private WitnessStatementBook witnesses;
        private TrafficCitationBook citations;
        private TrafficDriverHistoryBook driverHistory;
        private ArrestBookingBook bookingBook;
        private CaseFileIndex caseIndex;
        private PatrolShiftBook shiftBook;
        private DeputyCareerBook careerBook;
        private DeputyEquipmentBook equipmentBook;
        private DeputyAppearanceBook appearanceBook;
        private RadioEventBook radioBook;
        private BackupRequestBook backupBook;
        private PatrolZoneManager patrolZoneManager;
        private VehicleOwnershipBook vehicleOwnershipBook;
        private string selectedCallId;

        public DispatchCall SelectedCall => dispatch != null ? dispatch.Find(selectedCallId) : null;
        public IReadOnlyList<DispatchCall> Calls => dispatch != null ? dispatch.Calls : Array.Empty<DispatchCall>();
        public bool CanOperateDispatch => dispatch != null && dispatch.CanOperateDispatch;
        public PatrolShiftRecord ActiveShift => shiftBook != null ? shiftBook.ActiveShift : null;
        public IReadOnlyList<PatrolShiftRecord> RecentShifts => shiftBook != null ? shiftBook.RecentShifts : Array.Empty<PatrolShiftRecord>();
        public DeputyCareerProfile CareerProfile => careerBook != null ? careerBook.Profile : null;
        public string CurrentRank => careerBook != null ? careerBook.CurrentRank : "Unranked";
        public int ExperienceToNextRank => careerBook != null ? careerBook.ExperienceToNextRank : 0;
        public DeputyEquipmentProfile EquipmentProfile => equipmentBook != null ? equipmentBook.Profile : null;
        public DeputyAppearanceProfile AppearanceProfile => appearanceBook != null ? appearanceBook.Profile : null;
        public IReadOnlyList<RadioEventRecord> RadioEvents => radioBook != null ? radioBook.Events : Array.Empty<RadioEventRecord>();
        public string CurrentRadioChannel => radioBook != null ? radioBook.CurrentChannel : "Unavailable";
        public IReadOnlyList<BackupRequestRecord> BackupRequests => backupBook != null ? backupBook.Requests : Array.Empty<BackupRequestRecord>();
        public IReadOnlyList<PatrolZone> PatrolZones => patrolZoneManager != null ? patrolZoneManager.Zones : Array.Empty<PatrolZone>();
        public IReadOnlyList<VehicleOwnershipRecord> VehicleOwnerships
        {
            get
            {
                if (vehicleOwnershipBook == null)
                {
                    vehicleOwnershipBook = GetComponent<VehicleOwnershipBook>();
                    if (vehicleOwnershipBook == null)
                        vehicleOwnershipBook = FindObjectOfType<VehicleOwnershipBook>();
                }
                return vehicleOwnershipBook != null
                    ? vehicleOwnershipBook.Records
                    : Array.Empty<VehicleOwnershipRecord>();
            }
        }
        public IReadOnlyList<string> AvailableRadioChannels => radioBook != null ? radioBook.AvailableChannels : Array.Empty<string>();
        public IReadOnlyList<TrafficCitation> Citations => citations != null ? citations.Citations : Array.Empty<TrafficCitation>();
        public IReadOnlyList<DriverHistoryRecord> DriverHistory => driverHistory != null ? driverHistory.Records : Array.Empty<DriverHistoryRecord>();
        public IReadOnlyList<ArrestBookingRecord> Bookings => bookingBook != null ? bookingBook.Records : Array.Empty<ArrestBookingRecord>();
        public event Action MdtChanged;

        public void Configure(DispatchCallManager dispatchManager, IncidentReportBook reportBook,
            WitnessStatementBook witnessBook, TrafficCitationBook citationBook, TrafficDriverHistoryBook driverHistoryBook, ArrestBookingBook arrestBookingBook, CaseFileIndex caseFileIndex = null)
        {
            Unsubscribe();
            dispatch = dispatchManager;
            reports = reportBook;
            witnesses = witnessBook;
            citations = citationBook;
            driverHistory = driverHistoryBook;
            bookingBook = arrestBookingBook;
            caseIndex = caseFileIndex != null ? caseFileIndex : GetComponent<CaseFileIndex>();
            if (caseIndex == null) caseIndex = FindObjectOfType<CaseFileIndex>();
            shiftBook = GetComponent<PatrolShiftBook>();
            if (shiftBook == null) shiftBook = FindObjectOfType<PatrolShiftBook>();
            careerBook = GetComponent<DeputyCareerBook>();
            if (careerBook == null) careerBook = FindObjectOfType<DeputyCareerBook>();
            equipmentBook = GetComponent<DeputyEquipmentBook>();
            if (equipmentBook == null) equipmentBook = FindObjectOfType<DeputyEquipmentBook>();
            appearanceBook = GetComponent<DeputyAppearanceBook>();
            if (appearanceBook == null) appearanceBook = FindObjectOfType<DeputyAppearanceBook>();
            radioBook = GetComponent<RadioEventBook>();
            if (radioBook == null) radioBook = FindObjectOfType<RadioEventBook>();
            backupBook = GetComponent<BackupRequestBook>();
            if (backupBook == null) backupBook = FindObjectOfType<BackupRequestBook>();
            patrolZoneManager = GetComponent<PatrolZoneManager>();
            if (patrolZoneManager == null) patrolZoneManager = FindObjectOfType<PatrolZoneManager>();
            vehicleOwnershipBook = GetComponent<VehicleOwnershipBook>();
            if (vehicleOwnershipBook == null) vehicleOwnershipBook = FindObjectOfType<VehicleOwnershipBook>();
            Subscribe();
            MdtChanged?.Invoke();
        }

        private void OnEnable() => Subscribe();
        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (dispatch != null)
            {
                dispatch.CallCreated -= HandleCallChanged;
                dispatch.CallUpdated -= HandleCallChanged;
                dispatch.CallCreated += HandleCallChanged;
                dispatch.CallUpdated += HandleCallChanged;
            }
            if (reports != null)
            {
                reports.ReportAdded -= HandleReportAdded;
                reports.ReportAdded += HandleReportAdded;
            }
            if (witnesses != null)
            {
                witnesses.StatementAdded -= HandleWitnessAdded;
                witnesses.StatementAdded += HandleWitnessAdded;
            }
            if (citations != null)
            {
                citations.CitationAdded -= HandleCitationChanged;
                citations.CitationUpdated -= HandleCitationChanged;
                citations.CitationAdded += HandleCitationChanged;
                citations.CitationUpdated += HandleCitationChanged;
            }
            if (driverHistory != null)
            {
                driverHistory.HistoryChanged -= HandleHistoryChanged;
                driverHistory.HistoryChanged += HandleHistoryChanged;
            }
            if (bookingBook != null)
            {
                bookingBook.BookingsChanged -= HandleBookingsChanged;
                bookingBook.BookingsChanged += HandleBookingsChanged;
            }
            if (shiftBook != null)
            {
                shiftBook.ShiftChanged -= HandleShiftChanged;
                shiftBook.ShiftChanged += HandleShiftChanged;
            }
            if (careerBook != null)
            {
                careerBook.CareerChanged -= HandleCareerChanged;
                careerBook.CareerChanged += HandleCareerChanged;
            }
            if (equipmentBook != null)
            {
                equipmentBook.EquipmentChanged -= HandleEquipmentChanged;
                equipmentBook.EquipmentChanged += HandleEquipmentChanged;
            }
            if (appearanceBook != null)
            {
                appearanceBook.AppearanceChanged -= HandleAppearanceChanged;
                appearanceBook.AppearanceChanged += HandleAppearanceChanged;
            }
            if (radioBook != null)
            {
                radioBook.RadioEventAdded -= HandleRadioEventAdded;
                radioBook.RadioEventAdded += HandleRadioEventAdded;
                radioBook.RadioChannelChanged -= HandleRadioChannelChanged;
                radioBook.RadioChannelChanged += HandleRadioChannelChanged;
            }
            if (backupBook != null)
            {
                backupBook.BackupChanged -= HandleBackupChanged;
                backupBook.BackupChanged += HandleBackupChanged;
            }
        }

        private void Unsubscribe()
        {
            if (dispatch != null)
            {
                dispatch.CallCreated -= HandleCallChanged;
                dispatch.CallUpdated -= HandleCallChanged;
            }
            if (reports != null) reports.ReportAdded -= HandleReportAdded;
            if (witnesses != null) witnesses.StatementAdded -= HandleWitnessAdded;
            if (citations != null)
            {
                citations.CitationAdded -= HandleCitationChanged;
                citations.CitationUpdated -= HandleCitationChanged;
            }
            if (driverHistory != null) driverHistory.HistoryChanged -= HandleHistoryChanged;
            if (bookingBook != null) bookingBook.BookingsChanged -= HandleBookingsChanged;
            if (shiftBook != null) shiftBook.ShiftChanged -= HandleShiftChanged;
            if (careerBook != null) careerBook.CareerChanged -= HandleCareerChanged;
            if (equipmentBook != null) equipmentBook.EquipmentChanged -= HandleEquipmentChanged;
            if (appearanceBook != null) appearanceBook.AppearanceChanged -= HandleAppearanceChanged;
            if (radioBook != null)
            {
                radioBook.RadioEventAdded -= HandleRadioEventAdded;
                radioBook.RadioChannelChanged -= HandleRadioChannelChanged;
            }
            if (backupBook != null) backupBook.BackupChanged -= HandleBackupChanged;
        }

        public bool SelectCall(string callId)
        {
            if (dispatch == null || dispatch.Find(callId) == null) return false;
            selectedCallId = callId;
            MdtChanged?.Invoke();
            return true;
        }

        public void ClearSelection()
        {
            selectedCallId = null;
            MdtChanged?.Invoke();
        }

        public List<WitnessStatement> GetSelectedWitnessStatements()
        {
            DispatchCall call = SelectedCall;
            if (call == null) return new List<WitnessStatement>();
            CaseFileSnapshot snapshot = FindCase(
                !string.IsNullOrWhiteSpace(call.caseId) ? call.caseId : call.sourceIncidentId);
            if (snapshot != null) return snapshot.witnessStatements;
            return witnesses != null ? witnesses.FindForIncident(call.sourceIncidentId) : new List<WitnessStatement>();
        }

        public List<IncidentReport> GetSelectedReports()
        {
            DispatchCall call = SelectedCall;
            if (call == null) return new List<IncidentReport>();
            CaseFileSnapshot snapshot = FindCase(
                !string.IsNullOrWhiteSpace(call.caseId) ? call.caseId : call.sourceIncidentId);
            if (snapshot != null) return snapshot.reports;
            if (reports == null) return new List<IncidentReport>();
            var linked = new List<IncidentReport>();
            foreach (IncidentReport report in reports.Reports)
                if (report.relatedIncidentId == call.sourceIncidentId) linked.Add(report);
            return linked;
        }

        public List<string> SearchCaseIds(string query = null)
        {
            return caseIndex != null ? caseIndex.GetKnownCaseIds(query) : new List<string>();
        }

        public CaseFileSnapshot FindCase(string caseId)
        {
            return caseIndex != null ? caseIndex.FindCase(caseId) : null;
        }

        public CaseFileSnapshot GetSelectedCaseFile()
        {
            DispatchCall call = SelectedCall;
            if (call == null) return null;
            string key = !string.IsNullOrWhiteSpace(call.caseId) ? call.caseId : call.sourceIncidentId;
            return FindCase(key);
        }

        public BackupRequestRecord RequestBackup(string reason, UnityEngine.Vector3 location)
        {
            return backupBook != null ? backupBook.RequestBackup(reason, location) : null;
        }

        public bool AcknowledgeBackup(string requestId, string respondingUnit)
        {
            return backupBook != null && backupBook.Acknowledge(requestId, respondingUnit);
        }

        public bool MarkBackupEnRoute(string requestId)
        {
            return backupBook != null && backupBook.MarkEnRoute(requestId);
        }

        public bool MarkBackupOnScene(string requestId)
        {
            return backupBook != null && backupBook.MarkOnScene(requestId);
        }

        public bool MarkBackupCleared(string requestId)
        {
            return backupBook != null && backupBook.MarkCleared(requestId);
        }

        public bool CancelBackup(string requestId, string reason)
        {
            return backupBook != null && backupBook.Cancel(requestId, reason);
        }

        public bool SendRadioMessage(string message)
        {
            return radioBook != null && radioBook.SendManualMessage(
                shiftBook != null && shiftBook.ActiveShift != null ? shiftBook.ActiveShift.unitCallsign : "OCALA-1",
                message);
        }

        public bool SetRadioChannel(string channel)
        {
            return radioBook != null && radioBook.SetChannel(channel);
        }

        public string GetAppearanceName(DeputyAppearanceSlot slot)
        {
            return appearanceBook != null ? appearanceBook.GetSelectedAppearance(slot) : "Not configured";
        }

        public bool SetAppearance(DeputyAppearanceSlot slot, string optionId)
        {
            return appearanceBook != null && appearanceBook.SetAppearance(slot, optionId);
        }

        public string GetEquippedEquipmentName(DeputyEquipmentSlot slot)
        {
            if (equipmentBook == null) return "Not configured";
            string itemId = equipmentBook.GetEquippedItemId(slot);
            EquipmentCatalogItem item = equipmentBook.FindCatalogItem(itemId);
            return item != null ? item.displayName : "Not equipped";
        }

        public bool SetEquipmentLoadout(DeputyEquipmentSlot slot, string itemId)
        {
            return equipmentBook != null && equipmentBook.SetEquipped(slot, itemId);
        }

        public bool SetActivePatrolAssignment(string assignment)
        {
            PatrolZone zone = patrolZoneManager != null ? patrolZoneManager.GetZone(assignment) : null;
            return zone != null && zone.isPlayable && shiftBook != null && shiftBook.ActiveShift != null &&
                shiftBook.SetPatrolAssignment(shiftBook.ActiveShift.shiftId, zone.zoneId);
        }

        public string BuildPrivacySafeExport()
        {
            return FictionalRecordExportService.BuildJson(
                reports, witnesses, dispatch, citations, bookingBook);
        }

        public bool AcceptSelectedCall(string unitName)
        {
            DispatchCall call = SelectedCall;
            return call != null && dispatch.Accept(call.callId, unitName);
        }

        public bool MarkSelectedEnRoute()
        {
            DispatchCall call = SelectedCall;
            return call != null && dispatch.MarkEnRoute(call.callId);
        }

        public bool MarkSelectedOnScene()
        {
            DispatchCall call = SelectedCall;
            return call != null && dispatch.MarkOnScene(call.callId);
        }

        public bool ResolveSelectedCall(string disposition)
        {
            DispatchCall call = SelectedCall;
            return call != null && dispatch.Resolve(call.callId, disposition);
        }

        public bool CancelSelectedCall(string reason)
        {
            DispatchCall call = SelectedCall;
            return call != null && dispatch.Cancel(call.callId, reason);
        }

        public bool SetCitationPaymentStatus(string citationNumber, CitationPaymentStatus status)
        {
            return citations != null && citations.SetPaymentStatus(citationNumber, status);
        }

        private void HandleCallChanged(DispatchCall call) => MdtChanged?.Invoke();
        private void HandleReportAdded(IncidentReport report) => MdtChanged?.Invoke();
        private void HandleWitnessAdded(WitnessStatement statement) => MdtChanged?.Invoke();
        private void HandleCitationChanged(TrafficCitation citation) => MdtChanged?.Invoke();
        public bool MarkBookingProcessed(string bookingId) => bookingBook != null && bookingBook.MarkBooked(bookingId);
        public bool ReleaseBookedPerson(string bookingId) => bookingBook != null && bookingBook.MarkReleased(bookingId);

        private void HandleHistoryChanged() => MdtChanged?.Invoke();
        private void HandleBookingsChanged() => MdtChanged?.Invoke();
        private void HandleShiftChanged() => MdtChanged?.Invoke();
        private void HandleCareerChanged() => MdtChanged?.Invoke();
        private void HandleEquipmentChanged() => MdtChanged?.Invoke();
        private void HandleAppearanceChanged() => MdtChanged?.Invoke();
        private void HandleRadioEventAdded(RadioEventRecord item) => MdtChanged?.Invoke();
        private void HandleRadioChannelChanged(string channel) => MdtChanged?.Invoke();
        private void HandleBackupChanged(BackupRequestRecord request) => MdtChanged?.Invoke();
    }
}
