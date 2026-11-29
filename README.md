# SHERIFF: AMERICAN LIFE

A Florida open-world law-enforcement and civilian life simulator. Target platform: compatible iPhone and iPad devices (minimum device requirements pending). Engine: Unity 6.3 (6000.3.25f1) with URP 17.3.0.

## Core game identity and gameplay

SHERIFF: AMERICAN LIFE is an LSPDFR-inspired open-world roleplaying game, not merely a traffic or dispatch simulator. The player should be able to live in the Florida-inspired world: go on duty or off duty, walk and explore, enter and exit vehicles, patrol, conduct traffic stops, investigate incidents, interact with NPCs, issue citations, arrest and transport suspects, shop, visit businesses, and use homes and public services. First- and third-person play are planned.

Off-duty gameplay is explicitly part of the design. Players should be able to leave duty and freely explore, shop at stores, visit gas stations, banks, homes/apartments and other businesses, drive personal vehicles, and take part in civilian life. On-duty state governs department equipment, patrol assignment, radio/MDT, dispatch and duty-specific interactions.

The intended world includes gas stations, convenience stores, grocery/retail stores, banks, houses, apartments, businesses, sheriff/police facilities, fire stations, hospitals, jails, courthouses, parking areas, neighborhoods, highways, rural areas, farms, forests and lakes. NPCs should have routines and believable reactions, shop and drive, obey traffic laws, call 911, witness incidents, cooperate, flee or surrender according to scenario context. The initial game is single-player-first, with sheriff deputy gameplay as the first playable role; police, highway patrol, SWAT, detective, fire, EMS and civilian roles are longer-term targets.

See [Core Gameplay Scope](DESIGN/CORE_GAMEPLAY_SCOPE.md) for the complete requirements and vertical-slice order. These are design targets; they are not all implemented yet.

## Phone-playable browser preview

A separate lightweight **3D browser preview** is available under [web-demo](web-demo/index.html), with touch movement, a patrol SUV, simplified driving, on/off-duty toggle, sample dispatch calls, and location interactions. It is a limited Three.js/WebGL playtest companion, not the Unity game build or a native iOS app. The public-facing project site is in [site](site/index.html) and links to the preview and official X account: [@officalsalgame](https://x.com/officalsalgame). The GitHub Pages deployment workflow is [deploy-web-demo.yml](.github/workflows/deploy-web-demo.yml). If GitHub Pages has not yet been enabled for this repository, open Settings → Pages and select **GitHub Actions** as the source. The workflow publishes the project site and nests the browser preview at `/playtest/`. The expected URL is https://kremityssytb.github.io/Sheriff--American-Life/ after a successful deployment.

## Current prototype foundation

- Unity 6 project and mobile URP setup
- Runtime greybox county blockout
- Third-person movement and camera-mode toggle
- Basic patrol vehicle controller
- Dispatch call prototype
- **World clock and weather foundation** (clear, cloudy, rain, fog lighting states)
- **Schedule-driven civilian prototype** with configurable daily destinations
- **Civilian witness prototype** that records nearby incident observations (seen/heard, description, confidence, location)
- **World incident event channel** for gameplay systems to publish disturbances, collisions, thefts, fires, and emergencies
- **Session-only witness statement collection** ready for a future MDT/investigation screen
- **Incident-driven dispatch prototype** that converts published world events into CAD calls with priority and lifecycle tracking
- **Ambient county incident director** with weighted collision, theft, disturbance, fire, medical, suspicious-activity, and assault reports
- **Physical greybox incident scenes** with collision wrecks/debris, fire and smoke particles, a prone medical patient, theft-scene actors, and disturbance participants
- **Civilian traffic prototype** with eight Rigidbody vehicles on a signalized junction plus a separate 24-vehicle four-way-stop test junction, visible stop signs and bars, stop-line braking, reservation-based entry, four full-road-width marked pedestrian crossings, four looping pedestrian test actors, multi-occupant trigger tracking, curb waiting, pedestrian-yield braking, three movement-specific inbound lanes per approach (left-turn, through, right-turn), cubic turn paths, and longitudinal two-car queues with speed/headway-based following-distance control, forward braking for raised static obstacles, a 1.25-second full-stop dwell before reservation requests, rolled-stop queue cleanup, one marked emergency test sedan with dispatch-controlled alternating red/blue lightbar and generated two-tone siren (OCALA-1 activates on EN ROUTE, siren stops ON SCENE, equipment shuts off when resolved/cancelled), emergency-vehicle reservation priority (without pre-emption or pedestrian bypass), and vehicle-to-vehicle collision reporting into dispatch
- **Civilian 911 call source** attached to test residents, with caller identity, location, and per-caller cooldown
- **Mobile MDT controller and runtime touch-screen prototype** for call selection, status actions, linked witness statements, and incident reports
- **Florida intersection priority rules and four-way-stop entry controller** with stopped-vehicle registration, arrival-order/right-side priority checks, simultaneous opposing left-turn conflict checks, exclusive intersection reservation with a short simultaneous-arrival arbitration window, and a pedestrian-conflict gate (integrated into the isolated four-way-stop test junction; the original signalized junction remains separate)
- Ocala first-playable system plan
- Mobile MDT interface design and controller foundation
- **First runtime player slice (source prototype):** spawns a deputy and patrol SUV in the Ocala greybox, provides a simple touch-oriented IMGUI control surface for walking/sprinting and driving, first/third-person camera switching, vehicle enter/exit with input handoff, and a session duty-state toggle

The runtime Ocala bootstrap now adds `CountyPlayerRuntimeController`, which creates the player, patrol SUV, camera anchors, simple touch-oriented controls, enter/exit handoff, and a session-level `CountyDutyState`. Vehicle exit now checks four nearby ground positions and capsule clearance, leaving the player seated if all exit points are blocked; this safeguard remains untested in Unity. The older keyboard-only controllers remain isolated in `SheriffAmericanLife.Legacy`. This is a source integration prototype only: the IMGUI controls, camera, vehicle physics, and duty behavior have not been tested in Unity or on iPhone. Duty state currently changes and reports its state; dispatch/equipment gating is not yet connected. See [Player Vertical-Slice Architecture Audit](DESIGN/PLAYER_VERTICAL_SLICE_AUDIT.md) for current status and gaps.

The current world blockout is still placeholder geometry. It is not yet an accurate Ocala map, and the clock, civilian, and witness scripts have not yet been profiled on an iPhone. Civilian routines currently use direct waypoint movement. Witness detection is a simple distance/field-of-view prototype: sound obstruction, visual line-of-sight, memory decay, interviews, and persistent records remain future work. Dispatch automatically creates a call when a gameplay system publishes a world incident. The ambient scenario director now publishes timed sample reports, and civilian 911 call sources expose callable report methods. Ambient incidents now spawn visible greybox scene actors before dispatch publication. They are static placeholders: traffic currently uses eight test vehicles at one greybox signalized intersection and 24 at a separate four-way-stop test junction, including one marked emergency test sedan. The stop-sign junction now includes representative straight, left-turn, and right-turn routes, but three inbound movement lanes per approach (left-turn, through, right-turn), with two vehicles queued longitudinally in each lane; four looping pedestrian actors now exercise the crosswalk triggers; actors wait at the curb while a vehicle occupies the junction, and approaching test vehicles brake before an occupied crosswalk, and rear vehicles reduce speed to maintain a braking- and headway-based gap behind traffic ahead; stop and crosswalk stopping offsets account for the vehicle's front bumper. Stop-line, clearance, and crosswalk reference points are converted through the junction transform. This is source-level behavior and remains uncompiled/untested; the individual STOP signs are placed roadside outside the forward vehicle probe paths. Adaptive signals, steering/lane-change obstacle avoidance, dispatch-to-emergency activation beyond the single OCALA-1 test unit, and vehicle occupant injuries are not implemented. A Florida intersection-priority policy helper, four-way-stop reservation controller, optional traffic-agent integration, and isolated four-approach test junction now exist. The original greybox junction remains signalized; the new stop-sign junction is active as a separate test area. Fire spread/extinguishing, patient treatment, suspect AI, EMS/firefighter AI, and civilian phone UI are also still not implemented. Dispatch calls, reports, and witness statements are session-only. The MDT now includes a runtime-generated Canvas screen with active calls, case details, witness/report tabs, status actions, and a floating open/close button. Dispatch resolution and cancellation now create reports linked to the originating incident, allowing the MDT to show a call's related records.

## World direction

The long-term world is based on real Florida geography and developed county-by-county:

1. Marion County — Ocala, Silver Springs, Belleview, Dunnellon and surrounding rural areas
2. Hillsborough County — Tampa, including Ybor City
3. Orange County — Orlando
4. Miami-Dade County — Miami
5. Lee County — Fort Myers
6. Volusia County — Daytona Beach
7. Duval County — Jacksonville
8. Leon County — Tallahassee

The 30 × 30 km multi-county world is a long-term target. Development starts with a compact, streamed Ocala district rather than loading the full world at once.

## Project continuity

- [Project continuity handoff](PROJECT_CONTINUITY.md) — current implemented systems, recent commits, verification limits, and next development steps for resuming work across conversations.

## Design and validation documents

- [Core Gameplay Scope](DESIGN/CORE_GAMEPLAY_SCOPE.md)
- [Player Vertical-Slice Architecture Audit](DESIGN/PLAYER_VERTICAL_SLICE_AUDIT.md)
- [Four-way-stop controller](DESIGN/FOUR_WAY_STOP_CONTROLLER.md)
- [Four-way-stop manual validation matrix](DESIGN/FOUR_WAY_STOP_TEST_MATRIX.md)
- [Traffic queue and following-distance prototype](DESIGN/TRAFFIC_QUEUE_AND_FOLLOWING.md)

## Project setup

1. Open with Unity Editor 6000.3.25f1 and allow packages to resolve.
2. Run **SHERIFF → Setup Mobile URP Project**.
3. Open Assets/Scenes/Main.unity and press Play.
4. The current source prototype creates a basic touch-oriented control surface at runtime; verify it in Unity before treating it as usable.

## iOS cloud build

The recommended phone-only route is Unity Build Automation through the Unity Cloud Dashboard. It connects directly to this GitHub repository and supports iOS builds on hosted macOS builders. The free allocation published for 2026 includes 100 Mac build minutes per month. If the free allowance is exhausted and no payment method is on file, Unity blocks further usage; do not add billing details or enable pay-as-you-go.

See [BUILDING.md](BUILDING.md) and the private [Unity-License setup repository](https://github.com/KremityssYTB/Unity-License) for setup instructions. Unity Build Automation must still be connected and configured by the account owner in the Unity Cloud Dashboard. The first cloud build has not yet been run.

The iOS build process generates an Xcode project; Xcode then builds it into an app. A distributable/installable IPA requires a separate packaging and Apple-signing step. An unsigned IPA is not directly installable.

The older GitHub Actions/GameCI workflow remains an alternative, but it requires a valid Unity Personal license secret named `UNITY_LICENSE`. That secret is not configured. Unity Personal activation is through Unity Hub; do not attempt manual `.alf` activation.

## Visual quality and mobile optimization

- See [Mobile Visual Quality and Performance Plan](DESIGN/MOBILE_VISUAL_QUALITY_BUDGET.md) for the art target, URP tuning gates, runtime baseline, and profiling requirements.
- Current vehicle art remains procedural placeholder geometry. The vehicle catalog has no production meshes assigned yet.
- Editor setup applies a provisional URP baseline (HDR, 2x MSAA, SRP Batcher, 45 m/two-cascade main shadows, no additional-light shadows, and no unused depth/opaque textures). Runtime frame pacing targets 60 FPS. These settings have not been profiled or tested on iPhone/iPad.

## iOS configuration

- Bundle identifier: com.kremityss.sheriffamericanlife
- Architecture: ARM64
- Graphics API: Metal
- Scripting backend: IL2CPP
- Render pipeline: URP

## Development priorities

1. Compile and run the new runtime player slice; fix any Unity API, input, collider, or camera issues.
2. Replace temporary IMGUI controls with a polished touch HUD and add a real joystick/hold controls.
3. Improve vehicle physics, collision handling, and camera transitions; validate the new safe-exit checks in Unity.
4. Connect duty state to dispatch, MDT, and equipment; the first civilian ID/enforcement actions are now duty-gated while off-duty conversation remains available.
5. Expand the traffic-stop encounter with driver dialogue, ticket records, and MDT case linkage (pull-over, fictional driver records, license/registration/insurance checks, and warning/citation decisions are now in source).
6. Add one usable store/gas station and one home/interior to prove off-duty civilian gameplay.
7. Return to traffic simulation validation and expansion after the player vertical slice is stable.

All art, audio, and models must be original or properly licensed.


## Driver disposition and traffic-stop dialogue update (2026-11-26)

- Added `TrafficStopDriverBehavior` with four fictional dispositions: cooperative, nervous, argumentative, and fleeing.
- County traffic spawns receive weighted randomized dispositions: 50% cooperative, 25% nervous, 17% argumentative, and 8% fleeing.
- Fleeing drivers make a brief 1.8-second forward escape attempt before the existing pull-over steering/braking behavior resumes. This is a bounded prototype, not a pursuit system.
- Once stopped, the mobile HUD shows the driver's disposition and offers a calm or firm approach. The selected response is written to the session incident report.
- Ending the stop resets the behavior state. No real-world databases or external services are used.
- Source inspection only: Unity compilation, vehicle physics, UI layout, and iPhone runtime tests remain outstanding.


## Traffic citation ledger and MDT update (2026-11-26)

- Added `TrafficCitationBook` as a session-only ledger for fictional traffic citations. Records include unique citation number, driver name, license number, plate, issue timestamp, grid-based county location, officer unit, violation descriptions, fine total, and payment status.
- Citation issuance is triggered only after all three document checks are complete and the deputy chooses CITATION for a profile with a document violation. A warning does not create a ticket.
- Fictional violation categories currently include suspended/expired/missing license, expired/missing registration, and missing/expired insurance. Prototype fine amounts are gameplay placeholders, not statements of real Florida law or court schedules.
- The mobile MDT now has a TICKETS tab showing ticket details and outstanding/paid state. MARK PAID changes the in-game session record to Paid; no real payment is processed.
- Citation creation also adds a traffic-stop report entry. Citation records and payment state are saved locally as versioned JSON under Unity's persistent data path; they are not synced to a server or shared between devices.
- Source checks confirmed the new data fields, ticket issuance path, MDT wiring, and balanced braces. Unity compilation, Play Mode, UI layout, and iPhone tests remain outstanding.


## Persistent traffic citation save update (2026-11-26)

- The citation ledger now loads and saves a versioned JSON file in Unity's `Application.persistentDataPath`.
- Issuing a citation and changing its payment status both trigger a save. Citation numbers use a persisted sequence counter and are reconciled against loaded ticket numbers to avoid reusing IDs after relaunch.
- Loading ignores unsupported/empty save data and catches file/JSON errors without preventing the game from continuing with an empty in-memory ledger. Save failures are logged; current-session records remain available.
- Save contents are fictional gameplay records only. They remain local to the device and are not backed up to a server.
- Source inspection only. Unity compilation, JSON round-trip testing, storage behavior on iOS, and device testing have not been performed.


## Persistent repeat-driver history update (2026-11-26)

- Added `TrafficDriverHistoryBook`, a versioned local JSON ledger stored at `Application.persistentDataPath/traffic-driver-history.json`.
- The ledger identifies fictional drivers by normalized license number or plate, records warning and citation outcomes, and tracks total recorded stops, warning count, citation count, last contact, and recent event details.
- The traffic-stop warning path records a warning only when the deputy chooses WARNING. The citation path records a history event only when a citation is successfully created.
- The MDT now exposes a HISTORY tab showing driver identifiers, prior stop totals, warning/citation counts, last outcome, and up to five recent events per driver. Ticket text now correctly describes locally saved records.
- History is fictional and local to the device; it is not connected to DMV, court, insurance, or police databases. Records are capped at 500 drivers and 20 recent events per driver.
- Source-level verification only. Unity compilation, JSON round-trip, save migration, UI layout, and iPhone runtime tests remain outstanding.


## Arrest booking workflow update (2026-11-26)

- Added `Assets/Scripts/Systems/ArrestBookingBook.cs`, a versioned local JSON register saved at `Application.persistentDataPath/arrest-bookings.json`.
- A booking is created only when the existing civilian arrest action succeeds after detention. Failed arrest attempts and detentions alone do not create booking records.
- Each fictional booking stores a unique MCB number, civilian name and game ID, arrest reason, timestamp, placeholder property-custody inventory, and custody status (AwaitingTransport, Booked, Released).
- The MDT now has a BOOKINGS tab. A deputy can mark an awaiting booking as booked, then mark a booked person released. Invalid state transitions are rejected by the ledger.
- The current arrest reason is generated from the existing fictional warrant flag or the completed-detention path. Property entries are generic placeholders; this is not a real search, evidence chain, jail connection, or legal workflow.
- Booking records are local to the device, capped at 500, and are not synced. Load/save errors are caught and logged.
- Source inspection only. Unity compilation, JSON round-trip, UI layout, transport gameplay, and iPhone runtime tests have not been performed.


## Prisoner transport and jail intake update (2026-11-26)

- Added a greybox Marion County Jail Intake building and marked vehicle intake bay near the sheriff office in the Ocala blockout.
- The on-duty deputy must be in the patrol SUV, have an awaiting-transport booking, and drive within 18 m of the intake bay to complete transport.
- Successful transport advances the booking from AwaitingTransport to Booked through the persistent arrest-booking ledger and adds a jail-intake report entry. The patrol SUV is stopped after the transfer.
- The MDT BOOKINGS tab now displays awaiting-transport instructions instead of allowing the deputy to bypass the vehicle transport step. Release remains an MDT action after booking.
- This is a prototype vehicle-to-record custody transfer. The arrested civilian is not physically seated in the SUV, and there is no animated escort, prisoner AI, collision restraint, jail interior navigation, or real justice-system connection.
- Source inspection only; Unity compilation, scene layout, vehicle handling, persistence round-trip, and iPhone runtime remain untested.


## Physical prisoner escort update (2026-11-26)

- `OfficerInteractionController` now emits a successful-arrest event only after a booking record has been created.
- `CountyPlayerRuntimeController` binds the new arrestee to the matching awaiting-transport booking, disables the civilian's scheduled routine, and follows the deputy on foot.
- Entering the patrol SUV seats the civilian in a visible passenger position. The passenger collider is disabled while seated to avoid interfering with the prototype vehicle; it is restored when the civilian exits the vehicle.
- Exiting the SUV returns the civilian to a following position. Completing transport places the civilian at the jail intake staging area and advances only that civilian's matching booking to Booked.
- The transport HUD now requires the currently escorted civilian and matching booking; older or unrelated pending records cannot be completed through the active escort.
- Prototype limits: one escorted prisoner at a time; no handcuff animation, escort hand-hold, seatbelt/restraint animation, prisoner AI, rear-seat door interaction, jail interior navigation, or persistence of the live NPC's world position. Booking data remains local and persistent; NPC placement is session-only.
- Source inspection only. Unity compilation, animation, collider/vehicle interaction, scene layout, save/load, and iPhone runtime remain untested.


## Ocala visual foundation update (2026-11-27)

- Added `OcalaVisualDressing` and wired it into the runtime county bootstrap after the greybox town and civilian layout are generated.
- The first-pass dressing adds road center/edge markings, crosswalk stripes, sidewalks and curbs, building roof caps and facade windows/doors, a simple gas-station canopy and pump islands, street lamps, utility cabinets, Florida palms, broad-canopy trees, and distant rural tree belts.
- Materials use the URP Lit shader when available, with authored roughness/smoothness and limited metallic/emissive values. The pass reuses shared materials within the dressing component.
- This is a procedural blockout enhancement, not GTA 6-level art: buildings, vehicles, people, foliage, and many details are still primitive geometry; no photogrammetry, high-resolution texture sets, advanced reflections, or production lighting have been added.
- The new geometry has not been profiled. It may need batching/LOD/visibility work before mobile release. Unity compilation, Play Mode, visual inspection, and iPhone performance tests remain outstanding.


## Patrol SUV visual pass (2026-11-27)

- Added `PatrolSuvVisuals`, a procedural first-pass Marion County sheriff SUV model with a multi-piece body, raised cabin, tinted windows, trim, mirrors, door handles, running boards, wheel/tire assemblies, alloy faces, grille, lamps, bumpers, plates, roof antenna, and sheriff/county markings.
- The existing root vehicle object and simplified root collider remain in place so the current vehicle entry, movement, and interaction code continues to use the same transform. Detail-part primitive colliders are removed. Existing red/blue lightbar controller is retained and positioned above the roof.
- This is still placeholder procedural geometry and not a photoreal production vehicle. A licensed/original high-quality vehicle mesh, proper UVs and texture maps, physically accurate glass/paint, interior, suspension, wheel animation, and lighting/reflection work remain future tasks.
- No Unity compile, Play Mode, visual inspection, or mobile performance test has been run; the source changes are committed but not runtime-verified.


## Civilian traffic vehicle visual pass (2026-11-27)

- Added `TrafficVehicleVisuals` and applied it to generated civilian traffic cars. Sedan actors now have a lengthwise body/cabin silhouette, tinted glass, mirrors, side sills, four tire/alloy assemblies, headlamps, tail lamps, and bumpers instead of visible colored cubes.
- Traffic actor roots now use unit transform scale with a lengthwise box collider (1.9 wide × 1.25 high × 4.2 long); existing Rigidbody and waypoint AI components remain on the same root.
- This remains procedural placeholder geometry, not final vehicle art. No Unity compile, Play Mode, collision inspection, or iPhone performance test has been run.

- Follow-up: added a first-pass SUV cabin interior with dashboard, instrument hood, center screen/console, gear selector, steering column/wheel, front bucket seats, rear seating, and footwells. This is visible placeholder geometry, not a finished cockpit; no interior materials/textures, functional instruments, or runtime validation yet.


## Lighting and weather refinement (2026-11-27)

- Updated `WorldClockSystem` to configure the active directional sun as the scene sun, use soft shadows with tuned strength/bias, and apply subtle Exponential Squared fog colors/densities for Fog and Rain weather. This is a code-level lighting pass; visual appearance and shadow cost must be checked in Unity on target devices.


## Civilian vehicle variety pass (2026-11-27)

- Added distinct procedural traffic classes: full-size pickup, family SUV, midsize/compact sedan, American muscle-style sedan, and low exotic sports-car silhouettes.
- Each spawned vehicle now receives a selected body style while preserving the existing traffic root, Rigidbody, driver profile, collision box, and waypoint AI.
- The pickup has a separate open bed and rails; the SUV has a taller cabin and lower cladding; the muscle-style car has a hood scoop and rear spoiler; the exotic has a lower/wider profile, splitter, diffuser, and rear engine cover.
- These are generic unbranded placeholder designs inspired by broad real-world vehicle categories. They are not licensed Ford, Dodge, Toyota, or Lamborghini models and do not use manufacturer logos. Exact branded vehicles require properly licensed or original production 3D models and permission for associated marks.
- Source changes are committed but not Unity-compiled or runtime-tested. Vehicle proportions, road clearance, collider fit, wheel contact, and mobile performance still require Play Mode and iPhone/iPad validation.


## Expandable vehicle catalog and downloadable content (2026-11-27)

- Added `VehicleModelCatalog` with a representative historical lineup spanning early classics through modern vehicles, including Ford, Dodge, Toyota, Chevrolet, Honda, Nissan, Volkswagen, Jeep, Tesla, and Lamborghini examples. It supports assigning original or properly licensed visual prefabs per model. The built-in entries currently have no production meshes assigned, so traffic still uses generic procedural silhouettes until assets are imported.
- Updated the traffic spawner to select a catalog entry and preserve the existing traffic actor root, Rigidbody, driver records, and waypoint AI. The current sample traffic count remains eight; the catalog is an expandable source, not a claim that every catalog entry is simultaneously present on roads.
- Added `ContentPackCatalog` metadata and `DESIGN/DOWNLOADABLE_CONTENT_ARCHITECTURE.md` for a small core install with optional vehicle, county, department, interior, gameplay, and audio/visual packs.
- The content manifest is not yet a functioning downloader/store. CDN hosting, remote manifest service, platform-built AssetBundles/Addressables, download UI, pause/resume, hash verification during downloads, install/uninstall handling, storage checks, and device testing remain outstanding.
- Source committed only; Unity compilation, Play Mode, iOS builds, and iPhone/iPad runtime tests have not been performed.


## Beta readiness and iOS target correction (2026-11-27)

- Added `BETA_READINESS.md` with explicit build/install, patrol-loop, world/traffic, stability/performance, and beta-operations acceptance gates. Unchecked items are unverified, not complete.
- Corrected `Assets/Editor/EnsureProjectSetupBeforeBuild.cs`: the pre-build hook had been forcing `iPhoneOnly` after project setup had correctly selected `iPhoneAndiPad`. It now selects `iPhoneAndiPad`, so cloud builds no longer intentionally override the iPad target.
- This is a source-level correction only. Unity compile, cloud build, Xcode build, signing, TestFlight upload, installation, and real-device tests remain outstanding.


## Beta handling update (2026-11-27)

- `Assets/Scripts/Vehicle/PatrolVehicleController.cs` now uses a Rigidbody-driven FixedUpdate controller rather than directly translating/rotating the vehicle Transform. It adds configurable acceleration, forward/reverse speed, steering, lateral grip, interpolation, mass, and continuous collision detection.
- This is an arcade handling foundation only. Wheel-collider suspension, real imported vehicle geometry, handling calibration, and iPhone/iPad collision testing remain outstanding. See `BETA_READINESS.md` for acceptance gates.


## 3D mobile browser playtest

The companion preview at web-demo/index.html now uses Three.js 0.180.0 and WebGL for a procedural 3D Ocala test district. It includes mobile touch movement, camera drag, a deputy avatar, patrol SUV, simplified driving, traffic, emergency lights, duty toggle, dispatch calls, and location interactions. It is intended for iPhone/iPad Safari testing while the main game continues in Unity 6.3 + URP.

This is a separate browser prototype, not a Unity WebGL build, native iOS/iPadOS app, or IPA. Three.js loads from jsDelivr, so network access and WebGL 2 are required. The district and assets are procedural placeholders; no Unity C# runtime or game state is shared. GitHub Pages must be enabled with Settings → Pages → Source: GitHub Actions, and the deployment workflow must pass before the preview can be considered live. Browser and device testing are still pending.


## 60-phase development roadmap

The project is following a 60-phase roadmap. Phases 1–10 are recorded as completed source-level milestones; Phases 11–60 are planned and will be completed incrementally. See [DESIGN/60_PHASE_DEVELOPMENT_ROADMAP.md](DESIGN/60_PHASE_DEVELOPMENT_ROADMAP.md). Phase completion does not imply Unity compilation, Play Mode, or device validation unless explicitly recorded.

## Phase 11 — persistent incident reports (2026-11-28)

- `IncidentReportBook` now loads and saves fictional incident reports to `Application.persistentDataPath/incident-reports.json` using versioned JSON.
- Report numbers use a persisted sequence and are reconciled against loaded report IDs to avoid reusing numbers after relaunch. The ledger is capped at 1,000 records and keeps newest records first.
- Writes use a temporary file before copying into the primary save path. Load/save exceptions are caught and logged so a storage failure does not crash the gameplay flow; a failed save may leave the current session record only.
- This is local device storage, not cloud sync or a real police records system. Unsupported/corrupt save data is not automatically migrated or repaired in this phase.
- Static source review only. Unity compilation, JSON round-trip, iOS filesystem behavior, and device tests remain outstanding.


## Phase 12 — persistent witness statements (2026-11-28)

- `WitnessStatementBook` now loads and saves fictional witness statements to `Application.persistentDataPath/witness-statements.json` using versioned JSON.
- Statement IDs use a persisted sequence and reconcile against loaded IDs. The ledger is capped at 2,000 newest statements; confidence is clamped to the supported 0–1 range when a statement is added.
- Writes stage through a temporary file before copying to the primary path. Load/save exceptions are caught and logged. Unsupported/corrupt save data is not automatically migrated or repaired, and records remain local to the device.
- Static source review only. Unity compilation, JSON round-trip, iOS filesystem behavior, and device tests remain outstanding.


## Phase 13 — persistent dispatch calls (2026-11-28)

- `DispatchCallManager` now loads and saves dispatch calls to `Application.persistentDataPath/dispatch-calls.json` using versioned JSON. Call IDs use a persisted sequence; loaded source-incident IDs are rebuilt into the duplicate-prevention index.
- Creating a call and each valid lifecycle transition (accept, en route, on scene, resolve, cancel) trigger a save. Unit names and terminal dispositions are trimmed. The local ledger is capped at 1,000 calls.
- Existing lifecycle guards remain in place. Resolve/cancel still add incident reports through the configured report book. Records are local to the device, with no server CAD or multiplayer synchronization.
- Writes stage through a temporary file before copying to the primary path. Load/save errors are caught and logged. Schema migration and automatic corruption recovery are not implemented.
- Static source review only. Unity compilation, JSON round-trip, restart lifecycle tests, iOS filesystem behavior, and device tests remain outstanding.


## Phase 14 — shared local save infrastructure (2026-11-28)

- Added `LocalJsonSave` as a shared helper for versioned local JSON ledgers. It validates file names, loads typed JSON payloads, writes through a temporary file, and logs failures without throwing into gameplay callers.
- If JSON parsing fails, the helper attempts to preserve a timestamped `.invalid-*` copy for inspection instead of silently overwriting the only original. It does not claim to repair the data. Unsupported schema versions remain the responsibility of each ledger.
- Refactored incident reports, witness statements, and dispatch calls to use the shared helper while retaining their existing per-ledger schema versions, sequence reconciliation, record caps, and lifecycle behavior.
- Existing booking, citation, and driver-history ledgers have not yet been migrated to this helper. This phase establishes the common path for subsequent consistency work.
- Static source review only. Unity compilation, JSON round-trip, corruption recovery, iOS filesystem behavior, and device tests remain outstanding.


## Phase 15 — cross-system case references (2026-11-28)

- Added a common `caseId` to incident reports, witness statements, dispatch calls, citations, and arrest bookings. Older report/witness/dispatch records fall back to their existing incident reference fields when loaded.
- Added `CaseFileIndex`, automatically attached to the runtime world root, to build a read-only `CaseFileSnapshot` across the five ledgers for a supplied case ID.
- Dispatch resolution/cancellation reports retain the dispatch case reference. Arrest and jail-intake reports retain the booking case reference. Citation follow-up reports retain the citation case reference. New citations/bookings receive stable default case IDs and expose `LinkToCase` for explicit joining.
- No automatic identity inference, cloud sync, or legal records integration. Static source checks only; Unity compile, Play Mode, runtime index behavior, save compatibility, and device testing remain unverified.


## Phase 16 — MDT case search and grouping (2026-11-28)

- Added case-ID search to the MDT through the `CaseFileIndex` and `MobileMdtController` APIs.
- Added a CASES tab to the runtime-generated MDT screen. It includes a text input, search action, matching case IDs, record counts by ledger, and a selected-case summary across incident reports, witness statements, dispatch calls, citations, and bookings.
- Selected dispatch-call report/witness views now use the shared case index first and preserve their previous incident-reference fallback when the index is unavailable.
- Static brace checks passed for the changed MDT and case-index sources. Unity compilation, runtime UI/input behavior, actual layout, and device tests remain unverified.


## Phase 17 — save profiles and clean new game (2026-11-28)

- Added a local save-profile catalog and active profile context. `SaveProfileManager.CreateNewGameProfile` creates a new isolated slot without deleting existing data; `StartNewGame` activates it and reloads the current build-settings scene. `SelectProfile` also reloads the scene after switching slots so already-loaded ledgers cannot write into the wrong profile.
- All six persistent gameplay ledgers now use `LocalJsonSave` and store data in `Profiles/<profileId>/` under `Application.persistentDataPath`.
- Default-profile migration copies old root-level JSON ledger files into the Default profile on first load and leaves the original files untouched. Invalid profile catalogs are preserved as timestamped backups.
- Profile APIs are registered on the runtime world root. A visible profile-selection menu is not included yet.
- Static brace checks passed for the changed profile and ledger sources. Unity compilation, profile switching, scene reload, legacy migration, JSON round-trip, and iPhone/iPad tests remain unverified.


## Phase 18 — save diagnostics and recovery messaging (2026-11-28)

- Added `LocalSaveDiagnostics` to count successful loads, missing ledgers, writes, legacy migrations, and failures. The gameplay Settings panel now displays save health and the active profile ID without exposing storage paths.
- Corrupt JSON and unsupported schema versions are preserved as timestamped copies before later writes can replace the active save. Write/migration failures are recorded; the settings warning tells players to keep app data rather than clearing it.
- Diagnostics are session-only. No automatic repair, cloud backup, or restore UI was added.
- Static brace checks passed for the helper, diagnostics, profile manager, all six ledgers, Settings UI, and player controller. Unity compilation, UI rendering, failure simulation, backup restoration, and device tests remain unverified.


## Phase 19 — retention and privacy-safe exports (2026-11-28)

- Added a 2,000-citation retention cap. Current local ledger limits: incident reports 1,000; witness statements 2,000; dispatch calls 1,000; bookings 500; citations 2,000; driver-history records 500 with up to 20 events per driver; save profiles 10.
- Added `FictionalRecordExportService` plus `MobileMdtController.BuildPrivacySafeExport()`. It produces a JSON snapshot containing record types, internal record IDs, hashed case-group keys, status labels, timestamps, and citation amounts.
- Export omits names, free-text details, license/plate/identification numbers, precise positions, and filesystem paths. Case IDs are SHA-256 hashed to preserve grouping without exposing the raw key.
- The API returns JSON in memory; a user-facing file/share workflow is not implemented.
- Static brace checks passed for export, retention, profile, and MDT controller sources. Unity compilation, large-ledger behavior, export round-trip/privacy testing, and iPhone/iPad validation remain unverified.


## Phase 20 — first save integrity audit (2026-11-28)

- Added `SaveIntegrityAudit`, which checks duplicate and missing internal record IDs across the five case ledgers, counts missing case references, validates the active profile ID, and confirms the active profile directory is scoped under the expected Profiles folder.
- The audit runs during gameplay initialization and feeds its result into the Settings save diagnostics. Duplicate/missing IDs or a profile-scope failure trigger CHECK REQUIRED messaging.
- Phases 1–20 are now recorded as completed source-level milestones. This is not a claim of a tested playable release.
- Static brace checks passed across the audit, save helpers, ledgers, export service, MDT, and runtime controller. Unity compilation, Play Mode, restart/persistence tests, profile switching, automated tests, and iPhone/iPad runtime tests remain outstanding.


## Phase 21 — duty state and dispatch availability (2026-11-28)

- Dispatch actions that change assignment/status now require the deputy to be on duty. The runtime controller configures `DispatchCallManager` with the active duty state.
- Going off duty is blocked while OCALA-1 has an active accepted/en-route/on-scene dispatch call, a traffic stop is active, or a prisoner is being escorted. Traffic-stop initiation now independently validates duty state.
- The MDT shows ON DUTY/OFF DUTY. Civilian enforcement remains duty-gated through the existing interaction controller; greeting and questions remain available off duty.
- Static brace checks passed for dispatch, player controller, MDT controller/screen, and duty state. Unity compile, Play Mode, duty workflow, and device tests remain unverified.


## Phase 22 — department selection foundation (2026-11-28)

- Added department metadata and selection validation. Marion County Sheriff's Office is the only playable option; future agencies are not represented as implemented content.
- The selected department is stored per save profile. Runtime callsign usage now comes from the selected department profile, and the MDT refreshes its unit label when the department changes.
- Static brace checks passed for the department manager, player controller, MDT screen, and dispatch manager. Unity compile, profile persistence, and device tests remain unverified.


## Phase 23 — deputy career progression model (2026-11-28)

- Added profile-scoped deputy career data with XP, completed shifts, department association, rank thresholds, and a 200-entry recent XP history. Rank ladder: Deputy Trainee, Deputy I, Deputy II, Corporal, Sergeant, Lieutenant; thresholds 0/100/300/600/1,000/1,600 XP. XP cap: 1,000,000.
- XP awards require a source ID and reject duplicate IDs still present in the bounded history. The career book tracks department changes and is registered on the gameplay world root.
- No gameplay XP rewards or career UI are active yet; later shift progression phases will use the model.
- Static brace checks only. Unity compilation, save round-trip, progression behavior, and device tests remain unverified.


## Phase 24 — patrol shifts and shift summaries (2026-11-28)

- Added profile-scoped patrol shift records with start/resume/end, unit callsign, department, patrol assignment, unique IDs, and up to 100 recent summaries.
- Going on duty starts or resumes the current unit shift. Going off duty ends the shift after active calls/traffic stops/prisoner transport are cleared. Shift closure also checks unresolved dispatch calls.
- Summaries track unit-resolved calls, reports, citations, and bookings. Completion awards 50 base XP plus 10 per resolved call (maximum 200) and records the shift ID for duplicate protection in career progression.
- MDT details show career rank/XP, active shift, assignment, and latest completed shift. Patrol assignment has a controller API but no zone-picker UI.
- Static brace checks passed for shift, career, MDT, and player sources. Unity compile, restart, duty transition, XP idempotency, and device tests remain unverified.


## Phase 25 — equipment inventory and duty-belt loadout (2026-11-28)

- Added profile-scoped equipment inventory/loadout data with radio, flashlight, restraints, medical kit, body camera, and protective vest slots. A standard default item is owned/equipped in each slot.
- Loadout edits and item removal are off-duty-only. MDT exposes the current loadout and controller API for later selection controls.
- These are data models only; visual gear, gameplay effects, equipment animations, and locker UI are not implemented.
- Static brace checks only. Unity compilation, save round-trip, duty gating, and device tests remain unverified.


## Phase 26 — uniform and appearance selection metadata (2026-11-28)

- Added profile-scoped uniform and appearance slots: uniform, shirt, trousers, boots, headwear, and badge. Only the Marion County Patrol Deputy appearance set is available.
- Selection is validated by department/role/slot and blocked while on duty. Department changes reset the selected appearance to the matching defaults.
- MDT DETAILS displays the selected appearance metadata. Actual clothing assets, model swaps, materials, and animations are not implemented.
- Static brace checks only. Unity compile, save persistence, duty gating, and device visual tests remain unverified.


## Phase 27 — radio channel and event model (2026-11-28)

- Added a profile-scoped local radio event log capped at 200 entries, with sequential IDs, unit, channel, event type, related dispatch call, timestamp, and 160-character message limit.
- Added MARION-PRIMARY and MARION-TAC channel selection to the MDT. Dispatch status transitions automatically create radio log entries; manual text and unit-status event APIs are available while on duty.
- No voice chat, push-to-talk audio, multiplayer radio, or remote dispatch is implemented.
- Static brace checks passed for radio, dispatch, MDT, and runtime sources. Unity compilation, persistence, event ordering, and device tests remain unverified.


## Phase 28 — backup requests and responding-unit state (2026-11-28)

- Added persistent backup requests with requesting/responding unit fields and Requested, Acknowledged, EnRoute, OnScene, Cleared, and Cancelled states. Transitions are validated and stored in the active save profile.
- Backup request lifecycle updates are logged to the local text radio. Active requests block going off duty and closing the patrol shift until cleared or cancelled. MDT displays recent requests and responder status.
- This is not AI backup: no NPC deputy spawns, no route simulation, and no networked unit dispatch exists.
- Static brace checks only. Unity compilation, transition tests, restart behavior, duty/shift guard tests, and device tests remain unverified.


## Phase 29 — patrol zones and beat assignment (2026-11-28)

- Added authored patrol zone metadata. Ocala Central is playable; Ocala North, Ocala South, and Belleview are planned and unavailable.
- Shift records store a validated patrol zone ID and display label. MDT DETAILS lists zones and allows assignment to the available beat.
- No GIS boundaries, GPS coverage, road graph, routing, or zone-based gameplay enforcement is implemented.
- Static brace checks passed for patrol zones, shift book, MDT, and runtime controller. Unity compile, migration, assignment behavior, and device tests remain unverified.


## Phase 30 — repeatable deputy shift loop (2026-11-28)

- Duty now starts/resumes a persistent patrol shift. Off-duty transition and direct shift closure are blocked until traffic stops, prisoner escort, assigned dispatch calls, and active backup requests are cleared.
- Shift start/assignment/end are logged to local radio. Shift summaries count resolved calls, reports, citations, bookings, backup requests, and award 50 base XP plus 10 per resolved call (max 200), with shift-ID duplicate protection.
- MDT supports simulated backup request progression using OCALA-2 as a manually acknowledged responder; no AI unit or network dispatch is created.
- Startup integrity audit now checks career, shifts, backup requests, radio events, and active patrol-zone validity in addition to the earlier ledgers.
- Phases 1–30 are complete as source-level milestones. Unity compilation, Play Mode, end-to-end workflow, persistence/restart, and iPhone/iPad validation remain outstanding.


## Phase 31 — first usable convenience store interaction (2026-11-28)

- Added the Ocala Quick Stop greybox with a front entrance opening, window/sign, shelves, counter, and a local interaction point.
- On foot and within range, the mobile HUD shows ENTER STORE. The panel opens/closes and automatically closes when leaving the area or opening Settings.
- Purchases, stock, prices, and in-game currency are not implemented yet; those are Phase 32.
- Static brace/escape checks passed for store, bootstrap, player controller, and touch UI sources. Unity compile, collision testing, mobile layout, and device tests remain unverified.


## Phase 32 — fictional currency and convenience-store checkout (2026-11-28)

- Added profile-scoped County Credits wallet starting at 250 CC, a four-item store catalog, inventory, and persisted purchase history (200 recent transactions).
- Prices: water 2 CC, snack 3 CC, first-aid kit 25 CC, flashlight batteries 5 CC. Checkout is available only while the store is open and the player is in range. Quantities are limited to 1–10 and inventory stacks to 999.
- The mobile store panel shows wallet/inventory and purchase controls. If persistence fails, the purchase is rolled back in memory and no successful charge is reported.
- No real-money payments or item gameplay effects are implemented. Save integrity audit now checks wallet and transaction data.
- Static brace/escape checks passed for economy, UI, runtime, audit, and world bootstrap sources. Unity compile, purchase behavior, save failure, and device tests remain unverified.


## Phase 33 — enterable residential starter home (2026-11-28)

- Added one fictional Ocala starter home with an exterior blockout and a separate enterable interior containing basic living-room, kitchen, and bedroom placeholder geometry.
- On foot and near the exterior door, the mobile HUD shows ENTER HOME. Inside, it shows EXIT HOME and returns the player to the exterior door location. This is a local teleport-based greybox, not an interior streaming system.
- No property ownership, rent, sleep, wardrobe, storage, household NPCs, burglary, or home customization exists yet.
- Static source checks passed for brace balance and required method/UI references. Unity compile, Play Mode, movement/collision, visual layout, and device tests remain unverified.


## Phase 34 — home rest and bounded time advance (2026-11-28)

- Added a REST 8 HOURS action inside the starter home. It is shown only while off duty with no active shift and advances the in-game clock by eight hours.
- Time advancement is bounded to a positive value no greater than 12 hours. Rest changes only world time; no health/energy/needs restoration or clock persistence is implemented.
- Static brace checks passed. Unity compilation, lighting behavior, duty gating, and device tests remain unverified.


## Phase 35 — profile-backed home storage (2026-11-28)

- Added persistent home storage for the four existing store items. Pocket inventory and home storage are saved together in the same profile economy file.
- The home interior has a STORAGE action. The panel shows pocket/home quantities; tapping an item moves one unit between them. Stack limit is 999, transfer quantity is bounded, and failed saves roll back the in-memory transfer.
- Save integrity audit now checks home-storage item IDs and quantities. No additional item catalog, furniture, storage capacity upgrades, or item-use effects are implemented.
- Static brace/reference checks passed. Unity compilation, save round-trip, failure injection, mobile layout, and device tests remain unverified.


## Phase 36 — basic consumable use and needs values (2026-11-28)

- Added hydration and satiety values to the local profile economy. Bottled water restores up to 25 hydration; snack packs restore up to 20 satiety. Both values are capped at 100.
- The home inventory panel displays current values and has USE WATER / USE SNACK actions. Items are consumed from pocket inventory only; home storage items must be withdrawn first.
- Item removal and need restoration save together, with in-memory rollback if persistence fails. Save audit checks both values stay within 0–100.
- Needs do not decay over time or affect gameplay yet. First-aid kits and batteries are not usable items. Unity compile, persistence, UI, and device tests remain unverified.


## Phase 37 — bounded needs progression (2026-11-28)

- Hydration and satiety now decrease by one point per 30 minutes of real elapsed time, down to zero. The game checks periodically while active and on application resume.
- Offline processing is capped at eight hours per check, so extended app suspension cannot cause unlimited needs loss. Failed saves roll back the values and timestamp.
- This remains a prototype-only meter with no movement, health, or mission penalties. Unity compilation, pause/resume, persistence, and device tests remain unverified.


## Phase 38 — home wardrobe interaction (2026-11-28)

- Added a home-only wardrobe panel for switching between standard/lightweight patrol uniform, standard/short-sleeve shirt, and sheriff cap/campaign hat metadata options.
- The action is available only inside the starter home while off duty and with no active patrol shift. It reuses the profile-scoped appearance book and rolls back selection if saving fails.
- This does not change the deputy's visible model; clothing assets and visual swaps are not implemented. Unity compile, save-failure, UI, and device tests remain unverified.


## Phase 39 — vehicle ownership and garage registry (2026-11-28)

- Added profile-backed vehicle ownership records. The starter profile receives a placeholder player-owned sedan at the Ocala home and a separate department-fleet patrol SUV at the sheriff station.
- MDT DETAILS lists vehicle names, ownership type, garage location, and stored/assigned metadata. Save audit validates IDs and required fields.
- These records do not spawn vehicles or add garage buildings, purchase/sale, keys, fuel, damage, or vehicle selection. Unity compile, persistence, and device tests remain unverified.


## Phase 40 — starter home driveway and parking slot (2026-11-28)

- Added a driveway greybox with parking lines and a single home parking-slot marker. The placeholder starter sedan is assigned to that slot in profile data.
- Vehicle records now include a garage slot ID. Assignments are unique among player-owned vehicles and save-failure safe; MDT and save audit display/check the slot.
- No vehicle is spawned or physically parked. There is no garage door, parking collision, or vehicle access system. Unity compile, migration, and device tests remain unverified.


## Phase 41 — vehicle maintenance metadata (2026-11-28)

- Player-owned vehicle records now track fuel, condition, and odometer. Added save-safe usage, refuel, and repair APIs with bounded inputs and 0–100 percentage limits.
- MDT displays the values and save audit checks their ranges. These values are not yet connected to driving, fuel consumption, damage, or repair-shop gameplay.
- Static checks only; Unity compilation, persistence, and device tests remain unverified.


## Phase 42 — Ocala Auto Service (2026-11-28)

- Added `VehicleServicePoint` and an Auto Service greybox marker separated from the Quick Stop interaction radius.
- Added mobile service controls. Service access is restricted to the service-point radius, on-foot play, and off-duty state with no active shift.
- Refuel adds 20 percentage points for 10 County Credits; repair adds 20 condition points for 25 County Credits. Full values are rejected, values remain capped at 100, and only the registered player-owned starter sedan is eligible.
- Added save-safe `TrySpendCredits` and `RefundCredits` wallet operations. If the vehicle record update fails after debit, the controller attempts a refund and reports if that refund also fails. Wallet and vehicle records are separate local files, so this is compensating rollback rather than a truly atomic cross-file transaction.
- The starter sedan is still a registry placeholder: no physical civilian vehicle spawn, garage retrieval, or driving integration exists. The service marker does not imply a functional mechanic NPC, workshop interior, tow service, or production vehicle simulation.
- Static source checks only; no Unity compilation, Play Mode, wallet/vehicle failure injection, UI layout, or iPhone/iPad test has been performed.


## Phase 43 — personal vehicle prefab readiness gate (2026-11-28)

- Added `VehiclePrefabReadinessGate`, configured from a new `starterCivilianVehiclePrefab` field on `CountyWorldBootstrap`. A candidate must have a root `Rigidbody`, `PatrolVehicleController`, and `Collider` before it is considered a drivable prefab.
- The starter-home driveway HUD now exposes a disabled garage status control while the player is near the parking slot. It reports whether a candidate prefab passes the basic readiness check; it does not spawn or move a vehicle.
- No suitable personal vehicle prefab is currently assigned in the repository. The existing `VehicleModelCatalog.visualPrefab` entries are for traffic visuals and are not automatically accepted as drivable vehicles.
- This phase deliberately does not instantiate the placeholder sedan or convert a traffic silhouette into a fake owned vehicle. Safe spawn/return and player-control integration remain Phase 44.
- Static structural checks only; no Unity compilation, prefab asset validation in the Unity Editor, runtime UI test, or iPhone/iPad test has been performed.


## Phase 44 — guarded personal vehicle garage lifecycle (2026-11-29)

- Added `VehicleGarageLifecycle`, configured from the validated prefab readiness gate, ownership registry, and starter-home garage slot.
- Spawn is fail-closed: it requires a validated assigned prefab, player ownership, stored state, a configured slot, no existing spawned instance, and an unobstructed driveway volume. It never creates a vehicle from the metadata-only placeholder or traffic visual catalog.
- Return requires the spawned instance to be within the home garage slot range and a successful profile-backed stored-state update before the instance is destroyed. Failed registry writes cancel the transition.
- Scene teardown destroys any temporary spawned instance and attempts to restore the registry stored state. The garage HUD now displays lifecycle availability/status.
- No valid personal vehicle prefab is assigned in the repository, so the runtime correctly remains unavailable and actual spawn/return has not been tested.
- Static source inspection only; no Unity compile, Play Mode, prefab validation, obstruction/save-failure test, or iPhone/iPad test has been performed.


## Phases 44–46 — personal vehicle playable prototype (2026-11-29)

- The starter garage now has a functional spawn/return action. When no custom prefab is assigned, the world bootstrap generates a temporary original low-poly sedan template with a Rigidbody, root collider, and the existing mobile arcade vehicle controller.
- The spawned sedan can be entered within 5 metres. Mobile gas, brake, steering, camera, and exit controls are routed to the selected personal vehicle; the patrol SUV remains independently available. Prisoner transport remains tied to the patrol SUV.
- Added an owned-vehicle usage tracker. It accumulates odometer distance and persists in 0.1 km batches; fuel decreases by 1% per 15 km and condition decreases by 1% per 30 km. Pending usage remains queued if a save fails.
- Collision impacts reduce saved condition by 1–3 points at configured relative-speed thresholds. The tracker writes changes through the existing player-owned vehicle ledger.
- The procedural sedan is a gameplay placeholder, not a production model. The system remains source-only until Unity compile and runtime testing confirm physics, spawn clearance, camera behavior, control routing, save persistence, and return behavior.


## Phase 47 — traffic lane-change avoidance (2026-11-29)

- Added bounded forward obstacle detection and left/right lane-clearance checks to civilian waypoint traffic.
- Agents choose a clear lateral offset on straight approaches, hold it briefly to reduce oscillation, and preserve existing following/braking behavior when no safe offset is available.
- Avoidance is suppressed near configured traffic-signal stop lines and while controlled by a four-way-stop intersection controller. Fixed-size physics buffers avoid per-tick allocations.
- This remains prototype lane-offset behavior; it is not full lane graph navigation or a complete collision-free traffic simulation. Unity runtime verification is still outstanding.


## Phase 48 — traffic signal and intersection conflict hardening (2026-11-29)

- Signal green/amber/all-red timings now have validated minimums, and the controller exposes all-red state and remaining phase time.
- CanProceed explicitly rejects amber and all-red states; only the active axis green phase may proceed.
- Four-way-stop arbitration now rejects invalid arrival timestamps and clamps arbitration timing. Invalid timestamps conservatively yield.
- Existing occupancy, pedestrian conflict, right-side priority, earlier-arrival priority, and oncoming left-turn checks remain in place.
- Source review only; runtime intersection behavior remains unverified.


## Phase 49 — emergency vehicle traffic yielding (2026-11-29)

- Added an on-duty patrol emergency-light toggle. Nearby civilian traffic detects the active patrol lightbar and attempts to pull over to a clear shoulder.
- Traffic agents use bounded shoulder-clearance checks, a short hold, and a six-second failure timeout before returning to route following. Active officer-initiated traffic stops are not replaced.
- This is a greybox behavior and does not include siren audio or complete emergency right-of-way rules. Runtime verification remains outstanding.


## Phase 50 — pursuit prototype

A bounded single-player pursuit state machine is now connected to traffic stops. It starts only for an on-duty stop involving a fictional fleeing driver, tracks Active and Searching states, and ends safely when the subject stops, contact is not regained within the search window, duty ends, an actor becomes unavailable, or the two-minute limit is reached. The traffic-stop HUD shows pursuit status, elapsed time, distance, and the latest message. This remains a short greybox prototype, not a full pursuit system. No Unity compile, Play Mode, or device test has been performed.
