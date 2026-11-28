using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace SheriffAmericanLife
{
    /// <summary>Runtime-generated touch MDT screen. Attach to the same object as MobileMdtController.</summary>
    [RequireComponent(typeof(MobileMdtController))]
    public sealed class MobileMdtScreen : MonoBehaviour
    {
        [SerializeField] private string unitName = "OCALA-1";
        private MobileMdtController mdt;
        private Canvas canvas;
        private RectTransform root;
        private RectTransform safeAreaRoot;
        private Rect lastSafeArea;
        private RectTransform callList;
        private RectTransform detailsContent;
        private TextMeshProUGUI statusText;
        private GameObject window;
        private bool visible;
        private string activeTab = "DETAILS";
        private readonly List<GameObject> callRows = new List<GameObject>();
        private string caseSearchQuery = string.Empty;
        private string selectedCaseId = string.Empty;
        private DepartmentSelectionManager departmentManager;

        private void Awake()
        {
            mdt = GetComponent<MobileMdtController>();
            departmentManager = GetComponent<DepartmentSelectionManager>();
            if (departmentManager == null) departmentManager = FindObjectOfType<DepartmentSelectionManager>();
            if (departmentManager != null) unitName = departmentManager.CurrentUnitCallsign;
            BuildScreen();
            SetVisible(false);
        }

        private void OnEnable()
        {
            if (mdt != null) mdt.MdtChanged += Refresh;
            if (departmentManager != null) departmentManager.DepartmentChanged += HandleDepartmentChanged;
        }

        private void OnDisable()
        {
            if (mdt != null) mdt.MdtChanged -= Refresh;
            if (departmentManager != null) departmentManager.DepartmentChanged -= HandleDepartmentChanged;
        }

        private void Update()
        {
            if (canvas != null) canvas.enabled = true;
            ApplySafeArea();
            if (root != null) ApplyResponsiveLayout();
        }

        private void HandleDepartmentChanged(DepartmentProfile department)
        {
            if (department == null) return;
            unitName = department.defaultUnitCallsign;
            Refresh();
        }

        private void ApplySafeArea()
        {
            if (safeAreaRoot == null || Screen.width <= 0 || Screen.height <= 0) return;

            Rect safeArea = Screen.safeArea;
            if (safeArea == lastSafeArea) return;
            lastSafeArea = safeArea;

            safeAreaRoot.anchorMin = new Vector2(
                safeArea.xMin / Screen.width,
                safeArea.yMin / Screen.height);
            safeAreaRoot.anchorMax = new Vector2(
                safeArea.xMax / Screen.width,
                safeArea.yMax / Screen.height);
            safeAreaRoot.offsetMin = Vector2.zero;
            safeAreaRoot.offsetMax = Vector2.zero;
        }

        private void BuildScreen()
        {
            if (EventSystem.current == null)
            {
                GameObject eventSystemObject = new GameObject("MDT Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystemObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }

            GameObject canvasObject = new GameObject("Mobile MDT Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject safeAreaObject = new GameObject("MDT Safe Area", typeof(RectTransform));
            safeAreaObject.transform.SetParent(canvasObject.transform, false);
            safeAreaRoot = safeAreaObject.GetComponent<RectTransform>();
            ApplySafeArea();

            window = Panel("MDT Window", safeAreaRoot, new Color(.035f,.055f,.075f,.97f));
            root = window.GetComponent<RectTransform>();
            root.anchorMin = new Vector2(.025f,.04f);
            root.anchorMax = new Vector2(.975f,.96f);
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            Text("SHERIFF MOBILE DATA TERMINAL", window.transform, 34, TextAlignmentOptions.Left,
                new Vector2(.025f,.91f), new Vector2(.72f,.99f));
            statusText = Text("UNIT " + unitName + "  |  READY", window.transform, 22,
                TextAlignmentOptions.Right, new Vector2(.68f,.92f), new Vector2(.86f,.99f));
            MakeButton("CLOSE", window.transform, new Vector2(.88f,.92f), new Vector2(.98f,.99f),
                () => SetVisible(false));

            Panel("Call List Panel", window.transform, new Color(.07f,.095f,.12f,1f),
                new Vector2(.015f,.035f), new Vector2(.32f,.90f));
            Panel("Case Panel", window.transform, new Color(.07f,.095f,.12f,1f),
                new Vector2(.335f,.035f), new Vector2(.985f,.90f));

            Transform left = window.transform.Find("Call List Panel");
            Text("ACTIVE CALLS", left, 25, TextAlignmentOptions.Left,
                new Vector2(.05f,.91f), new Vector2(.95f,.99f));
            ScrollArea list = CreateScrollArea(left, new Vector2(.035f,.035f), new Vector2(.965f,.89f));
            callList = list.content;

            Transform right = window.transform.Find("Case Panel");
            MakeButton("DETAILS", right, new Vector2(.01f,.91f), new Vector2(.145f,.99f), () => SetTab("DETAILS"));
            MakeButton("WITNESSES", right, new Vector2(.15f,.91f), new Vector2(.285f,.99f), () => SetTab("WITNESSES"));
            MakeButton("REPORTS", right, new Vector2(.29f,.91f), new Vector2(.425f,.99f), () => SetTab("REPORTS"));
            MakeButton("TICKETS", right, new Vector2(.43f,.91f), new Vector2(.565f,.99f), () => SetTab("TICKETS"));
            MakeButton("HISTORY", right, new Vector2(.57f,.91f), new Vector2(.705f,.99f), () => SetTab("HISTORY"));
            MakeButton("BOOKINGS", right, new Vector2(.71f,.91f), new Vector2(.845f,.99f), () => SetTab("BOOKINGS"));
            MakeButton("CASES", right, new Vector2(.85f,.91f), new Vector2(.985f,.99f), () => SetTab("CASES"));
            ScrollArea detail = CreateScrollArea(right, new Vector2(.025f,.16f), new Vector2(.975f,.89f));
            detailsContent = detail.content;
            CreateActionButtons(right);
            CreateFloatingToggle(safeAreaRoot);
            Refresh();
        }

        private void CreateActionButtons(Transform parent)
        {
            string[] labels = { "ACCEPT", "EN ROUTE", "ON SCENE", "RESOLVE", "CANCEL" };
            System.Action[] actions = {
                () => RunAction(mdt.AcceptSelectedCall(unitName)),
                () => RunAction(mdt.MarkSelectedEnRoute()),
                () => RunAction(mdt.MarkSelectedOnScene()),
                () => RunAction(mdt.ResolveSelectedCall("Call completed")),
                () => RunAction(mdt.CancelSelectedCall("Cancelled by unit"))
            };
            for (int i = 0; i < labels.Length; i++)
            {
                float min = .02f + i * .197f;
                MakeButton(labels[i], parent, new Vector2(min,.035f),
                    new Vector2(min + .185f,.14f), actions[i]);
            }
        }

        private void CreateFloatingToggle(Transform parent)
        {
            MakeButton("MDT", parent, new Vector2(.86f,.02f), new Vector2(.98f,.09f),
                () => SetVisible(!visible));
        }

        private void SetTab(string tab)
        {
            activeTab = tab;
            RefreshDetails();
        }

        private void RunAction(bool success)
        {
            statusText.text = success ? "UNIT " + unitName + "  |  UPDATED" :
                "UNIT " + unitName + "  |  ACTION NOT AVAILABLE";
            Refresh();
        }

        private void Refresh()
        {
            if (mdt == null || callList == null) return;
            foreach (GameObject row in callRows) if (row != null) Destroy(row);
            callRows.Clear();

            IReadOnlyList<DispatchCall> calls = mdt.Calls;
            for (int i = 0; i < calls.Count; i++)
            {
                DispatchCall call = calls[i];
                string callId = call.callId;
                GameObject row = MakeButtonObject(call.callId + "  |  " + call.priority + "\n" +
                    call.title + "\n" + call.status + "  •  " + call.receivedAtGameTime,
                    callList, () => { mdt.SelectCall(callId); activeTab = "DETAILS"; Refresh(); });
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 112);
                callRows.Add(row);
            }
            statusText.text = "UNIT " + unitName + "  |  " + (mdt.CanOperateDispatch ? "ON DUTY" : "OFF DUTY") + "  |  " + calls.Count + " CALL(S)";
            RefreshDetails();
        }

        private void RefreshDetails()
        {
            if (detailsContent == null) return;
            ClearChildren(detailsContent);
            if (activeTab == "CASES")
            {
                AddContentText("CASE FILE SEARCH", 28);
                TMP_InputField search = CreateCaseSearchInput(detailsContent, caseSearchQuery);
                search.onValueChanged.AddListener(value => caseSearchQuery = value);
                GameObject searchButton = MakeButtonObject("SEARCH CASES", detailsContent,
                    () => { caseSearchQuery = search.text; selectedCaseId = string.Empty; RefreshDetails(); });
                searchButton.AddComponent<LayoutElement>().preferredHeight = 58f;

                List<string> ids = mdt.SearchCaseIds(caseSearchQuery);
                AddContentText(ids.Count + " CASE FILE(S) FOUND", 20);
                foreach (string id in ids)
                {
                    CaseFileSnapshot item = mdt.FindCase(id);
                    if (item == null) continue;
                    string summary = id + "  |  " + item.TotalRecords + " RECORD(S)\n" +
                        "REPORTS " + item.reports.Count + "  |  WITNESSES " + item.witnessStatements.Count +
                        "  |  DISPATCH " + item.dispatchCalls.Count + "  |  CITATIONS " + item.citations.Count +
                        "  |  BOOKINGS " + item.bookings.Count;
                    GameObject row = MakeButtonObject(summary, detailsContent,
                        () => { selectedCaseId = id; RefreshDetails(); });
                    row.AddComponent<LayoutElement>().preferredHeight = 100f;
                }

                if (!string.IsNullOrEmpty(selectedCaseId))
                {
                    CaseFileSnapshot selected = mdt.FindCase(selectedCaseId);
                    if (selected != null)
                    {
                        AddContentText("SELECTED CASE: " + selected.caseId, 25);
                        foreach (IncidentReport report in selected.reports)
                            AddContentText("REPORT " + report.incidentNumber + " | " + report.category +
                                "\n" + report.actionTaken + " — " + report.outcome, 19);
                        foreach (WitnessStatement witness in selected.witnessStatements)
                            AddContentText("WITNESS " + witness.statementId + " | " + witness.witnessName +
                                "\n" + witness.observationType + " — " + witness.incidentDescription, 19);
                        foreach (DispatchCall dispatchCall in selected.dispatchCalls)
                            AddContentText("DISPATCH " + dispatchCall.callId + " | " + dispatchCall.status +
                                "\n" + dispatchCall.title + " — " + dispatchCall.disposition, 19);
                        foreach (TrafficCitation citation in selected.citations)
                            AddContentText("CITATION " + citation.citationNumber + " | $" + citation.fineAmount +
                                " | " + citation.paymentStatus + "\n" + citation.violations, 19);
                        foreach (ArrestBookingRecord booking in selected.bookings)
                            AddContentText("BOOKING " + booking.bookingId + " | " + booking.status +
                                "\n" + booking.personName + " — " + booking.arrestReason, 19);
                    }
                }
                AddContentText("Case files group local fictional gameplay records only. They do not represent real law-enforcement records.", 18);
                return;
            }

            if (activeTab == "HISTORY")
            {
                AddContentText("REPEAT DRIVER HISTORY", 28);
                IReadOnlyList<DriverHistoryRecord> history = mdt.DriverHistory;
                if (history.Count == 0)
                    AddContentText("No prior warnings or citations are recorded. Driver history is created after a warning or citation.", 22);
                foreach (DriverHistoryRecord record in history)
                {
                    AddContentText(record.driverName + "  |  " + record.licenseNumber + "  |  " + record.plateNumber +
                        "\nSTOPS: " + record.totalStops + "  |  WARNINGS: " + record.warningCount +
                        "  |  CITATIONS: " + record.citationCount +
                        "\nLAST CONTACT: " + record.lastEncounterAt + "  |  " + record.lastOutcome, 22);
                    int eventCount = record.events != null ? record.events.Count : 0;
                    int firstEvent = Mathf.Max(0, eventCount - 5);
                    for (int i = eventCount - 1; i >= firstEvent; i--)
                    {
                        DriverHistoryEvent item = record.events[i];
                        AddContentText(item.recordedAt + "  |  " + item.action +
                            (string.IsNullOrEmpty(item.citationNumber) ? "" : " " + item.citationNumber) +
                            "\n" + item.details, 19);
                    }
                }
                AddContentText("History is local fictional gameplay data. It is not a real DMV, court, or law-enforcement record.", 18);
                return;
            }

            if (activeTab == "BOOKINGS")
            {
                AddContentText("ARREST & BOOKING REGISTER", 28);
                IReadOnlyList<ArrestBookingRecord> bookings = mdt.Bookings;
                if (bookings.Count == 0) AddContentText("No arrest bookings have been created.", 22);
                foreach (ArrestBookingRecord booking in bookings)
                {
                    AddContentText(booking.bookingId + "  |  " + booking.status + "\n" +
                        booking.personName + "  |  " + booking.identificationNumber + "\n" +
                        "REASON: " + booking.arrestReason + "\nARRESTED: " + booking.arrestedAt +
                        (string.IsNullOrEmpty(booking.bookedAt) ? "" : "\nBOOKED: " + booking.bookedAt) +
                        (string.IsNullOrEmpty(booking.releasedAt) ? "" : "\nRELEASED: " + booking.releasedAt), 22);
                    AddContentText("PROPERTY INVENTORY\n" +
                        (booking.propertyInventory == null || booking.propertyInventory.Count == 0
                            ? "No property listed"
                            : string.Join("\n", booking.propertyInventory)), 19);
                    if (booking.status == BookingStatus.AwaitingTransport)
                    {
                        AddContentText("AWAITING VEHICLE TRANSPORT. Drive the patrol SUV to the Marion County Jail Intake bay and complete the transport from the vehicle HUD.", 18);
                    }
                    else if (booking.status == BookingStatus.Booked)
                    {
                        GameObject releaseButton = MakeButtonObject("RELEASE " + booking.bookingId,
                            detailsContent, () => { mdt.ReleaseBookedPerson(booking.bookingId); RefreshDetails(); });
                        releaseButton.AddComponent<LayoutElement>().preferredHeight = 58f;
                    }
                }
                AddContentText("Fictional local gameplay records only. Property entries are placeholder custody inventory, not a real search or evidence record.", 18);
                return;
            }

            if (activeTab == "TICKETS")
            {
                AddContentText("TRAFFIC CITATION LEDGER", 28);
                IReadOnlyList<TrafficCitation> tickets = mdt.Citations;
                if (tickets.Count == 0) AddContentText("No saved traffic citations.", 22);
                foreach (TrafficCitation ticket in tickets)
                {
                    AddContentText(ticket.citationNumber + "  |  $" + ticket.fineAmount +
                        "  |  " + ticket.paymentStatus + "\n" +
                        ticket.driverName + "  |  " + ticket.plateNumber + "\n" +
                        "LICENSE: " + ticket.licenseNumber + "\n" +
                        "ISSUED: " + ticket.issuedAt + "  |  UNIT: " + ticket.officerUnit + "\n" +
                        "LOCATION: " + ticket.location + "\n" +
                        "VIOLATIONS: " + ticket.violations, 22);
                    if (ticket.paymentStatus == CitationPaymentStatus.Outstanding)
                    {
                        GameObject paidButton = MakeButtonObject("MARK " + ticket.citationNumber + " PAID",
                            detailsContent, () => {
                                mdt.SetCitationPaymentStatus(ticket.citationNumber, CitationPaymentStatus.Paid);
                                RefreshDetails();
                            });
                        paidButton.AddComponent<LayoutElement>().preferredHeight = 58f;
                    }
                }
                AddContentText("Ticket records are saved locally as fictional gameplay data. Fines do not represent real Florida court amounts.", 18);
                return;
            }

            if (activeTab == "DETAILS")
            {
                DeputyCareerProfile career = mdt.CareerProfile;
                if (career != null)
                    AddContentText("CAREER  |  " + mdt.CurrentRank +
                        "  |  XP " + career.experiencePoints +
                        "  |  NEXT RANK " + mdt.ExperienceToNextRank + " XP" +
                        "  |  COMPLETED SHIFTS " + career.completedShifts, 19);

                AddContentText("VEHICLE OWNERSHIP / GARAGE REGISTRY", 22);
                if (mdt.VehicleOwnerships.Count == 0)
                    AddContentText("No vehicles are registered to this profile.", 17);
                foreach (VehicleOwnershipRecord vehicleRecord in mdt.VehicleOwnerships)
                {
                    if (vehicleRecord == null) continue;
                    AddContentText(vehicleRecord.displayName +
                        "\n" + vehicleRecord.ownershipType +
                        "  |  " + (vehicleRecord.isStored ? "STORED" : "ASSIGNED") +
                        "\nGARAGE: " + vehicleRecord.garageId +
                        "  |  SLOT: " + vehicleRecord.garageSlotId +
                        "\nFUEL " + vehicleRecord.fuelPercent + "%  |  CONDITION " +
                        vehicleRecord.conditionPercent + "%  |  ODOMETER " +
                        vehicleRecord.odometerKm.ToString("0.0") + " km", 17);
                }
                AddContentText("Vehicle entries are ownership metadata only. No civilian vehicle spawning, garage door, driving selection, or production vehicle models are connected.", 16);

                PatrolShiftRecord activeShift = mdt.ActiveShift;
                if (activeShift != null)
                    AddContentText("ACTIVE SHIFT  |  " + activeShift.shiftId +
                        "\nUNIT " + activeShift.unitCallsign +
                        "  |  ASSIGNMENT " + activeShift.patrolAssignment +
                        "\nSTARTED " + activeShift.startedAt, 19);
                else if (mdt.RecentShifts.Count > 0)
                    AddContentText("LAST SHIFT  |  " + mdt.RecentShifts[0].summary, 19);

                AddContentText("PATROL BEAT OPTIONS", 21);
                foreach (PatrolZone zone in mdt.PatrolZones)
                {
                    if (zone == null) continue;
                    if (zone.isPlayable)
                    {
                        GameObject zoneButton = MakeButtonObject("ASSIGN BEAT: " + zone.displayName,
                            detailsContent, () => { mdt.SetActivePatrolAssignment(zone.zoneId); RefreshDetails(); });
                        zoneButton.AddComponent<LayoutElement>().preferredHeight = 50f;
                        AddContentText(zone.description, 16);
                    }
                    else
                    {
                        AddContentText("PLANNED: " + zone.displayName + " — " + zone.description, 16);
                    }
                }

                if (mdt.EquipmentProfile != null)
                {
                    AddContentText("DUTY-BELT LOADOUT", 22);
                    AddContentText("RADIO: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.Radio) +
                        "  |  LIGHT: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.Flashlight) +
                        "\nRESTRAINTS: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.Restraints) +
                        "  |  MEDICAL: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.Medical) +
                        "\nBODY CAMERA: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.BodyCamera) +
                        "  |  VEST: " + mdt.GetEquippedEquipmentName(DeputyEquipmentSlot.ProtectiveVest), 18);
                    AddContentText("Loadout changes are available only while off duty. Equipment entries are metadata; visual gear and gameplay effects are not implemented.", 17);
                }

                if (mdt.AppearanceProfile != null)
                {
                    AddContentText("UNIFORM & APPEARANCE", 22);
                    AddContentText("ROLE: " + mdt.AppearanceProfile.role +
                        "  |  DEPARTMENT: " + mdt.AppearanceProfile.departmentId +
                        "\nUNIFORM: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Uniform) +
                        "\nSHIRT: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Shirt) +
                        "  |  TROUSERS: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Trousers) +
                        "\nBOOTS: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Boots) +
                        "  |  HEADWEAR: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Headwear) +
                        "\nBADGE: " + mdt.GetAppearanceName(DeputyAppearanceSlot.Badge), 18);
                    AddContentText("Appearance changes are off-duty only. These selections are metadata; no clothing meshes or character rendering changes are implemented.", 17);
                }

                AddContentText("RADIO  |  " + mdt.CurrentRadioChannel, 22);
                foreach (string channel in mdt.AvailableRadioChannels)
                {
                    string selectedChannel = channel;
                    GameObject channelButton = MakeButtonObject(
                        (selectedChannel == mdt.CurrentRadioChannel ? "● " : "") + selectedChannel,
                        detailsContent, () => { mdt.SetRadioChannel(selectedChannel); RefreshDetails(); });
                    channelButton.AddComponent<LayoutElement>().preferredHeight = 48f;
                }
                IReadOnlyList<RadioEventRecord> radioEvents = mdt.RadioEvents;
                int firstRadioEvent = Mathf.Max(0, radioEvents.Count - 5);
                if (radioEvents.Count == 0) AddContentText("No radio events recorded this profile.", 18);
                for (int i = firstRadioEvent; i < radioEvents.Count; i++)
                {
                    RadioEventRecord radioEvent = radioEvents[i];
                    AddContentText(radioEvent.recordedAt + "  |  " + radioEvent.unitCallsign +
                        "  |  " + radioEvent.eventType + "\n" + radioEvent.message, 17);
                }
                AddContentText("Radio is local text event logging only. No voice chat, live radio audio, or multiplayer transmission is implemented.", 16);

                AddContentText("BACKUP REQUESTS", 22);
                DispatchCall selectedForBackup = mdt.SelectedCall;
                if (selectedForBackup != null && mdt.CanOperateDispatch)
                {
                    GameObject requestButton = MakeButtonObject("REQUEST BACKUP FOR " + selectedForBackup.callId,
                        detailsContent, () => {
                            mdt.RequestBackup("Assistance requested for " + selectedForBackup.callId, selectedForBackup.location);
                            RefreshDetails();
                        });
                    requestButton.AddComponent<LayoutElement>().preferredHeight = 52f;
                }
                IReadOnlyList<BackupRequestRecord> backupRequests = mdt.BackupRequests;
                int firstBackup = Mathf.Max(0, backupRequests.Count - 5);
                if (backupRequests.Count == 0) AddContentText("No backup requests recorded.", 18);
                for (int i = firstBackup; i < backupRequests.Count; i++)
                {
                    BackupRequestRecord request = backupRequests[i];
                    AddContentText(request.requestId + "  |  " + request.status +
                        "\nREQUESTING: " + request.requestingUnit +
                        "  |  RESPONDING: " + (string.IsNullOrEmpty(request.respondingUnit) ? "UNASSIGNED" : request.respondingUnit) +
                        "\n" + request.reason + "  |  " + request.updatedAt, 17);

                    if (mdt.CanOperateDispatch && request.status == BackupRequestStatus.Requested)
                        AddSmallAction("SIMULATE OCALA-2 ACK", () => mdt.AcknowledgeBackup(request.requestId, "OCALA-2"));
                    else if (mdt.CanOperateDispatch && request.status == BackupRequestStatus.Acknowledged)
                        AddSmallAction("MARK BACKUP EN ROUTE", () => mdt.MarkBackupEnRoute(request.requestId));
                    else if (mdt.CanOperateDispatch && request.status == BackupRequestStatus.EnRoute)
                        AddSmallAction("MARK BACKUP ON SCENE", () => mdt.MarkBackupOnScene(request.requestId));
                    else if (mdt.CanOperateDispatch && request.status == BackupRequestStatus.OnScene)
                        AddSmallAction("MARK BACKUP CLEARED", () => mdt.MarkBackupCleared(request.requestId));

                    if (mdt.CanOperateDispatch && (request.status == BackupRequestStatus.Requested ||
                        request.status == BackupRequestStatus.Acknowledged || request.status == BackupRequestStatus.EnRoute))
                        AddSmallAction("CANCEL BACKUP REQUEST", () => mdt.CancelBackup(request.requestId, "Cancelled by requesting unit"));
                }
                AddContentText("Responding unit actions are simulated local state. No AI deputy is spawned and no networked unit is dispatched.", 16);
            }

            DispatchCall call = mdt.SelectedCall;
            if (call == null)
            {
                AddContentText("SELECT A CALL", 30);
                AddContentText("No dispatch call selected. New calls published by the world incident system will appear in the list.", 22);
                return;
            }

            if (activeTab == "DETAILS")
            {
                AddContentText(call.callId + "   /   " + call.priority + "   /   " + call.status, 28);
                AddContentText(call.title, 32);
                AddContentText("RECEIVED: " + call.receivedAtGameTime + "\nUNIT: " + call.assignedUnit +
                    "\nSOURCE: " + call.sourceIncidentId, 21);
                AddContentText("INCIDENT\n" + call.description, 23);
                AddContentText("SUBJECT\n" + (string.IsNullOrEmpty(call.subjectDescription) ? "Not provided" : call.subjectDescription), 22);
                AddContentText("WORLD POSITION\nX " + call.location.x.ToString("0.0") +
                    "   Y " + call.location.y.ToString("0.0") + "   Z " + call.location.z.ToString("0.0"), 20);
                if (!string.IsNullOrEmpty(call.disposition)) AddContentText("DISPOSITION\n" + call.disposition, 22);
                AddContentText("Use the action bar to update this call. Actions are validated by dispatch status.", 19);
            }
            else if (activeTab == "WITNESSES")
            {
                AddContentText("WITNESS STATEMENTS", 28);
                List<WitnessStatement> items = mdt.GetSelectedWitnessStatements();
                if (items.Count == 0) AddContentText("No witness statements linked to this incident.", 22);
                foreach (WitnessStatement item in items)
                    AddContentText(item.witnessName + "  |  " + item.observationType +
                        "\nConfidence estimate: " + Mathf.RoundToInt(item.confidence * 100f) + "%" +
                        "\n" + item.incidentDescription + "\nSubject: " + item.subjectDescription, 22);
                AddContentText("Observation confidence is an estimate, not a determination of guilt or credibility.", 18);
            }
            else
            {
                AddContentText("RELATED INCIDENT REPORTS", 28);
                List<IncidentReport> items = mdt.GetSelectedReports();
                if (items.Count == 0) AddContentText("No reports linked to this incident yet.", 22);
                foreach (IncidentReport item in items)
                    AddContentText(item.incidentNumber + "  |  " + item.category + "\n" +
                        item.recordedAt + "\nAction: " + item.actionTaken + "\nOutcome: " + item.outcome +
                        "\n" + item.narrative, 21);
            }
        }

        private static TMP_InputField CreateCaseSearchInput(Transform parent, string value)
        {
            GameObject go = new GameObject("Case Search Input", typeof(RectTransform),
                typeof(Image), typeof(TMP_InputField));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 62);
            Image background = go.GetComponent<Image>();
            background.color = new Color(.10f,.14f,.18f,1f);

            TMP_InputField input = go.GetComponent<TMP_InputField>();
            input.targetGraphic = background;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.contentType = TMP_InputField.ContentType.Standard;

            TextMeshProUGUI text = Text(value, go.transform, 22, TextAlignmentOptions.Left,
                Vector2.zero, Vector2.one);
            text.rectTransform.offsetMin = new Vector2(12,4);
            text.rectTransform.offsetMax = new Vector2(-12,-4);
            text.raycastTarget = false;
            input.textComponent = text;

            TextMeshProUGUI placeholder = Text("Enter case ID", go.transform, 21,
                TextAlignmentOptions.Left, Vector2.zero, Vector2.one);
            placeholder.color = new Color(.65f,.7f,.75f,.8f);
            placeholder.rectTransform.offsetMin = new Vector2(12,4);
            placeholder.rectTransform.offsetMax = new Vector2(-12,-4);
            placeholder.raycastTarget = false;
            input.placeholder = placeholder;
            input.text = value ?? string.Empty;
            go.AddComponent<LayoutElement>().preferredHeight = 62f;
            return input;
        }

        private void AddSmallAction(string label, UnityEngine.Events.UnityAction action)
        {
            GameObject button = MakeButtonObject(label, detailsContent, () =>
            {
                action?.Invoke();
                RefreshDetails();
            });
            button.AddComponent<LayoutElement>().preferredHeight = 48f;
        }

        private void AddContentText(string value, int size)
        {
            TextMeshProUGUI label = Text(value, detailsContent, size, TextAlignmentOptions.TopLeft,
                Vector2.zero, Vector2.one);
            label.rectTransform.sizeDelta = new Vector2(0, Mathf.Max(65, size * 3.2f));
            label.rectTransform.anchorMin = new Vector2(0,1);
            label.rectTransform.anchorMax = new Vector2(1,1);
            label.rectTransform.pivot = new Vector2(.5f,1);
            label.gameObject.AddComponent<LayoutElement>().preferredHeight = Mathf.Max(65, size * 3.2f);
        }

        private void ApplyResponsiveLayout()
        {
            bool portrait = Screen.height > Screen.width;
            Transform left = window.transform.Find("Call List Panel");
            Transform right = window.transform.Find("Case Panel");
            if (left == null || right == null) return;
            RectTransform l = left.GetComponent<RectTransform>();
            RectTransform r = right.GetComponent<RectTransform>();
            if (portrait)
            {
                l.anchorMin = new Vector2(.015f,.53f); l.anchorMax = new Vector2(.985f,.90f);
                r.anchorMin = new Vector2(.015f,.035f); r.anchorMax = new Vector2(.985f,.51f);
            }
            else
            {
                l.anchorMin = new Vector2(.015f,.035f); l.anchorMax = new Vector2(.32f,.90f);
                r.anchorMin = new Vector2(.335f,.035f); r.anchorMax = new Vector2(.985f,.90f);
            }
            l.offsetMin = l.offsetMax = Vector2.zero;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        private void SetVisible(bool value)
        {
            visible = value;
            if (window != null) window.SetActive(value);
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--) Destroy(parent.GetChild(i).gameObject);
        }

        private static GameObject Panel(string name, Transform parent, Color color,
            Vector2? min = null, Vector2? max = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min ?? Vector2.zero;
            rect.anchorMax = max ?? Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static TextMeshProUGUI Text(string value, Transform parent, int size,
            TextAlignmentOptions alignment, Vector2 min, Vector2 max)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = new Vector2(8,4);
            TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
            label.text = value; label.fontSize = size; label.color = Color.white;
            label.alignment = alignment; label.enableWordWrapping = true;
            return label;
        }

        private static void MakeButton(string label, Transform parent, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
        {
            GameObject go = MakeButtonObject(label, parent, action);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = new Vector2(3,3);
        }

        private static GameObject MakeButtonObject(string label, Transform parent, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Button - " + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>(); image.color = new Color(.12f,.22f,.30f,1);
            Button button = go.GetComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            Text(label, go.transform, 19, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            return go;
        }

        private sealed class Scroll
        {
            public RectTransform content;
        }

        private static Scroll CreateScrollArea(Transform parent, Vector2 min, Vector2 max)
        {
            GameObject viewportObject = new GameObject("Scroll View", typeof(RectTransform), typeof(Image),
                typeof(Mask), typeof(ScrollRect));
            viewportObject.transform.SetParent(parent, false);
            RectTransform viewport = viewportObject.GetComponent<RectTransform>();
            viewport.anchorMin = min; viewport.anchorMax = max; viewport.offsetMin = viewport.offsetMax = new Vector2(8,6);
            viewportObject.GetComponent<Image>().color = new Color(0,0,0,.12f);
            viewportObject.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentObject = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObject.transform.SetParent(viewportObject.transform, false);
            RectTransform content = contentObject.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0,1); content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f,1); content.offsetMin = content.offsetMax = Vector2.zero;
            VerticalLayoutGroup layout = contentObject.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8; layout.padding = new RectOffset(8,8,8,8);
            layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
            ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect scroll = viewportObject.GetComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = false; scroll.vertical = true;
            return new Scroll { content = content };
        }
    }
}
