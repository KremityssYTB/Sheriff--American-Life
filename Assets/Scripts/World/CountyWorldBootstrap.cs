using UnityEngine;

namespace SheriffAmericanLife
{
    public class CountyWorldBootstrap : MonoBehaviour
    {
        [SerializeField] private int seed = 352;
        [SerializeField] private bool generateOnStart = true;
        [SerializeField] private VehicleModelCatalog vehicleCatalog;
        [SerializeField] private GameObject starterCivilianVehiclePrefab;
        private Transform root;
        private IncidentReportBook reportBook;
        private OfficerInteractionController interactionController;
        private WitnessStatementBook witnessStatementBook;
        private DispatchCallManager dispatchCallManager;

        private void Start() { if (generateOnStart) GenerateWorld(); }

        private void OnDestroy()
        {
            TrafficVehicleVisuals.ReleaseSharedMaterials();
        }

        [ContextMenu("Generate Test County")]
        public void GenerateWorld()
        {
            if (root != null)
            {
                TrafficVehicleVisuals.ReleaseSharedMaterials();
                Destroy(root.gameObject);
            }
            root = new GameObject("Marion_County_Ocala_Blockout").transform;
            root.SetParent(transform, false);
            root.gameObject.AddComponent<MobilePerformanceBootstrap>();
            GameObject starterPrefab = starterCivilianVehiclePrefab != null
                ? starterCivilianVehiclePrefab
                : ProceduralStarterVehicleFactory.CreateTemplate(root);
            root.gameObject.AddComponent<VehiclePrefabReadinessGate>()
                .Configure(starterPrefab);
            Random.InitState(seed);

            Make("Ground", PrimitiveType.Plane, new Vector3(0,-.2f,0), new Vector3(70,1,70), new Color(.23f,.38f,.2f));
            Make("Highway", PrimitiveType.Cube, new Vector3(0,0,80), new Vector3(18,.12f,700), new Color(.12f,.12f,.12f));
            Make("Main Street", PrimitiveType.Cube, new Vector3(0,.02f,-80), new Vector3(280,.14f,14), new Color(.16f,.16f,.16f));
            Make("Cross Street", PrimitiveType.Cube, new Vector3(0,.03f,-80), new Vector3(14,.15f,280), new Color(.16f,.16f,.16f));
            Make("Main Street Stop Line West", PrimitiveType.Cube, new Vector3(-10,.12f,-80), new Vector3(.45f,.025f,5.5f), Color.white);
            Make("Main Street Stop Line East", PrimitiveType.Cube, new Vector3(10,.12f,-80), new Vector3(.45f,.025f,5.5f), Color.white);
            Make("Cross Street Stop Line South", PrimitiveType.Cube, new Vector3(0,.12f,-90), new Vector3(5.5f,.025f,.45f), Color.white);
            Make("Cross Street Stop Line North", PrimitiveType.Cube, new Vector3(0,.12f,-70), new Vector3(5.5f,.025f,.45f), Color.white);

            for (int x=-4; x<=4; x++)
            for (int z=-3; z<=2; z++)
            {
                if (Random.value < .18f) continue;
                float h=Random.Range(7f,20f);
                Make("Town Building", PrimitiveType.Cube, new Vector3(x*42,h/2,-80+z*38),
                    new Vector3(Random.Range(16f,27f),h,Random.Range(15f,25f)),
                    new Color(Random.Range(.35f,.72f),Random.Range(.35f,.65f),Random.Range(.3f,.58f)));
            }
            Make("Sheriff Office", PrimitiveType.Cube, new Vector3(-75,5,-15), new Vector3(42,10,28), new Color(.72f,.74f,.76f));
            Make("Marion County Jail Intake", PrimitiveType.Cube, new Vector3(-125,5,-15),
                new Vector3(32,10,28), new Color(.48f,.52f,.58f));
            Make("Jail Intake Loading Bay", PrimitiveType.Cube, new Vector3(-102,.08f,-15),
                new Vector3(15,.12f,14), new Color(.22f,.25f,.28f));
            Make("Jail Intake Bay Divider", PrimitiveType.Cube, new Vector3(-102,.22f,-22),
                new Vector3(15,.25f,.35f), new Color(.9f,.82f,.18f));
            Make("Jail Intake Sign", PrimitiveType.Cube, new Vector3(-125,9.5f,0),
                new Vector3(12,1.2f,.3f), new Color(.12f,.18f,.24f));
            Transform storeRoot = new GameObject("Ocala Quick Stop").transform;
            storeRoot.SetParent(root, false);
            storeRoot.position = new Vector3(55f, 0f, 120f);
            storeRoot.gameObject.AddComponent<ConvenienceStoreInteraction>()
                .Configure("OCALA_QUICK_STOP", "Ocala Quick Stop", 19f);
            Make("Quick Stop Floor", PrimitiveType.Cube, new Vector3(55,.1f,120), new Vector3(28,.2f,22), new Color(.32f,.31f,.27f));
            Make("Quick Stop Back Wall", PrimitiveType.Cube, new Vector3(55,3.1f,131), new Vector3(28,6f,.6f), new Color(.78f,.72f,.48f));
            Make("Quick Stop West Wall", PrimitiveType.Cube, new Vector3(41,3.1f,120), new Vector3(.6f,6f,22), new Color(.72f,.67f,.48f));
            Make("Quick Stop East Wall", PrimitiveType.Cube, new Vector3(69,3.1f,120), new Vector3(.6f,6f,22), new Color(.72f,.67f,.48f));
            Make("Quick Stop Front Left Wall", PrimitiveType.Cube, new Vector3(47,3.1f,109), new Vector3(12f,6f,.6f), new Color(.78f,.72f,.48f));
            Make("Quick Stop Front Right Wall", PrimitiveType.Cube, new Vector3(66,3.1f,109), new Vector3(6f,6f,.6f), new Color(.78f,.72f,.48f));
            Make("Quick Stop Roof", PrimitiveType.Cube, new Vector3(55,6.2f,120), new Vector3(28.5f,.5f,22.5f), new Color(.16f,.17f,.18f));
            Make("Quick Stop Front Window", PrimitiveType.Cube, new Vector3(47,3.3f,108.65f), new Vector3(8.5f,2.2f,.16f), new Color(.18f,.34f,.4f));
            Make("Quick Stop Sign", PrimitiveType.Cube, new Vector3(55,6.4f,108.55f), new Vector3(14f,.8f,.3f), new Color(.08f,.22f,.18f));
            Make("Quick Stop Shelf A", PrimitiveType.Cube, new Vector3(45,1.1f,117), new Vector3(1.2f,2.2f,8f), new Color(.42f,.35f,.25f));
            Make("Quick Stop Shelf B", PrimitiveType.Cube, new Vector3(50,1.1f,124), new Vector3(7f,2.2f,1.2f), new Color(.42f,.35f,.25f));
            Make("Quick Stop Counter", PrimitiveType.Cube, new Vector3(63,1f,124), new Vector3(5f,2f,1.4f), new Color(.24f,.22f,.2f));
            Transform serviceRoot = new GameObject("Ocala Auto Service").transform;
            serviceRoot.SetParent(root, false);
            serviceRoot.position = new Vector3(93f, 0f, 140f);
            serviceRoot.gameObject.AddComponent<VehicleServicePoint>()
                .Configure("OCALA_AUTO_SERVICE", "Ocala Auto Service", 17f);
            Make("Auto Service Pad", PrimitiveType.Cube, new Vector3(93f,.08f,140f),
                new Vector3(20f,.16f,18f), new Color(.28f,.3f,.32f));
            Make("Auto Service Sign", PrimitiveType.Cube, new Vector3(93f,3.4f,131f),
                new Vector3(9f,2.4f,.35f), new Color(.08f,.2f,.22f));
            Make("Auto Service Lift Marker", PrimitiveType.Cube, new Vector3(93f,.22f,140f),
                new Vector3(8f,.12f,12f), new Color(.85f,.72f,.16f));

            Transform homeRoot = new GameObject("Ocala Starter Home").transform;
            homeRoot.SetParent(root, false);
            homeRoot.position = new Vector3(-170f, 0f, 100f);
            homeRoot.gameObject.AddComponent<ResidentialHomeInteraction>();
            Make("Starter Home Foundation", PrimitiveType.Cube, new Vector3(-170f,.15f,100f), new Vector3(22f,.3f,18f), new Color(.42f,.4f,.36f));
            Make("Starter Home Front Wall Left", PrimitiveType.Cube, new Vector3(-176f,2.2f,91f), new Vector3(10f,4.4f,.5f), new Color(.72f,.68f,.58f));
            Make("Starter Home Front Wall Right", PrimitiveType.Cube, new Vector3(-162f,2.2f,91f), new Vector3(6f,4.4f,.5f), new Color(.72f,.68f,.58f));
            Make("Starter Home Rear Wall", PrimitiveType.Cube, new Vector3(-170f,2.2f,109f), new Vector3(22f,4.4f,.5f), new Color(.72f,.68f,.58f));
            Make("Starter Home West Wall", PrimitiveType.Cube, new Vector3(-181f,2.2f,100f), new Vector3(.5f,4.4f,18f), new Color(.72f,.68f,.58f));
            Make("Starter Home East Wall", PrimitiveType.Cube, new Vector3(-159f,2.2f,100f), new Vector3(.5f,4.4f,18f), new Color(.72f,.68f,.58f));
            Make("Starter Home Roof", PrimitiveType.Cube, new Vector3(-170f,4.6f,100f), new Vector3(22.5f,.5f,18.5f), new Color(.24f,.2f,.18f));
            Make("Starter Home Door", PrimitiveType.Cube, new Vector3(-166f,1.5f,90.7f), new Vector3(2.2f,3f,.2f), new Color(.25f,.16f,.1f));
            Make("Starter Home Window", PrimitiveType.Cube, new Vector3(-176f,2.5f,90.7f), new Vector3(4f,1.8f,.12f), new Color(.18f,.34f,.4f));
            Make("Starter Home Driveway", PrimitiveType.Cube, new Vector3(-170f,.04f,78f), new Vector3(12f,.08f,24f), new Color(.22f,.23f,.24f));
            Make("Driveway Parking Line Left", PrimitiveType.Cube, new Vector3(-175.2f,.09f,78f), new Vector3(.12f,.025f,18f), Color.white);
            Make("Driveway Parking Line Right", PrimitiveType.Cube, new Vector3(-164.8f,.09f,78f), new Vector3(.12f,.025f,18f), Color.white);
            Transform drivewaySlot = new GameObject("Home Driveway Parking Slot").transform;
            drivewaySlot.SetParent(root, false);
            drivewaySlot.position = new Vector3(-170f, 0f, 78f);
            drivewaySlot.gameObject.AddComponent<ResidentialGarageSlot>()
                .Configure("OCALA_STARTER_HOME", "HOME_DRIVEWAY_SLOT_01", 15f);

            Make("Home Interior Floor", PrimitiveType.Cube, new Vector3(340f,.1f,340f), new Vector3(18f,.2f,14f), new Color(.55f,.48f,.38f));
            Make("Home Interior Rear Wall", PrimitiveType.Cube, new Vector3(340f,2.1f,347f), new Vector3(18f,4f,.25f), new Color(.82f,.78f,.68f));
            Make("Home Interior West Wall", PrimitiveType.Cube, new Vector3(331f,2.1f,340f), new Vector3(.25f,4f,14f), new Color(.82f,.78f,.68f));
            Make("Home Interior East Wall", PrimitiveType.Cube, new Vector3(349f,2.1f,340f), new Vector3(.25f,4f,14f), new Color(.82f,.78f,.68f));
            Make("Home Interior Front Wall Left", PrimitiveType.Cube, new Vector3(335f,2.1f,333f), new Vector3(8f,4f,.25f), new Color(.82f,.78f,.68f));
            Make("Home Interior Front Wall Right", PrimitiveType.Cube, new Vector3(347f,2.1f,333f), new Vector3(4f,4f,.25f), new Color(.82f,.78f,.68f));
            Make("Home Interior Ceiling", PrimitiveType.Cube, new Vector3(340f,4.2f,340f), new Vector3(18.2f,.25f,14.2f), new Color(.3f,.29f,.27f));
            Make("Home Living Room Sofa", PrimitiveType.Cube, new Vector3(336f,.8f,343f), new Vector3(5f,1.2f,1.8f), new Color(.28f,.32f,.38f));
            Make("Home Living Room Table", PrimitiveType.Cube, new Vector3(340f,.45f,340f), new Vector3(2.4f,.8f,1.4f), new Color(.32f,.22f,.14f));
            Make("Home Kitchen Counter", PrimitiveType.Cube, new Vector3(345f,1f,344f), new Vector3(4f,2f,1.1f), new Color(.4f,.4f,.38f));
            Make("Home Bedroom Bed", PrimitiveType.Cube, new Vector3(344f,.45f,336f), new Vector3(3.5f,.8f,5f), new Color(.38f,.42f,.5f));
            Make("Rural Barn", PrimitiveType.Cube, new Vector3(210,5,210), new Vector3(30,10,24), new Color(.42f,.16f,.12f));

            RenderSettings.ambientLight = new Color(.55f,.58f,.62f);
            var sun = new GameObject("County Sun").AddComponent<Light>();
            sun.type=LightType.Directional; sun.intensity=1.15f;
            sun.transform.rotation=Quaternion.Euler(48,-32,0); sun.transform.SetParent(root,true);
            var clock = root.gameObject.AddComponent<WorldClockSystem>();
            clock.SetSun(sun);
            reportBook = root.gameObject.AddComponent<IncidentReportBook>();
            TrafficCitationBook citationBook = root.gameObject.AddComponent<TrafficCitationBook>();
            TrafficDriverHistoryBook driverHistoryBook = root.gameObject.AddComponent<TrafficDriverHistoryBook>();
            ArrestBookingBook arrestBookingBook = root.gameObject.AddComponent<ArrestBookingBook>();
            witnessStatementBook = root.gameObject.AddComponent<WitnessStatementBook>();
            dispatchCallManager = root.gameObject.AddComponent<DispatchCallManager>();
            dispatchCallManager.Configure(reportBook);
            root.gameObject.AddComponent<MobileMdtController>().Configure(dispatchCallManager, reportBook, witnessStatementBook, citationBook, driverHistoryBook, arrestBookingBook);
            root.gameObject.AddComponent<MobileMdtScreen>();
            var actorSpawner = root.gameObject.AddComponent<CountyIncidentActorSpawner>();
            actorSpawner.Configure(root);
            var incidentReporter = root.gameObject.AddComponent<WorldIncidentReporter>();
            incidentReporter.Configure(clock, actorSpawner);
            SpawnCountyTraffic(incidentReporter);
            root.gameObject.AddComponent<CountyFourWayStopTestSpawner>()
                .Configure(root, incidentReporter);
            var incidentDirector = root.gameObject.AddComponent<CountyIncidentDirector>();
            incidentDirector.Configure(incidentReporter, new CountyIncidentDirector.Scenario[] {
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.VehicleCollision,
                    description = "Two-vehicle collision reported near the main road. Injuries unknown.",
                    subjectDescription = "Two passenger vehicles; driver details not confirmed.",
                    location = new Vector3(12, 0, -80), weight = 2f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.Theft,
                    description = "Resident reports a vehicle break-in at a local parking area.",
                    subjectDescription = "Unknown suspect; property details pending.",
                    location = new Vector3(58, 0, -108), weight = 1.5f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.Disturbance,
                    description = "911 caller reports a loud argument outside a residence.",
                    subjectDescription = "Two people reportedly involved; identities unknown.",
                    location = new Vector3(72, 0, -30), weight = 2f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.Fire,
                    description = "Smoke reported coming from a small outbuilding. Fire size unknown.",
                    subjectDescription = "No confirmed occupants.",
                    location = new Vector3(210, 0, 210), weight = .7f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.MedicalEmergency,
                    description = "Caller requests medical assistance for an unresponsive person.",
                    subjectDescription = "Patient identity and condition not confirmed.",
                    location = new Vector3(20, 0, -170), weight = 1f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.SuspiciousActivity,
                    description = "Caller reports a person checking vehicle door handles.",
                    subjectDescription = "Unknown person wearing dark clothing.",
                    location = new Vector3(55, 0, 120), weight = 1.2f
                },
                new CountyIncidentDirector.Scenario {
                    type = WorldIncidentType.Assault,
                    description = "911 caller reports a physical altercation near a business.",
                    subjectDescription = "Suspect description unavailable; scene safety unknown.",
                    location = new Vector3(-75, 0, -15), weight = .6f
                }
            });
            interactionController = root.gameObject.AddComponent<OfficerInteractionController>();
            interactionController.Configure(reportBook);
            interactionController.ConfigureBookingBook(arrestBookingBook);
            SpawnTestCivilians(clock, witnessStatementBook, incidentReporter);
            root.gameObject.AddComponent<OcalaVisualDressing>().Build(root);
            root.gameObject.AddComponent<CountyPlayerRuntimeController>().Initialize(root);
        }

        private void SpawnTestCivilians(WorldClockSystem clock, WitnessStatementBook statements, WorldIncidentReporter reporter)
        {
            Transform homeA = CreateWaypoint("Civilian A Home", new Vector3(-28, 0, -112));
            Transform workA = CreateWaypoint("Civilian A Work", new Vector3(18, 0, -72));
            Transform shopA = CreateWaypoint("Civilian A Shop", new Vector3(58, 0, -108));
            Transform homeB = CreateWaypoint("Civilian B Home", new Vector3(72, 0, -30));
            Transform workB = CreateWaypoint("Civilian B Work", new Vector3(-22, 0, -72));
            Transform parkB = CreateWaypoint("Civilian B Park", new Vector3(20, 0, -170));

            CreateCivilian("Resident - Worker", new Vector3(-28, 1, -112), new Color(.22f,.42f,.72f), clock, statements, reporter,
                new CivilianRoutineAgent.RoutineStop[] {
                    Stop(7, 0, workA, "Commuting to work"),
                    Stop(17, 0, shopA, "Shopping after work"),
                    Stop(18, 0, homeA, "At home")
                });
            CreateCivilian("Resident - Local", new Vector3(72, 1, -30), new Color(.72f,.48f,.25f), clock, statements, reporter,
                new CivilianRoutineAgent.RoutineStop[] {
                    Stop(8, 0, workB, "Heading to work"),
                    Stop(16, 30, parkB, "Visiting the park"),
                    Stop(18, 0, homeB, "At home")
                });
            // A nearby resident makes the first civilian-contact loop reachable immediately.
            CreateCivilian("Resident - Downtown Contact", new Vector3(-10f, 1f, -23f),
                new Color(.35f, .58f, .42f), clock, statements, reporter,
                new CivilianRoutineAgent.RoutineStop[0]);
        }


        private void SpawnCountyTraffic(WorldIncidentReporter reporter)
        {
            TrafficSignalController signals = root.gameObject.AddComponent<TrafficSignalController>();
            signals.Configure();

            Transform[] eastbound = new Transform[] {
                CreateWaypoint("Traffic Eastbound End", new Vector3(132,.1f,-83)),
                CreateWaypoint("Traffic Eastbound Start", new Vector3(-132,.1f,-83))
            };
            Transform[] westbound = new Transform[] {
                CreateWaypoint("Traffic Westbound End", new Vector3(-132,.1f,-77)),
                CreateWaypoint("Traffic Westbound Start", new Vector3(132,.1f,-77))
            };
            Transform[] northbound = new Transform[] {
                CreateWaypoint("Traffic Northbound End", new Vector3(-3,.1f,58)),
                CreateWaypoint("Traffic Northbound Start", new Vector3(-3,.1f,-218))
            };
            Transform[] southbound = new Transform[] {
                CreateWaypoint("Traffic Southbound End", new Vector3(3,.1f,-218)),
                CreateWaypoint("Traffic Southbound Start", new Vector3(3,.1f,58))
            };

            SpawnTrafficVehicle("Full Size Pickup East 1", new Vector3(-108,.8f,-83), eastbound, reporter, 7.5f, new Color(.2f,.3f,.42f), signals, true, new Vector3(-10,0,-83), TrafficVehicleStyle.Pickup);
            SpawnTrafficVehicle("Midsize Sedan East 2", new Vector3(-55,.8f,-83), eastbound, reporter, 6.5f, new Color(.55f,.55f,.58f), signals, true, new Vector3(-10,0,-83), TrafficVehicleStyle.Sedan);
            SpawnTrafficVehicle("Muscle Sedan West 1", new Vector3(108,.8f,-77), westbound, reporter, 7f, new Color(.42f,.25f,.18f), signals, true, new Vector3(10,0,-77), TrafficVehicleStyle.Muscle);
            SpawnTrafficVehicle("Family SUV West 2", new Vector3(55,.8f,-77), westbound, reporter, 6f, new Color(.18f,.38f,.28f), signals, true, new Vector3(10,0,-77), TrafficVehicleStyle.Suv);

            SpawnTrafficVehicle("Compact Sedan North 1", new Vector3(-3,.8f,-198), northbound, reporter, 6.8f, new Color(.32f,.4f,.5f), signals, false, new Vector3(-3,0,-90), TrafficVehicleStyle.Sedan);
            SpawnTrafficVehicle("Exotic Sports Car North 2", new Vector3(-3,.8f,-145), northbound, reporter, 6f, new Color(.6f,.48f,.24f), signals, false, new Vector3(-3,0,-90), TrafficVehicleStyle.Exotic);
            SpawnTrafficVehicle("Utility Pickup South 1", new Vector3(3,.8f,38), southbound, reporter, 7f, new Color(.25f,.45f,.32f), signals, false, new Vector3(3,0,-70), TrafficVehicleStyle.Pickup);
            SpawnTrafficVehicle("Performance Coupe South 2", new Vector3(3,.8f,-15), southbound, reporter, 5.8f, new Color(.48f,.3f,.3f), signals, false, new Vector3(3,0,-70), TrafficVehicleStyle.Exotic);
        }

        private void SpawnTrafficVehicle(string vehicleName, Vector3 position, Transform[] route,
            WorldIncidentReporter reporter, float speed, Color color, TrafficSignalController signals,
            bool eastWest, Vector3 stopLine, TrafficVehicleStyle style)
        {
            VehicleModelEntry selectedModel = VehicleModelCatalog.SelectRandom(vehicleCatalog);
            if (selectedModel != null)
            {
                vehicleName = selectedModel.DisplayName;
                style = selectedModel.style;
                speed *= selectedModel.speedMultiplier;
            }

            GameObject vehicle = Make(vehicleName, PrimitiveType.Cube, position,
                new Vector3(4.2f,1.25f,1.9f), color);
            // Keep physics and traffic AI on this stable root; visual prefabs are render-only children.
            vehicle.transform.localScale = Vector3.one;
            BoxCollider vehicleCollider = vehicle.GetComponent<BoxCollider>();
            if (vehicleCollider != null) vehicleCollider.size = new Vector3(1.9f,1.25f,4.2f);
            if (selectedModel != null && selectedModel.visualPrefab != null)
            {
                GameObject modelVisual = Instantiate(selectedModel.visualPrefab, vehicle.transform, false);
                modelVisual.name = selectedModel.DisplayName + " Visual";
            }
            else
            {
                vehicle.AddComponent<TrafficVehicleVisuals>().Build(color, style);
            }
            Rigidbody body = vehicle.AddComponent<Rigidbody>();
            body.mass = 1150f;
            CountyTrafficVehicleAgent agent = vehicle.AddComponent<CountyTrafficVehicleAgent>();
            agent.Configure(route, reporter, speed, signals, eastWest, stopLine);
            TrafficStopDriverBehavior behavior = vehicle.AddComponent<TrafficStopDriverBehavior>();
            int behaviorRoll = Random.Range(0, 100);
            TrafficDriverDisposition disposition = behaviorRoll < 50
                ? TrafficDriverDisposition.Cooperative
                : behaviorRoll < 75 ? TrafficDriverDisposition.Nervous
                : behaviorRoll < 92 ? TrafficDriverDisposition.Argumentative
                : TrafficDriverDisposition.Fleeing;
            behavior.Configure(disposition);

            TrafficStopDriverProfile driver = vehicle.AddComponent<TrafficStopDriverProfile>();
            string[] firstNames = { "Jordan", "Avery", "Morgan", "Taylor", "Casey", "Riley", "Cameron", "Drew" };
            string[] lastNames = { "Miller", "Johnson", "Davis", "Garcia", "Wilson", "Brown", "Martinez", "Anderson" };
            string driverName = firstNames[Random.Range(0, firstNames.Length)] + " " +
                lastNames[Random.Range(0, lastNames.Length)];
            string plate = "FL" + Random.Range(1000, 9999).ToString() +
                (char)('A' + Random.Range(0, 26)) + (char)('A' + Random.Range(0, 26));
            DriverDocumentStatus licenseStatus = Random.value < .12f
                ? (Random.value < .5f ? DriverDocumentStatus.Suspended : DriverDocumentStatus.Expired)
                : DriverDocumentStatus.Valid;
            VehicleDocumentStatus registrationStatus = Random.value < .1f
                ? VehicleDocumentStatus.Expired : VehicleDocumentStatus.Valid;
            VehicleDocumentStatus insuranceStatus = Random.value < .12f
                ? VehicleDocumentStatus.NotFound : VehicleDocumentStatus.Valid;
            string dob = Random.Range(1975, 2005).ToString("0000") + "-" +
                Random.Range(1, 13).ToString("00") + "-" + Random.Range(1, 29).ToString("00");
            driver.Configure(driverName, dob, "FL-" + Random.Range(10000000, 99999999),
                licenseStatus, plate, driverName, registrationStatus, insuranceStatus);
        }

        private Transform CreateWaypoint(string waypointName, Vector3 position)
        {
            var waypoint = new GameObject(waypointName);
            waypoint.transform.SetParent(root, false);
            waypoint.transform.position = position;
            return waypoint.transform;
        }

        private CivilianCharacter CreateCivilian(string civilianName, Vector3 position, Color color, WorldClockSystem clock,
            WitnessStatementBook statements, WorldIncidentReporter reporter, CivilianRoutineAgent.RoutineStop[] schedule)
        {
            GameObject civilian = Make(civilianName, PrimitiveType.Capsule, position, new Vector3(.8f, 1f, .8f), color);
            civilian.AddComponent<CivilianRoutineAgent>().Configure(clock, schedule);
            CivilianCharacter character = civilian.AddComponent<CivilianCharacter>();
            civilian.AddComponent<CivilianWitnessAgent>().Configure(statements);
            civilian.AddComponent<Civilian911CallSource>().Configure(reporter, character);
            return character;
        }

        private CivilianRoutineAgent.RoutineStop Stop(int hour, int minute, Transform destination, string activity)
        {
            return new CivilianRoutineAgent.RoutineStop {
                startHour = hour,
                startMinute = minute,
                destination = destination,
                arrivalPauseSeconds = 5f,
                activity = activity
            };
        }

        private GameObject Make(string n, PrimitiveType t, Vector3 p, Vector3 s, Color c)
        {
            var go=GameObject.CreatePrimitive(t); go.name=n; go.transform.SetParent(root,true);
            go.transform.position=p; go.transform.localScale=s;
            var r=go.GetComponent<Renderer>();
            if (r != null) { var shader=Shader.Find("Universal Render Pipeline/Lit"); if(shader==null) shader=Shader.Find("Standard"); var m=new Material(shader); m.color=c; r.sharedMaterial=m; }
            return go;
        }
    }
}