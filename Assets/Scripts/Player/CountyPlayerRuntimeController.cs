using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Creates the first mobile-controllable player/patrol-vehicle loop in the runtime county.
    /// Touch UI is deliberately simple and temporary; replace with a polished HUD later.
    /// </summary>
    public sealed class CountyPlayerRuntimeController : MonoBehaviour
    {
        private ThirdPersonWalker walker;
        private PatrolVehicleController vehicle;
        private PatrolVehicleController patrolVehicleController;
        private Transform personalVehicleThird;
        private Transform personalVehicleFirst;
        private CountyEmergencyLightbar lightbar;
        private CountyTrafficVehicleAgent nearbyTrafficVehicle;
        private CountyTrafficVehicleAgent activeTrafficStop;
        private TrafficStopDriverProfile activeDriverProfile;
        private TrafficStopDriverBehavior activeDriverBehavior;
        private IncidentReportBook reportBook;
        private TrafficCitationBook citationBook;
        private TrafficDriverHistoryBook driverHistoryBook;
        private ArrestBookingBook arrestBookingBook;
        private Transform worldRoot;
        private CivilianCharacter escortedPrisoner;
        private string escortedBookingId;
        private Vector3 escortedPrisonerOriginalScale;
        private Collider escortedPrisonerCollider;
        private bool escortedColliderWasEnabled;
        private bool prisonerSeated;
        private readonly Vector3 jailIntakePosition = new Vector3(-102f, 0f, -15f);
        private bool trafficStopDecisionRecorded;
        private readonly Collider[] trafficBuffer = new Collider[48];
        private readonly Collider[] emergencyYieldBuffer = new Collider[48];
        private float nextEmergencyYieldScanTime;
        private CameraModeController cameraModes;
        private CharacterController characterController;
        private GameObject player;
        private GameObject patrolVehicle;
        private Transform footThird;
        private Transform footFirst;
        private Transform vehicleThird;
        private Transform vehicleFirst;
        private bool inVehicle;
        private CountyDutyState dutyState;
        private DepartmentSelectionManager departmentManager;
        private DeputyCareerBook careerBook;
        private VehicleOwnershipBook vehicleOwnershipBook;
        private VehiclePrefabReadinessGate vehiclePrefabReadinessGate;
        private VehicleGarageLifecycle vehicleGarageLifecycle;
        private PursuitStateMachine pursuitState;
        private ResidentialGarageSlot homeGarageSlot;
        private PatrolShiftBook shiftBook;
        private DeputyEquipmentBook equipmentBook;
        private DeputyAppearanceBook appearanceBook;
        private RadioEventBook radioBook;
        private BackupRequestBook backupBook;
        private PatrolZoneManager patrolZoneManager;
        private ConvenienceStoreInteraction convenienceStore;
        private VehicleServicePoint vehicleServicePoint;
        private bool vehicleServiceOpen;
        private string vehicleServiceStatus = string.Empty;
        private StoreEconomyBook storeEconomy;
        private ResidentialHomeInteraction homeInteraction;
        private string storeStatusMessage = string.Empty;
        private bool homeStorageOpen;
        private bool wardrobeOpen;
        private string homeStorageStatusMessage = string.Empty;
        private OfficerInteractionController interactions;
        private readonly Collider[] focusBuffer = new Collider[32];
        private CivilianCharacter focusedCivilian;
        private Vector2 moveInput;
        private float throttle;
        private float steering;
        private MobilePerformanceBootstrap performanceSettings;
        private bool settingsOpen;
        private MobileTouchControls touchControls;
        private bool touchMoveLeft, touchMoveRight, touchMoveUp, touchMoveDown, touchSprint;
        private bool touchSteerLeft, touchSteerRight, touchGas, touchBrake;


        public void Initialize(Transform worldRoot)
        {
            this.worldRoot = worldRoot;
            convenienceStore = worldRoot.GetComponentInChildren<ConvenienceStoreInteraction>();
            vehicleServicePoint = worldRoot.GetComponentInChildren<VehicleServicePoint>();
            homeInteraction = worldRoot.GetComponentInChildren<ResidentialHomeInteraction>();
            storeEconomy = worldRoot.GetComponent<StoreEconomyBook>();
            if (storeEconomy == null)
                storeEconomy = worldRoot.gameObject.AddComponent<StoreEconomyBook>();
            if (worldRoot.GetComponent<SaveProfileManager>() == null)
                worldRoot.gameObject.AddComponent<SaveProfileManager>();
            departmentManager = worldRoot.GetComponent<DepartmentSelectionManager>();
            if (departmentManager == null)
                departmentManager = worldRoot.gameObject.AddComponent<DepartmentSelectionManager>();
            vehicleOwnershipBook = worldRoot.GetComponent<VehicleOwnershipBook>();
            vehiclePrefabReadinessGate = worldRoot.GetComponent<VehiclePrefabReadinessGate>();
            if (vehicleOwnershipBook == null)
                vehicleOwnershipBook = worldRoot.gameObject.AddComponent<VehicleOwnershipBook>();
            homeGarageSlot = worldRoot.GetComponentInChildren<ResidentialGarageSlot>();
            if (vehicleOwnershipBook != null && homeGarageSlot != null)
                vehicleOwnershipBook.AssignGarageSlot("PLAYER_STARTER_SEDAN",
                    homeGarageSlot.GarageId, homeGarageSlot.SlotId);
            vehicleGarageLifecycle = worldRoot.GetComponent<VehicleGarageLifecycle>();
            if (vehicleGarageLifecycle == null)
                vehicleGarageLifecycle = worldRoot.gameObject.AddComponent<VehicleGarageLifecycle>();
            vehicleGarageLifecycle.Configure(vehiclePrefabReadinessGate, vehicleOwnershipBook, homeGarageSlot);
            pursuitState = worldRoot.GetComponent<PursuitStateMachine>();
            if (pursuitState == null)
                pursuitState = worldRoot.gameObject.AddComponent<PursuitStateMachine>();
            careerBook = worldRoot.GetComponent<DeputyCareerBook>();
            if (careerBook == null)
                careerBook = worldRoot.gameObject.AddComponent<DeputyCareerBook>();
            patrolZoneManager = worldRoot.GetComponent<PatrolZoneManager>();
            if (patrolZoneManager == null)
                patrolZoneManager = worldRoot.gameObject.AddComponent<PatrolZoneManager>();
            shiftBook = worldRoot.GetComponent<PatrolShiftBook>();
            if (shiftBook == null)
                shiftBook = worldRoot.gameObject.AddComponent<PatrolShiftBook>();
            performanceSettings = worldRoot.GetComponent<MobilePerformanceBootstrap>();
            dutyState = gameObject.AddComponent<CountyDutyState>();
            equipmentBook = worldRoot.GetComponent<DeputyEquipmentBook>();
            if (equipmentBook == null)
                equipmentBook = worldRoot.gameObject.AddComponent<DeputyEquipmentBook>();
            if (equipmentBook != null) equipmentBook.ConfigureDutyState(dutyState);
            appearanceBook = worldRoot.GetComponent<DeputyAppearanceBook>();
            if (appearanceBook == null)
                appearanceBook = worldRoot.gameObject.AddComponent<DeputyAppearanceBook>();
            if (appearanceBook != null) appearanceBook.ConfigureDutyState(dutyState);
            radioBook = worldRoot.GetComponent<RadioEventBook>();
            if (radioBook == null)
                radioBook = worldRoot.gameObject.AddComponent<RadioEventBook>();
            if (radioBook != null) radioBook.Configure(dutyState, departmentManager);
            backupBook = worldRoot.GetComponent<BackupRequestBook>();
            if (backupBook == null)
                backupBook = worldRoot.gameObject.AddComponent<BackupRequestBook>();
            if (backupBook != null) backupBook.Configure(dutyState, departmentManager, radioBook);
            if (shiftBook != null)
            {
                shiftBook.ConfigureBackupBook(backupBook);
                shiftBook.ConfigurePatrolZones(patrolZoneManager);
                shiftBook.ConfigureRadioBook(radioBook);
                shiftBook.ConfigureDutyBlocker(HasOutstandingDutyWork);
            }
            DispatchCallManager dispatchManager = worldRoot.GetComponent<DispatchCallManager>();
            if (dispatchManager != null)
            {
                dispatchManager.ConfigureDutyState(dutyState);
                dispatchManager.ConfigureRadioBook(radioBook);
            }
            if (shiftBook != null && !shiftBook.StartShift(
                departmentManager != null ? departmentManager.CurrentUnitCallsign : "OCALA-1"))
            {
                dutyState.SetDuty(false);
                Debug.LogWarning("Could not resume or start the current patrol shift; duty was disabled.");
            }
            reportBook = worldRoot.GetComponent<IncidentReportBook>();
            if (worldRoot.GetComponent<CaseFileIndex>() == null)
                worldRoot.gameObject.AddComponent<CaseFileIndex>();
            citationBook = worldRoot.GetComponent<TrafficCitationBook>();
            driverHistoryBook = worldRoot.GetComponent<TrafficDriverHistoryBook>();
            arrestBookingBook = worldRoot.GetComponent<ArrestBookingBook>();
            SaveIntegrityAuditResult saveAudit = SaveIntegrityAudit.Run(
                reportBook,
                worldRoot.GetComponent<WitnessStatementBook>(),
                worldRoot.GetComponent<DispatchCallManager>(),
                citationBook,
                arrestBookingBook,
                careerBook,
                shiftBook,
                backupBook,
                radioBook,
                patrolZoneManager,
                storeEconomy,
                vehicleOwnershipBook);
            LocalSaveDiagnostics.RecordAudit(saveAudit);
            if (arrestBookingBook != null) arrestBookingBook.BookingsChanged += HandleBookingsChanged;
            interactions = worldRoot.GetComponent<OfficerInteractionController>();
            if (interactions != null)
            {
                interactions.ConfigureDutyState(dutyState);
                interactions.ArrestCompleted += HandleArrestCompleted;
            }
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player Deputy";
            player.transform.SetParent(worldRoot, false);
            player.transform.position = new Vector3(-6.5f, 1f, -26.5f);
            var capsule = player.GetComponent<CapsuleCollider>();
            if (capsule) Destroy(capsule);
            characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.8f;
            characterController.radius = .32f;
            characterController.center = new Vector3(0f, .9f, 0f);
            walker = player.AddComponent<ThirdPersonWalker>();
            if (vehicleGarageLifecycle != null)
                vehicleGarageLifecycle.Configure(vehiclePrefabReadinessGate, vehicleOwnershipBook,
                    homeGarageSlot, player.transform);

            patrolVehicle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            patrolVehicle.name = "Marion County Sheriff Patrol SUV";
            patrolVehicle.transform.SetParent(worldRoot, false);
            patrolVehicle.transform.position = new Vector3(-3f, .8f, -28f);
            patrolVehicle.transform.localScale = new Vector3(2.1f, 1.45f, 4.4f);
            patrolVehicle.GetComponent<Renderer>().material.color = new Color(.08f,.1f,.14f);
            patrolVehicle.AddComponent<PatrolSuvVisuals>().Build();
            vehicle = patrolVehicle.AddComponent<PatrolVehicleController>();
            patrolVehicleController = vehicle;
            vehicle.SetControlsEnabled(false);

            Renderer redLight = CreateLightbarSegment("Red Emergency Light", new Vector3(-.42f,1.13f,-.12f),
                new Vector3(.62f,.13f,.34f), new Color(.95f,.04f,.04f));
            Renderer blueLight = CreateLightbarSegment("Blue Emergency Light", new Vector3(.42f,1.13f,-.12f),
                new Vector3(.62f,.13f,.34f), new Color(.04f,.18f,1f));
            lightbar = patrolVehicle.AddComponent<CountyEmergencyLightbar>();
            lightbar.Configure(redLight, blueLight, 3f);

            footThird = MakeAnchor(player.transform, "Third Person Camera", new Vector3(0,2.7f,-5.2f));
            footFirst = MakeAnchor(player.transform, "First Person Camera", new Vector3(0,1.55f,.12f));
            vehicleThird = MakeAnchor(patrolVehicle.transform, "Vehicle Third Person Camera", new Vector3(0,3.2f,-7f));
            vehicleFirst = MakeAnchor(patrolVehicle.transform, "Vehicle First Person Camera", new Vector3(0,1.15f,.35f));

            var cameraObject = new GameObject("Player Main Camera");
            cameraObject.tag = "MainCamera";
            var cam = cameraObject.AddComponent<Camera>();
            cam.nearClipPlane = .05f;
            cameraModes = cameraObject.AddComponent<CameraModeController>();
            cameraModes.Configure(cam, footThird, footFirst);
            walker.SetCameraTransform(cameraObject.transform);
            cameraModes.SetFirstPerson(false);

            GameObject touchObject = new GameObject("Gameplay Touch Controls");
            touchObject.transform.SetParent(worldRoot, false);
            touchControls = touchObject.AddComponent<MobileTouchControls>();
            touchControls.ControlChanged += HandleTouchControlChanged;
            touchControls.ActionTriggered += HandleHudAction;
            touchControls.SetVehicleMode(false);
            touchControls.SetHudState(dutyState != null && dutyState.IsOnDuty, inVehicle);
        }

        private Transform MakeAnchor(Transform parent, string anchorName, Vector3 localPosition)
        {
            var anchor = new GameObject(anchorName).transform;
            anchor.SetParent(parent, false);
            anchor.localPosition = localPosition;
            anchor.localRotation = anchorName.Contains("Third Person") ? Quaternion.Euler(12f,0f,0f) : Quaternion.identity;
            return anchor;
        }

        private void OnDestroy()
        {
            if (interactions != null) interactions.ArrestCompleted -= HandleArrestCompleted;
            if (arrestBookingBook != null) arrestBookingBook.BookingsChanged -= HandleBookingsChanged;
            if (touchControls != null)
            {
                touchControls.ControlChanged -= HandleTouchControlChanged;
                touchControls.ActionTriggered -= HandleHudAction;
                touchControls.ReleaseAll();
            }
        }

        private void OnEnable()
        {
            if (touchControls != null) touchControls.SetControlsVisible(!settingsOpen);
        }

        private void OnDisable()
        {
            if (touchControls != null) touchControls.SetControlsVisible(false);
            if (touchControls != null) touchControls.ReleaseAll();
            ClearTouchState();
            moveInput = Vector2.zero;
            throttle = 0f;
            steering = 0f;
            if (walker != null)
            {
                walker.SetMoveInput(Vector2.zero);
                walker.SetSprint(false);
            }
            if (vehicle != null)
            {
                vehicle.SetThrottle(0f);
                vehicle.SetSteering(0f);
            }
        }

        private void Update()
        {
            RefreshCivilianFocus();
            RefreshTrafficTarget();
            RefreshEmergencyTrafficYield();
            UpdatePrisonerEscort();
            RefreshStoreFocus();
            RefreshVehicleServiceFocus();
            RefreshHomeFocus();
            if (touchControls != null)
            {
                touchControls.SetHudState(dutyState != null && dutyState.IsOnDuty, inVehicle);
                touchControls.SetEmergencyContext(inVehicle && vehicle == patrolVehicleController &&
                    dutyState != null && dutyState.IsOnDuty,
                    lightbar != null && lightbar.IsEnabled);
                touchControls.SetCivilianContext(!inVehicle && focusedCivilian != null && interactions != null,
                    focusedCivilian != null ? focusedCivilian.FullName : null,
                    escortedPrisoner == null);
                bool trafficVisible = inVehicle && (activeTrafficStop != null ||
                    (nearbyTrafficVehicle != null && dutyState != null && dutyState.IsOnDuty));
                string trafficHeader = activeTrafficStop != null
                    ? (pursuitState != null && pursuitState.IsInProgress
                        ? "PURSUIT ACTIVE"
                        : activeTrafficStop.IsPulledOver ? "TRAFFIC STOP" : "VEHICLE PULLING OVER")
                    : "TRAFFIC CONTACT";
                string trafficDetails = string.Empty;
                if (pursuitState != null && pursuitState.Status != PursuitStatus.Idle)
                {
                    trafficDetails = "PURSUIT: " + pursuitState.Status.ToString().ToUpperInvariant() +
                        " | ELAPSED: " + pursuitState.ElapsedSeconds.ToString("0") + "s" +
                        (pursuitState.SubjectDistance >= 0f
                            ? " | DISTANCE: " + pursuitState.SubjectDistance.ToString("0") + "m"
                            : string.Empty) + "\n" + pursuitState.LatestMessage;
                }
                System.Collections.Generic.List<string> trafficActions = new System.Collections.Generic.List<string>();
                if (activeTrafficStop == null)
                {
                    if (trafficVisible) trafficActions.Add("traffic_pull_over");
                }
                else
                {
                    if (activeTrafficStop.IsPulledOver && activeDriverProfile != null)
                    {
                        trafficDetails += (string.IsNullOrEmpty(trafficDetails) ? string.Empty : "\n\n") +
                            "DRIVER: " + activeDriverProfile.DriverName +
                            "\nPLATE: " + activeDriverProfile.PlateNumber;
                        if (activeDriverBehavior != null)
                        {
                            trafficDetails += "\nBEHAVIOR: " + activeDriverBehavior.Disposition.ToString().ToUpperInvariant() +
                                "\n" + activeDriverBehavior.LatestResponse;
                            if (!activeDriverBehavior.OfficerSpoke)
                            {
                                trafficActions.Add("traffic_calm");
                                trafficActions.Add("traffic_firm");
                            }
                        }
                        if (!activeDriverProfile.LicenseChecked) trafficActions.Add("traffic_license");
                        if (!activeDriverProfile.RegistrationChecked) trafficActions.Add("traffic_registration");
                        if (!activeDriverProfile.InsuranceChecked) trafficActions.Add("traffic_insurance");
                        if (activeDriverProfile.AllDocumentsChecked)
                        {
                            trafficDetails += activeDriverProfile.HasViolation
                                ? "\nDOCUMENT ISSUE FOUND"
                                : "\nALL DOCUMENTS VALID";
                            if (activeDriverProfile.HasViolation && !trafficStopDecisionRecorded)
                            {
                                trafficActions.Add("traffic_warning");
                                trafficActions.Add("traffic_citation");
                            }
                            else if (trafficStopDecisionRecorded)
                                trafficDetails += "\nSTOP DECISION RECORDED";
                        }
                    }
                    trafficActions.Add("traffic_end");
                }
                touchControls.SetTrafficContext(trafficVisible, trafficHeader, trafficDetails, trafficActions.ToArray());
                ArrestBookingRecord pendingTransport = null;
                if (inVehicle && dutyState != null && dutyState.IsOnDuty &&
                    arrestBookingBook != null && escortedPrisoner != null &&
                    !string.IsNullOrEmpty(escortedBookingId))
                {
                    foreach (ArrestBookingRecord record in arrestBookingBook.Records)
                    {
                        if (record != null && record.bookingId == escortedBookingId &&
                            record.status == BookingStatus.AwaitingTransport)
                        {
                            pendingTransport = record;
                            break;
                        }
                    }
                }
                float intakeDistance = pendingTransport != null && patrolVehicle != null
                    ? Vector3.Distance(patrolVehicle.transform.position, jailIntakePosition)
                    : float.MaxValue;
                bool transportVisible = pendingTransport != null;
                string transportDetails = transportVisible
                    ? "PRISONER: " + pendingTransport.personName + "\nINTAKE DISTANCE: " +
                        intakeDistance.ToString("0") + "m" +
                        (intakeDistance <= 18f ? "\nWITHIN BOOKING RANGE" : "\nAPPROACH JAIL INTAKE")
                    : string.Empty;
                touchControls.SetTransportContext(transportVisible, transportDetails,
                    transportVisible && intakeDistance <= 18f);
                string qualityText = performanceSettings != null
                    ? "GRAPHICS: " + performanceSettings.CurrentPreset.ToString().ToUpperInvariant()
                    : "GRAPHICS SETTINGS UNAVAILABLE";
                string frameRateText = performanceSettings != null
                    ? performanceSettings.CurrentFrameRateMode == MobileFrameRateMode.Unlimited
                        ? "FRAME RATE: UNLIMITED"
                        : "FRAME RATE: " + (int)performanceSettings.CurrentFrameRateMode + " FPS"
                    : "FRAME RATE SETTINGS UNAVAILABLE";
                string livePerformance = performanceSettings != null &&
                    performanceSettings.MeasuredFramesPerSecond > 0f
                    ? "LIVE: " + performanceSettings.MeasuredFramesPerSecond.ToString("0") +
                        " FPS / " + performanceSettings.MeasuredFrameTimeMilliseconds.ToString("0.0") + " ms"
                    : "LIVE: Measuring frame performance...";
                touchControls.SetSettingsContext(settingsOpen, qualityText, frameRateText, livePerformance,
                    LocalSaveDiagnostics.Summary + (string.IsNullOrEmpty(LocalSaveDiagnostics.LastIssue) ? "" : " | " + LocalSaveDiagnostics.LastIssue));
            }
            if (walker && !inVehicle)
            {
                walker.SetMoveInput(moveInput);
                walker.SetSprint(touchSprint && !settingsOpen);
            }
            if (vehicle)
            {
                vehicle.SetThrottle(inVehicle ? throttle : 0f);
                vehicle.SetSteering(inVehicle ? steering : 0f);
            }
        }

        private void HandleHudAction(string action)
        {
            switch (action)
            {
                case "vehicle":
                    ToggleVehicle();
                    break;
                case "emergency_lights":
                    if (inVehicle && vehicle == patrolVehicleController &&
                        dutyState != null && dutyState.IsOnDuty && lightbar != null)
                        lightbar.SetLightbarEnabled(!lightbar.IsEnabled);
                    break;
                case "duty":
                    if (dutyState != null && dutyState.IsOnDuty)
                    {
                        if (HasOutstandingDutyWork())
                            Debug.LogWarning("Resolve dispatch work and backup requests, end traffic stops, and complete prisoner transport before going off duty.");
                        else if (shiftBook != null && shiftBook.ActiveShift != null &&
                            !shiftBook.EndShift(shiftBook.ActiveShift.shiftId))
                            Debug.LogWarning("The patrol shift could not be closed. Check active dispatch work.");
                        else
                            dutyState.SetDuty(false);
                    }
                    else if (dutyState != null)
                    {
                        bool shiftStarted = shiftBook == null || shiftBook.StartShift(
                            departmentManager != null ? departmentManager.CurrentUnitCallsign : "OCALA-1");
                        if (shiftStarted) dutyState.SetDuty(true);
                        else Debug.LogWarning("A patrol shift is already active for another unit.");
                    }
                    break;
                case "camera":
                    if (cameraModes != null) cameraModes.ToggleCameraMode();
                    break;
                case "store":
                    if (convenienceStore != null && !inVehicle && player != null &&
                        convenienceStore.ToggleOpen(player.transform.position))
                        storeStatusMessage = convenienceStore.IsOpen ? "Store opened." : "Store closed.";
                    break;
                case "store_close":
                    if (convenienceStore != null) convenienceStore.Close();
                    storeStatusMessage = "Store closed.";
                    break;
                case "vehicle_service_toggle":
                    if (IsAtVehicleServicePoint()) vehicleServiceOpen = !vehicleServiceOpen;
                    break;
                case "vehicle_garage_status":
                    if (!settingsOpen && !inVehicle && dutyState != null && !dutyState.IsOnDuty &&
                        homeGarageSlot != null && player != null &&
                        homeGarageSlot.IsInRange(player.transform.position) &&
                        vehicleGarageLifecycle != null)
                    {
                        if (vehicleGarageLifecycle.TrySpawn(out string spawnMessage))
                            Debug.Log("[GARAGE] " + spawnMessage);
                        else
                            Debug.LogWarning("[GARAGE] " + spawnMessage);
                    }
                    break;
                case "vehicle_garage_return":
                    if (!settingsOpen && !inVehicle && dutyState != null && !dutyState.IsOnDuty &&
                        homeGarageSlot != null && player != null &&
                        homeGarageSlot.IsInRange(player.transform.position) &&
                        vehicleGarageLifecycle != null)
                    {
                        if (vehicleGarageLifecycle.TryReturn(out string returnMessage))
                            Debug.Log("[GARAGE] " + returnMessage);
                        else
                            Debug.LogWarning("[GARAGE] " + returnMessage);
                    }
                    break;
                case "vehicle_service_refuel":
                    ServicePlayerVehicle(true);
                    break;
                case "vehicle_service_repair":
                    ServicePlayerVehicle(false);
                    break;
                case "home":
                    if (!settingsOpen && !inVehicle && player != null && homeInteraction != null &&
                        homeInteraction.TryToggle(player.transform.position, out Vector3 homeDestination))
                    {
                        if (convenienceStore != null) convenienceStore.Close();
                        homeStorageOpen = false;
                        wardrobeOpen = false;
                        player.transform.position = homeDestination + Vector3.up;
                        ClearTouchState();
                        Debug.Log("[HOME] " + (homeInteraction.IsInside
                            ? "Entered " + homeInteraction.DisplayName
                            : "Exited " + homeInteraction.DisplayName));
                    }
                    break;
                case "rest":
                    WorldClockSystem worldClock = worldRoot != null
                        ? worldRoot.GetComponent<WorldClockSystem>()
                        : null;
                    if (homeInteraction != null && homeInteraction.IsInside &&
                        dutyState != null && !dutyState.IsOnDuty &&
                        (shiftBook == null || shiftBook.ActiveShift == null) &&
                        worldClock != null && worldClock.AdvanceHours(8f))
                        Debug.Log("[HOME] Rested for 8 in-game hours. Current time: " + worldClock.TimeLabel);
                    else
                        Debug.LogWarning("[HOME] Rest requires being inside the home and fully off duty.");
                    break;
                case "storage":
                    if (homeInteraction != null && homeInteraction.IsInside)
                    {
                        homeStorageOpen = !homeStorageOpen;
                        if (homeStorageOpen) wardrobeOpen = false;
                    }
                    break;
                case "wardrobe":
                    if (homeInteraction != null && homeInteraction.IsInside &&
                        dutyState != null && !dutyState.IsOnDuty &&
                        (shiftBook == null || shiftBook.ActiveShift == null))
                    {
                        wardrobeOpen = !wardrobeOpen;
                        if (wardrobeOpen) homeStorageOpen = false;
                    }
                    break;
                case "wardrobe_uniform":
                    CycleHomeAppearance(DeputyAppearanceSlot.Uniform,
                        "marion_patrol_uniform", "marion_lightweight_patrol_uniform");
                    break;
                case "wardrobe_shirt":
                    CycleHomeAppearance(DeputyAppearanceSlot.Shirt,
                        "tan_patrol_shirt", "short_sleeve_tan_patrol_shirt");
                    break;
                case "wardrobe_headwear":
                    CycleHomeAppearance(DeputyAppearanceSlot.Headwear,
                        "marion_sheriff_cap", "marion_sheriff_campaign_hat");
                    break;
                case "wardrobe_close":
                    wardrobeOpen = false;
                    break;
                case "home_storage_close":
                    homeStorageOpen = false;
                    break;
                case "home_exit":
                    if (homeInteraction != null && homeInteraction.IsInside && player != null &&
                        homeInteraction.TryToggle(player.transform.position, out Vector3 homeExitDestination))
                    {
                        homeStorageOpen = false;
                        player.transform.position = homeExitDestination + Vector3.up;
                        ClearTouchState();
                    }
                    break;
                case "home_storage_water": TransferHomeItem("bottled_water"); break;
                case "home_storage_snack": TransferHomeItem("snack_pack"); break;
                case "home_storage_first_aid": TransferHomeItem("first_aid_kit"); break;
                case "home_storage_batteries": TransferHomeItem("flashlight_batteries"); break;
                case "home_use_water": UseHomeConsumable("bottled_water"); break;
                case "home_use_snack": UseHomeConsumable("snack_pack"); break;
                case "store_buy_water": PurchaseStoreItem("bottled_water"); break;
                case "store_buy_snack": PurchaseStoreItem("snack_pack"); break;
                case "store_buy_first_aid": PurchaseStoreItem("first_aid_kit"); break;
                case "store_buy_batteries": PurchaseStoreItem("flashlight_batteries"); break;
                case "settings":
                    settingsOpen = !settingsOpen;
                    if (settingsOpen && convenienceStore != null) convenienceStore.Close();
                    if (settingsOpen) { homeStorageOpen = false; wardrobeOpen = false; }
                    if (touchControls != null) touchControls.SetControlsVisible(!settingsOpen);
                    break;
                case "settings_close":
                    settingsOpen = false;
                    if (touchControls != null) touchControls.SetControlsVisible(true);
                    break;
                case "quality_performance":
                    if (performanceSettings != null) performanceSettings.SetPreset(MobileVisualQualityPreset.Performance);
                    break;
                case "quality_balanced":
                    if (performanceSettings != null) performanceSettings.SetPreset(MobileVisualQualityPreset.Balanced);
                    break;
                case "quality_high":
                    if (performanceSettings != null) performanceSettings.SetPreset(MobileVisualQualityPreset.High);
                    break;
                case "fps_30":
                    if (performanceSettings != null) performanceSettings.SetFrameRateMode(MobileFrameRateMode.Fps30);
                    break;
                case "fps_60":
                    if (performanceSettings != null) performanceSettings.SetFrameRateMode(MobileFrameRateMode.Fps60);
                    break;
                case "fps_120":
                    if (performanceSettings != null) performanceSettings.SetFrameRateMode(MobileFrameRateMode.Fps120);
                    break;
                case "fps_unlimited":
                    if (performanceSettings != null) performanceSettings.SetFrameRateMode(MobileFrameRateMode.Unlimited);
                    break;
                case "civilian_greet": if (interactions != null) interactions.Greet(); break;
                case "civilian_questions": if (interactions != null) interactions.AskQuestions(); break;
                case "civilian_id": if (interactions != null) interactions.RequestIdentification(); break;
                case "civilian_warn": if (interactions != null) interactions.IssueWarning(); break;
                case "civilian_cite": if (interactions != null) interactions.IssueCitation(); break;
                case "civilian_detain": if (interactions != null) interactions.Detain(); break;
                case "civilian_arrest":
                    if (escortedPrisoner != null)
                        Debug.LogWarning("Complete the current prisoner transport before arresting another civilian.");
                    else if (interactions != null) interactions.Arrest();
                    break;
                case "civilian_release": if (interactions != null) interactions.Release(); break;
                case "traffic_pull_over": BeginTrafficStop(); break;
                case "traffic_calm": RespondToDriver(true); break;
                case "traffic_firm": RespondToDriver(false); break;
                case "traffic_license": CheckTrafficLicense(); break;
                case "traffic_registration": CheckTrafficRegistration(); break;
                case "traffic_insurance": CheckTrafficInsurance(); break;
                case "traffic_warning": ResolveTrafficStop(false); break;
                case "traffic_citation": ResolveTrafficStop(true); break;
                case "traffic_end": EndTrafficStop(); break;
                case "transport_book": CompletePrisonerTransport(FindPendingTransportBooking()); break;
            }
        }

        private bool HasOutstandingDutyWork()
        {
            if (activeTrafficStop != null || escortedPrisoner != null) return true;
            DispatchCallManager dispatch = worldRoot != null
                ? worldRoot.GetComponent<DispatchCallManager>()
                : null;
            string unitCallsign = departmentManager != null ? departmentManager.CurrentUnitCallsign : "OCALA-1";
            bool activeDispatch = dispatch != null && dispatch.HasActiveCallsForUnit(unitCallsign);
            bool activeBackup = backupBook != null && backupBook.HasActiveRequestForUnit(unitCallsign);
            return activeDispatch || activeBackup;
        }

        private void HandleTouchControlChanged(string control, bool pressed)
        {
            switch (control)
            {
                case "move_left": touchMoveLeft = pressed; break;
                case "move_right": touchMoveRight = pressed; break;
                case "move_up": touchMoveUp = pressed; break;
                case "move_down": touchMoveDown = pressed; break;
                case "sprint": touchSprint = pressed; break;
                case "steer_left": touchSteerLeft = pressed; break;
                case "steer_right": touchSteerRight = pressed; break;
                case "gas": touchGas = pressed; break;
                case "brake": touchBrake = pressed; break;
            }
            RefreshTouchInputs();
        }

        private void RefreshTouchInputs()
        {
            moveInput = inVehicle ? Vector2.zero : new Vector2(
                (touchMoveRight ? 1f : 0f) - (touchMoveLeft ? 1f : 0f),
                (touchMoveUp ? 1f : 0f) - (touchMoveDown ? 1f : 0f));
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();
            steering = inVehicle
                ? (touchSteerRight ? 1f : 0f) - (touchSteerLeft ? 1f : 0f)
                : 0f;
            throttle = inVehicle
                ? (touchGas ? 1f : 0f) - (touchBrake ? 1f : 0f)
                : 0f;
            if (walker != null) walker.SetSprint(touchSprint && !inVehicle && !settingsOpen);
        }

        private void ClearTouchState()
        {
            touchMoveLeft = touchMoveRight = touchMoveUp = touchMoveDown = touchSprint = false;
            touchSteerLeft = touchSteerRight = touchGas = touchBrake = false;
            RefreshTouchInputs();
        }

        private Renderer CreateLightbarSegment(string segmentName, Vector3 localPosition,
            Vector3 localScale, Color color)
        {
            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segment.name = segmentName;
            segment.transform.SetParent(patrolVehicle.transform, false);
            segment.transform.localPosition = localPosition;
            segment.transform.localScale = localScale;
            Collider segmentCollider = segment.GetComponent<Collider>();
            if (segmentCollider != null) Destroy(segmentCollider);

            Renderer segmentRenderer = segment.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            segmentRenderer.sharedMaterial = material;
            return segmentRenderer;
        }

        private void RefreshEmergencyTrafficYield()
        {
            if (!inVehicle || vehicle != patrolVehicleController || patrolVehicle == null ||
                lightbar == null || !lightbar.IsEnabled || Time.time < nextEmergencyYieldScanTime)
                return;

            nextEmergencyYieldScanTime = Time.time + .6f;
            int count = Physics.OverlapSphereNonAlloc(patrolVehicle.transform.position, 22f,
                emergencyYieldBuffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = emergencyYieldBuffer[i];
                if (hit == null) continue;
                CountyTrafficVehicleAgent agent = hit.GetComponentInParent<CountyTrafficVehicleAgent>();
                if (agent == null || agent.HasActiveTrafficStop) continue;
                Vector3 rightShoulder = agent.transform.position + agent.transform.right * 3.2f;
                Vector3 leftShoulder = agent.transform.position - agent.transform.right * 3.2f;
                if (!agent.RequestEmergencyYield(rightShoulder, 4f))
                    agent.RequestEmergencyYield(leftShoulder, 4f);
            }
            if (count >= emergencyYieldBuffer.Length)
                Debug.LogWarning("[EMERGENCY] Traffic yield scan reached its collider buffer limit.");
        }

        private void RefreshTrafficTarget()
        {
            if (!inVehicle || patrolVehicle == null || activeTrafficStop != null ||
                dutyState == null || !dutyState.IsOnDuty)
            {
                nearbyTrafficVehicle = null;
                return;
            }

            int count = Physics.OverlapSphereNonAlloc(
                patrolVehicle.transform.position,
                24f,
                trafficBuffer,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            CountyTrafficVehicleAgent nearest = null;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider candidateCollider = trafficBuffer[i];
                if (candidateCollider == null) continue;
                CountyTrafficVehicleAgent candidate =
                    candidateCollider.GetComponentInParent<CountyTrafficVehicleAgent>();
                if (candidate == null || candidate.HasActiveTrafficStop) continue;

                float distance = Vector3.Distance(
                    patrolVehicle.transform.position, candidate.transform.position);
                if (distance < nearestDistance)
                {
                    nearest = candidate;
                    nearestDistance = distance;
                }
            }

            nearbyTrafficVehicle = nearest;
        }

        private void HandleBookingsChanged()
        {
            if (arrestBookingBook == null) return;
            CivilianCharacter[] civilians = FindObjectsByType<CivilianCharacter>(FindObjectsSortMode.None);
            foreach (ArrestBookingRecord booking in arrestBookingBook.Records)
            {
                if (booking == null || booking.status != BookingStatus.Released ||
                    string.IsNullOrEmpty(booking.identificationNumber))
                    continue;

                foreach (CivilianCharacter civilian in civilians)
                {
                    if (civilian == null || civilian.IdentificationNumber != booking.identificationNumber ||
                        !civilian.ReleaseFromCustody())
                        continue;

                    CivilianRoutineAgent routine = civilian.GetComponent<CivilianRoutineAgent>();
                    if (routine != null) routine.enabled = true;
                    break;
                }
            }
        }

        private void HandleArrestCompleted(CivilianCharacter civilian)
        {
            if (civilian == null || arrestBookingBook == null) return;
            if (escortedPrisoner != null && escortedPrisoner != civilian)
            {
                Debug.LogWarning("Only one prisoner can be escorted at a time in this prototype.");
                return;
            }

            ArrestBookingRecord booking = null;
            foreach (ArrestBookingRecord record in arrestBookingBook.Records)
            {
                if (record != null && record.status == BookingStatus.AwaitingTransport &&
                    record.identificationNumber == civilian.IdentificationNumber)
                {
                    booking = record;
                    break;
                }
            }
            if (booking == null) return;

            escortedPrisoner = civilian;
            escortedBookingId = booking.bookingId;
            escortedPrisonerOriginalScale = civilian.transform.localScale;
            escortedPrisonerCollider = civilian.GetComponent<Collider>();
            escortedColliderWasEnabled = escortedPrisonerCollider != null && escortedPrisonerCollider.enabled;
            CivilianRoutineAgent routine = civilian.GetComponent<CivilianRoutineAgent>();
            if (routine != null) routine.enabled = false;
            prisonerSeated = false;
            Debug.Log("Prisoner escort started: " + escortedBookingId);
        }

        private void UpdatePrisonerEscort()
        {
            if (escortedPrisoner == null) return;

            if (inVehicle)
            {
                if (!prisonerSeated) SeatEscortedPrisoner();
                return;
            }

            if (prisonerSeated) UnseatEscortedPrisoner();
            if (player == null) return;

            Vector3 followPosition = player.transform.position -
                player.transform.forward * 1.35f + player.transform.right * .45f;
            followPosition.y = escortedPrisoner.transform.position.y;
            escortedPrisoner.transform.position = Vector3.MoveTowards(
                escortedPrisoner.transform.position, followPosition, 1.8f * Time.deltaTime);

            Vector3 direction = player.transform.position - escortedPrisoner.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > .05f)
                escortedPrisoner.transform.rotation = Quaternion.RotateTowards(
                    escortedPrisoner.transform.rotation,
                    Quaternion.LookRotation(direction), 240f * Time.deltaTime);
        }

        private void SeatEscortedPrisoner()
        {
            if (escortedPrisoner == null || patrolVehicle == null) return;
            escortedPrisoner.transform.SetParent(patrolVehicle.transform, false);
            escortedPrisoner.transform.localPosition = new Vector3(.58f, .88f, .12f);
            escortedPrisoner.transform.localRotation = Quaternion.identity;
            escortedPrisoner.transform.localScale = escortedPrisonerOriginalScale * .68f;
            if (escortedPrisonerCollider != null) escortedPrisonerCollider.enabled = false;
            prisonerSeated = true;
        }

        private void UnseatEscortedPrisoner()
        {
            if (escortedPrisoner == null) return;
            escortedPrisoner.transform.SetParent(worldRoot, true);
            escortedPrisoner.transform.position = player.transform.position +
                player.transform.right * 1.1f;
            escortedPrisoner.transform.localScale = escortedPrisonerOriginalScale;
            if (escortedPrisonerCollider != null) escortedPrisonerCollider.enabled = escortedColliderWasEnabled;
            prisonerSeated = false;
        }

        private ArrestBookingRecord FindPendingTransportBooking()
        {
            if (arrestBookingBook == null || string.IsNullOrEmpty(escortedBookingId)) return null;
            foreach (ArrestBookingRecord record in arrestBookingBook.Records)
                if (record != null && record.bookingId == escortedBookingId &&
                    record.status == BookingStatus.AwaitingTransport)
                    return record;
            return null;
        }

        private void CompletePrisonerTransport(ArrestBookingRecord booking)
        {
            if (!inVehicle || booking == null || escortedPrisoner == null ||
                booking.bookingId != escortedBookingId || arrestBookingBook == null ||
                dutyState == null || !dutyState.IsOnDuty ||
                Vector3.Distance(patrolVehicle.transform.position, jailIntakePosition) > 18f)
                return;

            if (!arrestBookingBook.MarkBooked(booking.bookingId)) return;
            if (escortedPrisoner != null && escortedBookingId == booking.bookingId)
            {
                escortedPrisoner.transform.SetParent(worldRoot, true);
                escortedPrisoner.transform.position = jailIntakePosition + new Vector3(0f, 1f, 5f);
                escortedPrisoner.transform.localScale = escortedPrisonerOriginalScale;
                if (escortedPrisonerCollider != null) escortedPrisonerCollider.enabled = escortedColliderWasEnabled;
                escortedPrisoner = null;
                escortedPrisonerCollider = null;
                escortedBookingId = null;
                prisonerSeated = false;
            }
            if (reportBook != null)
                reportBook.AddReport("Jail intake", booking.personName, "Prisoner transport",
                    "Transport completed at Marion County jail intake. Booking " + booking.bookingId + " received.",
                    "Fictional gameplay custody transfer recorded at the Ocala greybox jail intake.", null, booking.caseId);
            if (patrolVehicleController != null) patrolVehicleController.StopImmediately();
            Debug.Log("Prisoner transport completed: " + booking.bookingId);
        }

        private void BeginTrafficStop()
        {
            if (!inVehicle || nearbyTrafficVehicle == null || lightbar == null ||
                dutyState == null || !dutyState.IsOnDuty) return;
            Vector3 shoulder = nearbyTrafficVehicle.transform.position +
                nearbyTrafficVehicle.transform.right * 4.5f;
            if (!nearbyTrafficVehicle.RequestTrafficStop(shoulder)) return;

            activeTrafficStop = nearbyTrafficVehicle;
            activeDriverProfile = activeTrafficStop.GetComponent<TrafficStopDriverProfile>();
            activeDriverBehavior = activeTrafficStop.GetComponent<TrafficStopDriverBehavior>();
            if (activeDriverBehavior != null && activeDriverBehavior.Disposition == TrafficDriverDisposition.Fleeing &&
                pursuitState != null && pursuitState.Begin(activeTrafficStop, patrolVehicle.transform, dutyState))
                Debug.LogWarning("PURSUIT ACTIVE: fleeing driver initiated a bounded pursuit.");
            if (activeDriverProfile != null) activeDriverProfile.ResetChecks();
            trafficStopDecisionRecorded = false;
            nearbyTrafficVehicle = null;
            lightbar.SetLightbarEnabled(true);
        }

        private void RespondToDriver(bool calmApproach)
        {
            if (activeTrafficStop == null || !activeTrafficStop.IsPulledOver ||
                activeDriverBehavior == null || dutyState == null || !dutyState.IsOnDuty ||
                activeDriverBehavior.OfficerSpoke) return;

            string response = activeDriverBehavior.RespondToOfficer(calmApproach);
            RecordTrafficStopAction(calmApproach ? "Calm driver contact" : "Firm driver contact", response);
            Debug.Log(response);
        }

        private void CheckTrafficLicense()
        {
            if (!CanProcessTrafficStop()) return;
            string result = activeDriverProfile.CheckLicense();
            RecordTrafficStopAction("License check", result);
            Debug.Log(result);
        }

        private void CheckTrafficRegistration()
        {
            if (!CanProcessTrafficStop()) return;
            string result = activeDriverProfile.CheckRegistration();
            RecordTrafficStopAction("Registration check", result);
            Debug.Log(result);
        }

        private void CheckTrafficInsurance()
        {
            if (!CanProcessTrafficStop()) return;
            string result = activeDriverProfile.CheckInsurance();
            RecordTrafficStopAction("Insurance check", result);
            Debug.Log(result);
        }

        private bool CanProcessTrafficStop()
        {
            return activeTrafficStop != null && activeTrafficStop.IsPulledOver &&
                activeDriverProfile != null && dutyState != null && dutyState.IsOnDuty;
        }

        private void ResolveTrafficStop(bool issueCitation)
        {
            if (!CanProcessTrafficStop() || !activeDriverProfile.AllDocumentsChecked ||
                !activeDriverProfile.HasViolation || trafficStopDecisionRecorded) return;

            string action = issueCitation ? "Citation issued" : "Verbal warning";
            string outcome = issueCitation
                ? "Citation issued after document discrepancy review."
                : "Verbal warning issued; driver advised to correct document issue.";
            RecordTrafficStopAction(action, outcome);
            if (!issueCitation && driverHistoryBook != null)
                driverHistoryBook.RecordWarning(activeDriverProfile, outcome);
            if (issueCitation && citationBook != null)
            {
                Vector3 stopPosition = activeTrafficStop.transform.position;
                string location = "Marion County road, grid X " + stopPosition.x.ToString("0") +
                    " / Z " + stopPosition.z.ToString("0");
                TrafficCitation citation = citationBook.Issue(activeDriverProfile, location, departmentManager != null ? departmentManager.CurrentUnitCallsign : "OCALA-1");
                if (citation != null)
                {
                    if (driverHistoryBook != null) driverHistoryBook.RecordCitation(activeDriverProfile, citation);
                    RecordTrafficStopAction("Citation " + citation.citationNumber,
                        "Citation created for $" + citation.fineAmount + ". " + citation.violations, citation.caseId);
                }
            }
            trafficStopDecisionRecorded = true;
        }

        private void RecordTrafficStopAction(string action, string outcome, string caseId = null)
        {
            if (reportBook == null || activeDriverProfile == null) return;
            reportBook.AddReport("Traffic stop", activeDriverProfile.DriverName, action, outcome,
                "Vehicle plate " + activeDriverProfile.PlateNumber +
                ". Driver license: " + activeDriverProfile.LicenseStatus +
                ". Registration: " + activeDriverProfile.RegistrationStatus +
                ". Insurance: " + activeDriverProfile.InsuranceStatus + ".", null, caseId);
        }

        private void EndTrafficStop()
        {
            if (pursuitState != null) pursuitState.Reset();
            if (activeTrafficStop != null) activeTrafficStop.ResumeTraffic();
            activeTrafficStop = null;
            activeDriverProfile = null;
            activeDriverBehavior = null;
            trafficStopDecisionRecorded = false;
            if (lightbar != null) lightbar.SetLightbarEnabled(false);
        }

        private void PurchaseStoreItem(string itemId)
        {
            if (storeEconomy == null || convenienceStore == null || player == null)
            {
                storeStatusMessage = "Store checkout is unavailable.";
                return;
            }
            StorePurchaseResult result = storeEconomy.Purchase(
                convenienceStore, player.transform.position, itemId, 1);
            storeStatusMessage = result.message;
            if (result.success) Debug.Log("[STORE] " + result.message);
            else Debug.LogWarning("[STORE] " + result.message);
        }

        private void RefreshStoreFocus()
        {
            if (convenienceStore == null || touchControls == null) return;
            bool inRange = !settingsOpen && !inVehicle && player != null &&
                convenienceStore.IsInRange(player.transform.position);
            if (!inRange && convenienceStore.IsOpen) convenienceStore.Close();
            touchControls.SetStoreContext(inRange, convenienceStore.DisplayName, convenienceStore.IsOpen,
                storeEconomy != null ? storeEconomy.Balance : 0,
                storeEconomy != null ? storeEconomy.GetInventorySummary() : "Inventory unavailable",
                storeStatusMessage);
        }

        private bool IsAtVehicleServicePoint()
        {
            return !settingsOpen && !inVehicle && player != null &&
                (dutyState == null || !dutyState.IsOnDuty) &&
                (shiftBook == null || shiftBook.ActiveShift == null) &&
                vehicleServicePoint != null && vehicleServicePoint.IsInRange(player.transform.position);
        }

        private void RefreshVehicleServiceFocus()
        {
            if (touchControls == null) return;
            bool inRange = IsAtVehicleServicePoint();
            if (!inRange) vehicleServiceOpen = false;
            VehicleOwnershipRecord vehicleRecord = vehicleOwnershipBook != null
                ? vehicleOwnershipBook.Find("PLAYER_STARTER_SEDAN")
                : null;
            touchControls.SetVehicleServiceContext(inRange, vehicleServiceOpen,
                vehicleRecord != null ? vehicleRecord.fuelPercent : 0,
                vehicleRecord != null ? vehicleRecord.conditionPercent : 0,
                storeEconomy != null ? storeEconomy.Balance : 0,
                vehicleServiceStatus);
        }

        private void ServicePlayerVehicle(bool refuel)
        {
            if (!IsAtVehicleServicePoint() || !vehicleServiceOpen ||
                vehicleOwnershipBook == null || storeEconomy == null)
            {
                vehicleServiceStatus = "Return to the service point and open its menu.";
                return;
            }

            const string vehicleId = "PLAYER_STARTER_SEDAN";
            const int serviceAmount = 20;
            int cost = refuel ? 10 : 25;
            VehicleOwnershipRecord record = vehicleOwnershipBook.Find(vehicleId);
            if (record == null || !record.isPlayerOwned)
            {
                vehicleServiceStatus = "No eligible player-owned vehicle is registered.";
                return;
            }
            if (refuel && record.fuelPercent >= 100)
            {
                vehicleServiceStatus = "Fuel tank is already full.";
                return;
            }
            if (!refuel && record.conditionPercent >= 100)
            {
                vehicleServiceStatus = "Vehicle condition is already full.";
                return;
            }
            if (!storeEconomy.TrySpendCredits(cost))
            {
                vehicleServiceStatus = "Not enough County Credits or wallet save failed.";
                return;
            }

            bool updated = refuel
                ? vehicleOwnershipBook.RefuelVehicle(vehicleId, serviceAmount)
                : vehicleOwnershipBook.RepairVehicle(vehicleId, serviceAmount);
            if (!updated)
            {
                bool refunded = storeEconomy.RefundCredits(cost);
                vehicleServiceStatus = refunded
                    ? "Vehicle update failed. Credits were refunded."
                    : "Vehicle update and refund failed. Check save diagnostics.";
                return;
            }

            record = vehicleOwnershipBook.Find(vehicleId);
            vehicleServiceStatus = (refuel ? "Refueled" : "Repaired") +
                " 20%. Fuel " + record.fuelPercent + "%, condition " +
                record.conditionPercent + "%. Cost: " + cost + " CC.";
        }

        private void RefreshHomeFocus()
        {
            if (homeInteraction == null || touchControls == null) return;
            bool available = homeInteraction.IsInside ||
                (!settingsOpen && !inVehicle && player != null &&
                    homeInteraction.IsInRange(player.transform.position));
            touchControls.SetHomeContext(available, homeInteraction.IsInside, homeInteraction.DisplayName);
            bool garageInRange = !settingsOpen && !inVehicle && player != null &&
                dutyState != null && !dutyState.IsOnDuty &&
                (shiftBook == null || shiftBook.ActiveShift == null) &&
                homeGarageSlot != null && homeGarageSlot.IsInRange(player.transform.position);
            touchControls.SetGarageContext(garageInRange,
                vehicleGarageLifecycle != null && vehicleGarageLifecycle.CanSpawn,
                vehicleGarageLifecycle != null && vehicleGarageLifecycle.HasSpawnedVehicle,
                vehicleGarageLifecycle != null ? vehicleGarageLifecycle.Status : "Garage lifecycle unavailable.");
            bool canRest = homeInteraction.IsInside && !settingsOpen &&
                dutyState != null && !dutyState.IsOnDuty &&
                (shiftBook == null || shiftBook.ActiveShift == null);
            touchControls.SetRestContext(canRest);
            string[] storageCaptions = storeEconomy == null
                ? new[] { "WATER", "SNACK", "FIRST AID", "BATTERIES" }
                : new[]
                {
                    "WATER  |  POCKET " + storeEconomy.GetInventoryQuantity("bottled_water") +
                        " / HOME " + storeEconomy.GetHomeStorageQuantity("bottled_water"),
                    "SNACK  |  POCKET " + storeEconomy.GetInventoryQuantity("snack_pack") +
                        " / HOME " + storeEconomy.GetHomeStorageQuantity("snack_pack"),
                    "FIRST AID  |  POCKET " + storeEconomy.GetInventoryQuantity("first_aid_kit") +
                        " / HOME " + storeEconomy.GetHomeStorageQuantity("first_aid_kit"),
                    "BATTERIES  |  POCKET " + storeEconomy.GetInventoryQuantity("flashlight_batteries") +
                        " / HOME " + storeEconomy.GetHomeStorageQuantity("flashlight_batteries")
                };
            touchControls.SetHomeStorageContext(homeStorageOpen && homeInteraction.IsInside,
                storeEconomy != null ? storeEconomy.GetInventorySummary() : "Inventory unavailable",
                storeEconomy != null ? storeEconomy.GetHomeStorageSummary() : "Storage unavailable",
                storeEconomy != null ? storeEconomy.NeedsSummary : "Needs unavailable",
                homeStorageStatusMessage, storageCaptions);
            bool canUseWardrobe = homeInteraction.IsInside && !settingsOpen &&
                dutyState != null && !dutyState.IsOnDuty &&
                (shiftBook == null || shiftBook.ActiveShift == null);
            touchControls.SetWardrobeContext(canUseWardrobe, wardrobeOpen && canUseWardrobe,
                appearanceBook != null ? appearanceBook.GetSelectedAppearance(DeputyAppearanceSlot.Uniform) : "Unavailable",
                appearanceBook != null ? appearanceBook.GetSelectedAppearance(DeputyAppearanceSlot.Shirt) : "Unavailable",
                appearanceBook != null ? appearanceBook.GetSelectedAppearance(DeputyAppearanceSlot.Headwear) : "Unavailable");
        }

        private void TransferHomeItem(string itemId)
        {
            if (homeInteraction == null || !homeInteraction.IsInside || storeEconomy == null)
            {
                homeStorageStatusMessage = "Home storage is unavailable.";
                return;
            }

            bool transferred;
            if (storeEconomy.GetInventoryQuantity(itemId) > 0)
                transferred = storeEconomy.DepositToHomeStorage(itemId, 1);
            else if (storeEconomy.GetHomeStorageQuantity(itemId) > 0)
                transferred = storeEconomy.WithdrawFromHomeStorage(itemId, 1);
            else
                transferred = false;

            StoreProduct product = storeEconomy.FindProduct(itemId);
            string name = product != null ? product.displayName : itemId;
            homeStorageStatusMessage = transferred
                ? "Moved one " + name + " between pocket inventory and home storage."
                : "No transferable " + name + " available or storage stack is full.";
        }

        private void CycleHomeAppearance(DeputyAppearanceSlot slot, string standardId, string alternateId)
        {
            if (homeInteraction == null || !homeInteraction.IsInside ||
                dutyState == null || dutyState.IsOnDuty ||
                (shiftBook != null && shiftBook.ActiveShift != null) || appearanceBook == null)
                return;

            string current = appearanceBook.GetSelectedOptionId(slot);
            string next = current == standardId ? alternateId : standardId;
            if (!appearanceBook.SetAppearance(slot, next))
                Debug.LogWarning("[WARDROBE] Could not save the selected appearance option.");
        }

        private void UseHomeConsumable(string itemId)
        {
            if (homeInteraction == null || !homeInteraction.IsInside || storeEconomy == null)
            {
                homeStorageStatusMessage = "Consumables can only be used from the home inventory panel.";
                return;
            }

            bool used = storeEconomy.UseConsumable(itemId);
            StoreProduct product = storeEconomy.FindProduct(itemId);
            string name = product != null ? product.displayName : itemId;
            homeStorageStatusMessage = used
                ? "Used one " + name + ". " + storeEconomy.NeedsSummary
                : "Cannot use " + name + ": no pocket stock or need is already full.";
        }

        private void RefreshCivilianFocus()
        {
            if (inVehicle || player == null || interactions == null)
            {
                SetFocusedCivilian(null);
                return;
            }

            Vector3 focusOrigin = player.transform.position + Vector3.up * 0.9f;
            int count = Physics.OverlapSphereNonAlloc(
                focusOrigin,
                5.5f,
                focusBuffer,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            CivilianCharacter nearest = null;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider candidateCollider = focusBuffer[i];
                if (candidateCollider == null) continue;

                CivilianCharacter candidate = candidateCollider.GetComponentInParent<CivilianCharacter>();
                if (candidate == null) continue;

                float distance = Vector3.Distance(focusOrigin, candidate.transform.position);
                if (distance < nearestDistance)
                {
                    nearest = candidate;
                    nearestDistance = distance;
                }
            }

            SetFocusedCivilian(nearest);
        }

        private void SetFocusedCivilian(CivilianCharacter civilian)
        {
            if (focusedCivilian == civilian) return;
            focusedCivilian = civilian;
            if (interactions != null) interactions.SetFocusedCivilian(focusedCivilian);
        }

        private void ToggleVehicle()
        {
            if (!inVehicle)
            {
                GameObject selectedRoot = patrolVehicle;
                GameObject personalVehicle = vehicleGarageLifecycle != null
                    ? vehicleGarageLifecycle.SpawnedVehicle : null;
                float patrolDistance = patrolVehicle != null
                    ? Vector3.Distance(player.transform.position, patrolVehicle.transform.position)
                    : float.MaxValue;
                float personalDistance = personalVehicle != null
                    ? Vector3.Distance(player.transform.position, personalVehicle.transform.position)
                    : float.MaxValue;
                if (personalDistance <= 5f && personalDistance < patrolDistance)
                    selectedRoot = personalVehicle;
                if (selectedRoot == null || Vector3.Distance(player.transform.position, selectedRoot.transform.position) > 5f)
                    return;

                PatrolVehicleController selectedController = selectedRoot.GetComponent<PatrolVehicleController>();
                if (selectedController == null) return;
                vehicle = selectedController;
                inVehicle = true;
                if (touchControls != null) touchControls.SetVehicleMode(true);
                ClearTouchState();
                characterController.enabled = false;
                walker.SetMovementEnabled(false);
                player.GetComponent<Renderer>().enabled = false;
                vehicle.SetControlsEnabled(true);

                if (selectedRoot == patrolVehicle)
                {
                    cameraModes.Configure(Camera.main, vehicleThird, vehicleFirst);
                    SeatEscortedPrisoner();
                }
                else
                {
                    personalVehicleThird = MakeAnchor(selectedRoot.transform, "Personal Vehicle Third Person Camera",
                        new Vector3(0f,2.7f,-5.2f));
                    personalVehicleFirst = MakeAnchor(selectedRoot.transform, "Personal Vehicle First Person Camera",
                        new Vector3(0f,1.55f,.35f));
                    cameraModes.Configure(Camera.main, personalVehicleThird, personalVehicleFirst);
                }
            }
            else
            {
                // Do not eject the player into a wall, another vehicle, or an occupied space.
                if (!TryFindSafeExitPosition(out Vector3 exitPosition)) return;

                Transform exitVehicleTransform = vehicle.transform;
                bool leavingPatrolVehicle = exitVehicleTransform == patrolVehicle.transform;
                vehicle.StopImmediately();
                vehicle.SetControlsEnabled(false);
                inVehicle = false;
                if (touchControls != null) touchControls.SetVehicleMode(false);
                ClearTouchState();
                player.transform.SetPositionAndRotation(exitPosition, exitVehicleTransform.rotation);
                player.GetComponent<Renderer>().enabled = true;
                characterController.enabled = true;
                walker.SetMovementEnabled(true);
                cameraModes.Configure(Camera.main, footThird, footFirst);
                if (leavingPatrolVehicle) UnseatEscortedPrisoner();
                vehicle = patrolVehicleController;
                if (personalVehicleThird != null) Destroy(personalVehicleThird.gameObject);
                if (personalVehicleFirst != null) Destroy(personalVehicleFirst.gameObject);
                personalVehicleThird = null;
                personalVehicleFirst = null;
                moveInput = Vector2.zero;
                throttle = 0f; steering = 0f;
            }
        }

        private bool TryFindSafeExitPosition(out Vector3 safePosition)
        {
            safePosition = Vector3.zero;
            if (vehicle == null) return false;

            Transform vehicleTransform = vehicle.transform;
            Vector3[] directions =
            {
                -vehicleTransform.right,
                vehicleTransform.right,
                -vehicleTransform.forward,
                vehicleTransform.forward
            };

            for (int i = 0; i < directions.Length; i++)
            {
                float distance = i < 2 ? 2.4f : 3.2f;
                Vector3 probe = vehicleTransform.position + directions[i] * distance;
                Vector3 rayOrigin = probe + Vector3.up * 3f;

                if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit groundHit,
                    8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    continue;

                Vector3 candidate = groundHit.point + Vector3.up * 0.08f;
                Vector3 capsuleBottom = candidate + Vector3.up * 0.34f;
                Vector3 capsuleTop = candidate + Vector3.up * 1.46f;

                bool occupied = Physics.CheckCapsule(
                    capsuleBottom,
                    capsuleTop,
                    0.32f,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore);

                if (occupied) continue;

                safePosition = candidate;
                return true;
            }

            return false;
        }
    }
}