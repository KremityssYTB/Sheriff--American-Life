# Project Continuity Handoff

Last updated: 2026-11-29 (Phase 49 emergency traffic yielding)

This file is the durable handoff for continuing SHERIFF: AMERICAN LIFE across ChatGPT conversations. The GitHub repository on `main` is the source of truth; inspect current file contents and SHAs before every edit.

## Project identity and constraints

- Project: SHERIFF: AMERICAN LIFE
- Repository: https://github.com/KremityssYTB/Sheriff--American-Life
- Branch: `main`
- Engine target: Unity 6.3 (`6000.3.25f1`) + URP 17.3.0
- Target platform: compatible iPhone and iPad devices; minimum hardware/iOS requirements are not yet established. User's current test device is iPhone 16e / A18, iOS 27.2.1.
- Bundle ID: `com.kremityss.sheriffamericanlife`
- User workflow: iPhone-only; no Mac, PC, or Chromebook available. Do not assume Unity Editor or Xcode can be run locally.
- Keep changes mobile-conscious and clearly distinguish source checks from Unity compilation, Play Mode, and device tests.

## World direction

Florida-inspired multi-county open-world law-enforcement and civilian-life simulator. Long-term 30 x 30 km streamed world, developed county-by-county. First playable area is Marion County / Ocala. Planned counties: Marion (Ocala), Hillsborough (Tampa including Ybor City), Orange (Orlando), Miami-Dade (Miami), Lee (Fort Myers), Volusia (Daytona Beach), Duval (Jacksonville), Leon (Tallahassee). First/third-person cameras; law enforcement, fire, EMS, and civilian gameplay.

## Core game vision and user requirements

The core game is an LSPDFR-style open-world roleplaying game with a highly detailed, lived-in Florida-inspired world. It is not just a traffic simulator or dispatch prototype. Preserve the full player-life loop as the highest-level design requirement.

- **On duty and off duty:** the player must be able to go on/off duty. Off duty allows free exploration, stores/businesses, homes, personal vehicles, and civilian activities. Duty state controls duty equipment, patrol assignment, radio/MDT, dispatch, and role-specific actions.
- **Police gameplay:** on-foot and vehicle patrol, walk/run, explore, enter/exit vehicles, traffic stops, driver interaction, ID checks, warnings/citations, investigations, evidence, witness/suspect interviews, reports, dispatch/911, radio, backup, pursuits, detain/cuff, search where justified, arrest, and prisoner transport.
- **Departments/roles:** sheriff deputy is the first playable role; longer-term roles include municipal police, highway patrol/trooper, SWAT, detective, firefighter, paramedic/EMS, and civilian roleplay. Include uniforms, equipment, ranks, career progression, and promotions.
- **Equipment:** interactive duty belt, flashlight, radar, bodycam, MDT, radio, taser/less-lethal tools, and appropriate weapons.
- **Civilian/world life:** believable NPC schedules, conversations and reactions; shopping, driving, traffic-law behavior, 911 calls, witness behavior, suspect/victim roles, fleeing and surrendering behavior.
- **Places that must become usable:** gas stations, convenience stores, grocery/retail stores, banks, houses, apartments, general businesses, sheriff/police facilities, fire stations, hospitals, jails, courthouses, and parking areas. Stores should be enterable and support staff/service interaction and purchases; gas stations support refuelling; homes and apartments support meaningful entry/home interactions.
- **World scale and setting:** huge GTA6-like ambition with realistic lived-in detail, but built as a mobile-scalable streamed world. Florida counties/cities remain: Marion/Ocala, Hillsborough/Tampa including Ybor City, Orange/Orlando, Miami-Dade/Miami, Lee/Fort Myers, Volusia/Daytona Beach, Duval/Jacksonville, Leon/Tallahassee. Long-term 30 × 30 km; start compact in Ocala/Marion. Include cities, towns, rural areas, highways, farms, forests, lakes, neighborhoods and service infrastructure.
- **Initial release scope:** single-player first. First- and third-person cameras. Build the sheriff-deputy vertical slice before expanding to every role/county.
- **Production limits:** iPhone 16e/A18, Unity 6.3 + URP 17.3, iOS; iPhone-only workflow. No local Mac/PC/Chromebook assumed. Use original/properly licensed assets and do not copy proprietary LSPDFR/GTA assets or source.

The detailed scope and staged build order are in `DESIGN/CORE_GAMEPLAY_SCOPE.md`. Treat these as user requirements and planned features, not as claims that they already exist.

## Current committed prototype

- Runtime greybox Ocala blockout; not an accurate finished map.
- World clock/weather, civilian routines, witness observations, incident bus, ambient incident director, greybox incident scenes, dispatch/CAD, civilian 911 call source, runtime mobile MDT.
- Eight-vehicle signalized traffic test junction.
- Separate four-way-stop test junction with Florida arrival-order/right-side priority policy, exclusive intersection reservation, pedestrian occupancy gate, full-stop dwell, and queue cleanup.
- Four-way-stop junction has left-turn, through, and right-turn inbound movement lanes on each approach, individual stop bars/signs, cubic Bézier movement paths, lane markings, and two queued vehicles per lane (24 test vehicles).
- Traffic agents use forward sphere-cast speed limiting for vehicle following and raised static obstacles. This is braking-only; no steering around obstacles or lane changes.
- One north-approach through-lane lead sedan is marked as the emergency test vehicle, with a dark-blue body, dispatch-controlled alternating red/blue lightbar, and generated two-tone siren. The unit is named `OCALA-1`: MDT ACCEPT assigns it, EN ROUTE activates lights and siren, ON SCENE stops the siren while keeping lights active, and RESOLVED/CANCELLED turns both off. It receives priority over ordinary waiting traffic at the four-way stop, but cannot pre-empt an occupying vehicle or bypass pedestrian occupancy. This is a single-unit prototype; full CAD assignment, emergency pull-over behavior, and fleet support remain unimplemented.
- Vehicle collisions can publish incident reports into dispatch.

## Player vertical-slice integration (2026-11-26)

New source committed on `main`:
- `Assets/Scripts/Player/CountyPlayerRuntimeController.cs` creates a player deputy, a patrol SUV, camera anchors, simple runtime touch-oriented IMGUI controls, on-foot movement/sprint, driving throttle/steering, vehicle enter/exit, camera switching, and a duty toggle.
- `Assets/Scripts/Systems/CountyDutyState.cs` provides a session-level on/off duty state and an `OnDutyChanged` event.
- `Assets/Scripts/Player/ThirdPersonWalker.cs` now exposes camera assignment and movement enable/disable methods.
- `Assets/Scripts/Vehicle/PatrolVehicleController.cs` now exposes control enable/disable and immediate stop methods.
- `Assets/Scripts/Systems/CameraModeController.cs` now exposes runtime camera/anchor configuration.
- `Assets/Scripts/World/CountyWorldBootstrap.cs` now spawns the player runtime controller after the Ocala world and civilian/incident setup.

Important limitations:
- The touch controls are temporary IMGUI buttons, not a polished joystick/HUD. Touch interaction behavior still needs Unity/iPhone verification.
- Vehicle motion remains simple transform-based movement, not Rigidbody vehicle physics.
- The duty state is session-only and currently changes the state/event; dispatch, MDT, equipment, uniform, and role gating are not yet connected.
- Enter/exit uses a distance check, hides the player while seated, and places the player beside the SUV on exit; safe exit collision/obstacle checks are not yet implemented.
- The player slice is source-integrated into the runtime county bootstrap, but has not been compiled or run in Unity.

The earlier duplicate root-level controller isolation remains in place. The legacy keyboard path is preserved for compatibility but the new runtime player controller is now additionally spawned by the world bootstrap. Do not treat source integration as a playable/tested build.

## Recent traffic commits (2026-11-26)

- `8e1b718c17dfd611f443cd9044321442271a78b9` — lane-specific turn paths.
- `0e260491ce53e9aabc790dc8453cf8d58cd0e94e` — route waypoint sequencing and stop-bar orientation.
- `12c4080a92bb5a894380a4a736e37f0226cec292` — README and validation updates for lane geometry.
- `5ebb8a69be12bedb64395672929ca58992d40e01e` — lane-marking alignment on both road axes.
- `6078a35fd9a28e1f20f9fa375f5561c64a7bce79` — forward obstacle-aware braking in traffic agent.
- `12a49520e51a38598c28b8b774f3ca5dfc347e39` — emergency vehicle priority in four-way-stop controller.
- `e63c64d5335521c7343b75bb8ccf5071080368c8` — emergency designation API on traffic agent.
- `4865f47945afc00c93e9476fb11456ea45b9ab77` — queue/following and obstacle/emergency design docs.
- `8bbdb284bece15ee02812f703f2a241d56ef934d` — four-way-stop controller docs.
- `3bff77cbcadb47c10fd00ad3f1356a339c87476f` — manual validation matrix.
- `fcb59ece86074c832898efca1e915f82222f257f` — README update.
- `2d7f889a72631ba2fc0e1a5199e98cc2e0d542fd` — move stop signs out of vehicle probe paths.
- `c65d6de9f66e48a4a2214a8e8b7a19290cb7a316` — protect emergency priority in deadlock fallback.
- `b84f5e631dbf74efc73b8980c2d467ce7965c2af` — spawn marked emergency test sedan.
- `7662b8a186862ac05213cbf83685843ab63a0f15` — add renderer-only alternating lightbar controller.
- `3790ac02b6e3af034085a13fa1b41e8c48bfeb8a` — wire animated lightbar into test sedan.
- `d4b9725930be9494bfb131e8fca0aca5fbfc7de0` — README continuity link.
- `e12560d910f0a91ef5ff72b1893420526006b909` — correct traffic count and obstacle validation in README.
- `05cbe89c357fe795267d79609bb92458ca3f09d6` — add stop-sign clearance test case.
- `1b13ed004bea33199c7f1212705da32721dda180` — document roadside sign and obstacle response.
- `c65d6de9f66e48a4a2214a8e8b7a19290cb7a316` — emergency fallback guard.
- `73b0d240799730e0b875efcebde149014353ac57` — document marked emergency sedan.
- `7662b8a186862ac05213cbf83685843ab63a0f15` — renderer-only lightbar controller.
- `3790ac02b6e3af034085a13fa1b41e8c48bfeb8a` — animated lightbar spawner integration.
- `954545430b970b68fe02d4f09c00b889062161ec` — generated two-tone emergency siren.
- `832223bc488ca61f2da4ba3fc44acdeaa0609bde` — dispatch lifecycle response-unit bridge.
- `325fd6c549b92bc951d693d2bc589d49e76d539b` — make emergency lightbar dispatch-activated.
- `d7cad6b2c7ddcb1307a5d1628fa9e909b4478a3e` — wire siren and response unit into test sedan.
- `d815ff3aef66d69f5c91244dea050314e7f8a348` — README dispatch-linked response update.
- `975e217dc1828c6ee2ed5a558ac463ce558e7108` — add dispatch/siren manual validation cases.
- `e956f30285e0152f46fefbd08525525b0a020198` — document emergency response state transitions.
- `180778b25675efd8f0b50619d285ee48ec7b6027` — ensure lightbar is off before dispatch.

## Key source and documentation files

- `Assets/Scripts/Player/ThirdPersonWalker.cs`
- `Assets/Scripts/Vehicle/PatrolVehicleController.cs`
- `Assets/Scripts/Systems/CameraModeController.cs`
- `Assets/Scripts/UI/MobileControls.cs`
- `Assets/Scripts/Systems/OfficerInteractionController.cs`
- `Assets/Scripts/World/CountyTrafficVehicleAgent.cs`
- `Assets/Scripts/World/CountyEmergencyLightbar.cs`
- `Assets/Scripts/World/CountyEmergencySiren.cs`
- `Assets/Scripts/World/CountyEmergencyResponseUnit.cs`
- `Assets/Scripts/World/CountyFourWayStopTestSpawner.cs`
- `DESIGN/PLAYER_VERTICAL_SLICE_AUDIT.md`
- `DESIGN/CORE_GAMEPLAY_SCOPE.md`

## Verification status

Repository files were fetched after the recent edits. Source-level checks confirmed the legacy namespace isolation and explicit bootstrap references, and inspected the mobile movement/vehicle/camera bridge APIs. This does not prove C# compilation or runtime behavior.

Not completed:
- Unity compilation
- Unity Play Mode tests
- Physics/collider tuning
- iPhone 16e profiling or runtime test
- Successful iOS export/IPA or end-to-end build

The manual validation matrix is a checklist, not a test report. Do not claim any Unity/device test passed.

## Next development steps

1. Run Unity compilation/Play Mode for the newly integrated player slice and fix errors.
2. Replace temporary IMGUI controls with a polished mobile joystick and hold-based buttons; verify portrait and landscape safe areas.
3. Improve patrol SUV movement, collision/physics, camera transitions, and safe exit placement.
4. Connect `CountyDutyState` to dispatch, MDT, uniforms/equipment, and duty-only actions while keeping off-duty free roam active.
5. Add player focus/raycast interaction with civilians and connect the existing officer interaction/report systems.
6. Build one traffic stop, suspect response, detain/cuff/search/arrest, and prisoner transport loop.
7. Add one usable store/gas station and one home/interior.
8. Expand Ocala only after the first loop is stable; traffic simulation expansion remains secondary.

## Working protocol

When the user says “Continue”, resume from this file and the current GitHub `main` branch. Fetch current contents and SHAs before editing. Commit the next logical implementation and update the documentation. State exactly what changed and what was actually verified. Do not imply memory storage, compilation, or runtime testing that did not happen.


## Ocala-first daily development decision (2026-11-26)

The user wants to complete Marion County/Ocala before beginning the other counties, with incremental GitHub updates each development day. This is the agreed production order: build a complete, connected Ocala/Marion first-release region, then reuse its systems and expand to Hillsborough/Tampa (including Ybor City), Orange/Orlando, Miami-Dade, Lee/Fort Myers, Volusia/Daytona, Duval/Jacksonville, and Leon/Tallahassee. “Complete Ocala” means a coherent playable county region with urban, residential, commercial, civic, rural, and surrounding-town content; do not attempt to model all 900 km² at full detail before a working slice exists.

Daily roadmap: `COUNTIES/OCALA_DAILY_ROADMAP.md`. It defines the county acceptance gate, daily push/documentation protocol, and a first-week milestone outline. The first vehicle roster should cover vehicle classes rather than every real-world make/model: patrol SUV, civilian sedan/SUV, pickup, delivery van, emergency vehicle, then additional motorcycles, buses, trucks, utility and specialty vehicles. Use original or licensed assets and a shared handling/data definition.

## Immediate iPhone playtest route

A standalone 2D browser preview has been added under `web-demo/index.html`. It is a temporary companion intended to be opened in mobile Safari; it is not the Unity runtime and does not replace the Unity project. A GitHub Pages deployment workflow is at `.github/workflows/deploy-web-demo.yml`. Its deployment must be checked in Actions before giving the user a live URL.

The Unity iOS workflow currently fails at its explicit preflight because the repository has no `UNITY_LICENSE` Actions secret. Latest inspected run #127 stopped at “Verify Unity project and license”; the Unity export and macOS packaging jobs were skipped. The repository also has no `ProjectSettings/EditorBuildSettings.asset` and no `Assets/Scenes` directory at the time of this audit, so the enabled-scene/build setup must be resolved before a Unity build can succeed. To avoid automatically failing the iOS workflow on every source push, its trigger is now manual-only until the user configures a valid Unity license and the scene/build settings are ready.

The mobile player runtime source had an unresolved `onDuty` identifier in its duty button label. This was corrected to read `CountyDutyState.IsOnDuty`; the patrol vehicle now starts with its controls disabled, and sprint uses a hold-style repeat button. This is a source correction only, not a compile/test result.


### Browser preview deployment status (2026-11-26)

- `web-demo/index.html` and `.github/workflows/deploy-web-demo.yml` are committed.
- Browser preview includes touch movement, walk/drive state, enter/exit, patrol SUV, duty toggle, emergency lights, dispatch call generation, location interactions, and basic Ocala landmark/building placeholders.
- First Pages workflow failed at Configure GitHub Pages because the repository Pages site did not exist.
- Second attempt used `enablement: true` but failed with “Resource not accessible by integration” when trying to create the Pages site. This is a repository configuration permission gate, not an HTML build error.
- User must open repository Settings → Pages → Build and deployment → Source = GitHub Actions, then rerun “Deploy Ocala browser preview”.
- Expected site URL after successful deployment: https://kremityssytb.github.io/Sheriff--American-Life/
- Do not claim it is live or tested on iPhone until the deployment and actual browser test succeed.
- The preview is a standalone 2D browser playtest companion; it is not the Unity game, WebGL build, or iOS IPA.

The Unity iOS workflow's latest run stopped at its explicit preflight: missing `UNITY_LICENSE` Actions secret. The export and macOS Xcode package jobs were skipped. The repository also currently has no `Assets/Scenes` directory or `ProjectSettings/EditorBuildSettings.asset`; scene creation and Build Settings must be added before a Unity build can pass. The iOS workflow is now manual-only to prevent every GitHub source push from triggering a known failing license preflight.


## Cloud licensing/build setup update (2026-11-26)

- User constraint remains iPhone-only, no Mac/PC/Chromebook, and $0 budget. Do not recommend paid cloud PCs or paid subscriptions.
- Private setup repository: https://github.com/KremityssYTB/Unity-License. Its README now documents Unity Build Automation as the recommended route, with GameCI/.ulf retained only as an alternative.
- Current preferred path: Unity Build Automation from the Unity Cloud Dashboard, connected to this public GitHub repository. Unity's 2026 DevOps pricing update lists 100 Mac build minutes/month for iOS/macOS builds, plus other free allocations. If a free limit is reached without a payment method, access is blocked; do not add billing details or enable pay-as-you-go.
- Unity Build Automation supports GitHub and Unity 6000.3 LTS. The game repo has `ProjectSettings/ProjectVersion.txt` identifying 6000.3.25f1.
- Unity Build Automation still requires one owner-authenticated setup in the Unity Cloud Dashboard: create/launch a free Unity Cloud Personal project, connect GitHub, select this repo and `main`, then create an iOS target on a macOS builder. Start with manual builds; auto-build requires webhook write permission.
- For manual builds of this public repo, use the minimum public-repository read access token in Unity's dashboard. Never send the token in chat or commit it.
- The repo now includes `Assets/Editor/EnsureProjectSetupBeforeBuild.cs` and `[InitializeOnLoad]` on `ProjectSetup` so the generated Main scene and iOS settings are prepared in a clean cloud checkout. These source changes have not been compiled or verified in Unity.
- Unity iOS output is an Xcode project. A distributable/installable IPA still needs Xcode packaging and Apple signing; do not call the Xcode export an IPA.
- Existing GameCI workflow still needs a valid `UNITY_LICENSE` secret. No .ulf has been generated, and no Unity license or Apple signing credentials are stored in the repo.


## Safe patrol vehicle exit update (2026-11-26)

- Commit: `202c33cb143c8a4e954579eb001d5d432f969352`.
- `Assets/Scripts/Player/CountyPlayerRuntimeController.cs` now searches left, right, behind, and ahead of the patrol SUV for an exit position.
- Candidate positions require a downward ground hit and an unoccupied player capsule volume.
- If no safe candidate is found, the player remains in the vehicle; the controller does not force an unsafe exit.
- This has only been checked at source level. Unity compilation, Play Mode physics behavior, and iPhone testing remain outstanding.
- Next source milestone: connect the player focus/interaction path to nearby civilians, then build the first traffic-stop encounter. Do not expand to another county before the Ocala gameplay loop is coherent.


## Civilian focus and mobile interaction update (2026-11-26)

- Added player-centered civilian focus in `CountyPlayerRuntimeController`: nearest civilian collider within 5.5 m becomes the active contact; focus clears while driving.
- Added touch HUD actions: greet, questions, request ID, warning, citation, detain, arrest, and release.
- `OfficerInteractionController` now receives the player's `CountyDutyState`; ID and enforcement actions require on-duty status. Greeting and questions remain available off duty.
- Added a downtown contact civilian near the initial spawn so the loop can be exercised immediately in the first county greybox.
- Source changes are committed to `main`; no Unity compile, Play Mode, iPhone input, or runtime tests have been run.
- Next: build a traffic-stop encounter from an actual traffic vehicle, including safe pull-over, driver contact, document check, warning/citation decision, and report linkage.


## Traffic stop pull-over update (2026-11-26)

- Added a traffic-stop request state to `CountyTrafficVehicleAgent`: it accepts a roadside target, steers toward it, brakes, exposes `IsPulledOver`, and can resume its route.
- The player patrol SUV now creates a simple red/blue lightbar and displays a PULL OVER control when an on-duty deputy is within 24 m of civilian traffic.
- During the stop the HUD reports PULLING OVER / VEHICLE STOPPED and allows CANCEL STOP / END STOP. Ending the stop resumes the civilian vehicle and disables the lightbar.
- This is not yet a complete traffic stop: driver contact, license/registration/insurance checks, warning/citation workflow, and report linkage remain next.
- Source was inspected and committed. No Unity compilation, physics simulation, or iPhone test has been performed.


## Traffic stop driver/document workflow update (2026-11-26)

- Added `Assets/Scripts/Systems/TrafficStopDriverProfile.cs` for fictional driver identity, license, plate, registration, and insurance records.
- `CountyWorldBootstrap` now assigns each spawned traffic vehicle a fictional driver profile. Most documents are valid; selected profiles have a suspended/expired license, expired registration, or missing insurance to support varied encounters.
- `CountyPlayerRuntimeController` now exposes license, registration, and insurance checks after a vehicle is fully pulled over.
- Each check and the final warning/citation decision is recorded in the session-only `IncidentReportBook` with driver and plate details.
- The player can end the stop to resume traffic and disable the emergency lightbar.
- This is a closed fictional gameplay loop; it does not query real Florida DMV, insurance, or police systems. No Unity compile, simulator, or device test has been run.
- Next: add driver response dialogue and escalation behavior, then connect citations to a ticket record and the MDT case view.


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
- Citation creation also adds a traffic-stop report entry. The ledger and payment state are saved locally as versioned JSON; repeat-driver history is also saved locally in a separate versioned file.
- Source checks confirmed the new data fields, ticket issuance path, MDT wiring, and balanced braces. Unity compilation, Play Mode, UI layout, and iPhone tests remain outstanding.


## Persistent traffic citation save update (2026-11-26)

- Commit: `040bfafe4e982561600e50cb045c59fdf354f593` — `Assets/Scripts/Systems/TrafficCitationBook.cs`.
- The citation ledger now reads/writes a versioned JSON save at `Application.persistentDataPath/traffic-citations.json`.
- Citation issuance and payment-status changes save immediately. The next ticket sequence is persisted and reconciled against loaded citation numbers.
- Empty, unsupported-version, malformed, or unreadable save data is handled without crashing the ledger; load failure starts an empty in-memory list. Save failure is logged while current-session records remain accessible.
- The save is local to the device; there is no cloud sync or cross-device sharing.
- Source inspection only. No Unity compile, JSON round-trip test, iOS storage test, Play Mode test, or iPhone runtime test has been run.
- Next: extend the arrest flow with transport and a usable jail facility, then verify the full civilian-to-booking loop in Unity when an editor/build environment is available. Keep records fictional and local.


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

- Commit `7ecc60ae319edde67200e7e42b54cf00fcd15fa2` added `Assets/Scripts/World/OcalaVisualDressing.cs`; commit `eefb677c30dd8596b97c60d746e931f8156e2128` corrected world-space placement of its generated details; commit `30476aa04b99e27be388a1257a8c38123897faa6` wires the dressing pass into `CountyWorldBootstrap`; commit `4289c669e6b32793fc4fe022e8e52b95aaae6586` documents the scope in README.
- The generated Ocala blockout now receives sidewalks, curbs, road markings, crosswalk stripes, basic facade windows/doors/roof caps, a gas canopy and pump islands, street lamps, utility cabinets, palms, broad-canopy trees, and distant rural tree belts.
- This is a first-pass procedural visual layer only. It does not yet produce photorealistic/GTA 6-level visuals: core buildings, cars, people, and much of the world remain primitive placeholders. Production-quality assets, detailed PBR texture sets, realistic vehicle models/interiors, improved lighting/reflections, LODs, and mobile profiling are still required.
- No Unity compile, Play Mode, visual inspection, or iPhone performance test was possible from the GitHub source connection. Treat this as committed source, not a verified in-game visual result.
- Next graphics milestone: replace the patrol SUV and civilian traffic cubes with original/licensed detailed vehicle prefabs, then establish a consistent PBR material/lighting target and profile on supported iPhone/iPad tiers before scaling the world.


## Patrol SUV visual pass (2026-11-27)

- Commit `c511a0803c2df8471b6e2918a6766a0609699702` adds `Assets/Scripts/Vehicle/PatrolSuvVisuals.cs`, a procedural first-pass SUV model. Commit `6c27ed0d1ebfa8b5cd416ef03949d058e7e3ceef` wires it into `CountyPlayerRuntimeController` and moves the red/blue lightbar modules above the roof. Commit `24a396bc2ec5debb8c90ce53e4a0dd280b3f8872` corrects front/rear badge text orientation.
- The original vehicle root and collider are preserved for compatibility with the current movement, enter/exit, and interaction code. The old cube renderer is hidden; visual detail primitives have their colliders removed.
- Model details include multi-piece body/cabin, tinted glass, trim, side mirrors, handles, running boards, four tire/rim assemblies, grille, headlamps, tail lamps, bumpers, plates, antenna, and Marion County Sheriff markings.
- This remains procedural blockout art, not GTA 6-level realism. It has no final UV/textures, real vehicle mesh, detailed interior, physically based glass implementation, suspension, animated wheels, or verified reflection setup. Unity compilation, Play Mode, visual inspection, and iPhone/iPad performance testing remain outstanding.
- Next: improve civilian traffic vehicle silhouettes and add a proper shared PBR material/lighting pipeline, then replace placeholder world assets with original or properly licensed high-quality art.


## Civilian traffic visual pass (2026-11-27)

- Commit `29ffeffe2235c5f506337ecf678a42cd6b3e8254` adds `Assets/Scripts/Vehicle/TrafficVehicleVisuals.cs` with procedural sedan body/cabin, glass, mirrors, wheels, lamps, bumpers, and trim. Commit `d63c33c68c5dd1a73b371b994d3a37a646f73797` wires the model into `CountyWorldBootstrap.SpawnTrafficVehicle`.
- Civilian traffic roots preserve their Rigidbody and waypoint AI, use unit transform scale, and receive a lengthwise 1.9 × 1.25 × 4.2 box collider. Visual child colliders are removed.
- This is still primitive placeholder geometry and has not been compiled or visually/performance tested in Unity. Confirm sedan heading, collider fit, wheel-ground contact, and mobile performance in Play Mode before treating it as verified.
- Next: replace procedural car parts with original/licensed production meshes and PBR textures; add interior geometry and wheel animation only after basic runtime validation.

- Follow-up commit `9096c0ba0be33664d7a94ed7a5e62223348050d8` adds first-pass patrol SUV cabin geometry: dashboard, instrument hood, center display/console, shifter, steering column/wheel, front seats/headrests, rear seating, and footwells. These details have not been inspected in Unity; verify visibility through the glazing and check for intersections before further refinement.


## Lighting and weather refinement (2026-11-27)

- Commit `a00aa680236aa8319cefc6372bc84b6b7c8deba8` updates `WorldClockSystem`: active sun is assigned to `RenderSettings.sun`, soft shadows and bias/strength are configured, and weather fog now uses Exponential Squared mode with color-tinted, lower-density haze for Fog/Rain.
- No Unity compile or visual/performance validation has been performed. Soft shadows may be expensive on older supported devices and will need quality-tier tuning after profiling.

- Commit `5754f76033a4966afbc6b18ddc567216625aefb5` changes the iOS player target from iPhone-only to iPhone + iPad, matching the stated supported-device goal. Minimum supported hardware/iOS still needs to be defined and tested.


## Civilian vehicle variety pass (2026-11-27)

- Commit `99ecde3cab338ac514770c48c9caca38b9da0092` adds `TrafficVehicleStyle` and separate procedural silhouettes for sedan, pickup, SUV, muscle, and exotic classes in `TrafficVehicleVisuals.cs`.
- Commit `c173d036a641cbc79d76d0eb8a5a4c28eec01ff5` assigns the eight current Ocala traffic actors a mix of those styles without replacing their existing traffic AI, Rigidbody, driver/document records, or root collider.
- Visual distinctions include pickup bed/rails, taller SUV cabin and cladding, muscle-car hood scoop/spoiler, and low/wide exotic body with front splitter, rear diffuser, and engine cover.
- These are generic unbranded placeholder designs, not exact Ford, Dodge, Toyota, or Lamborghini vehicles. Exact branded models require licensed/original production meshes and rights to use associated trademarks.
- No Unity compilation, Play Mode, collision/clearance inspection, or iPhone/iPad runtime test has been performed. Source-only milestone.


## Vehicle catalog and downloadable content direction (2026-11-27)

- Commit `013242228d25f32756319db7a2aff82f1feed96f` adds `Assets/Scripts/Vehicle/VehicleModelCatalog.cs`: an expandable historical vehicle catalog with model/year/manufacturer/style, traffic weight, speed multiplier, and optional visual prefab. Its representative built-in lineup spans early classics through modern models and includes Ford, Dodge, Toyota, Lamborghini, and other manufacturers. The built-in entries do not contain actual 3D models; until real original/properly licensed prefabs are assigned, the existing generic procedural silhouettes remain the fallback.
- Commit `e347117be2b983d4c6eb3fad32082059725aa859` updates `CountyWorldBootstrap` to select a catalog entry for each spawned traffic actor, apply its style/speed profile, and instantiate an assigned visual prefab as a child while preserving the existing root physics and traffic AI. The current test scene still spawns only eight traffic actors.
- Commit `481b13b20eb85264f027d57fe34776212fdfe4e4` adds `Assets/Scripts/Content/ContentPackCatalog.cs`, a ScriptableObject manifest for stable pack IDs, categories, versions, estimated sizes, HTTPS bundle URLs, SHA-256 metadata, dependencies, base-install inclusion, and removability.
- Commit `61824b55c3be24cee7ae2f663f6267e9f5bbc25a` adds `DESIGN/DOWNLOADABLE_CONTENT_ARCHITECTURE.md`. Target model: compact core game plus optional vehicle collections, county expansions, departments, interiors/businesses, gameplay systems, and audio/visual packs. It defines storage checks, integrity verification, dependencies, streaming, Wi-Fi preference, and safe uninstall requirements.
- The catalog/manifest are foundations only. No CDN, hosted bundles, remote manifest, in-game store/browser, actual downloader, resume logic, storage reservation, SHA verification pipeline, or pack install/uninstall workflow exists yet. Actual car meshes and other pack assets must still be imported and packaged.
- Source changes are committed but have not been compiled in Unity or tested in Play Mode/iOS on device.

## Beta preparation update (2026-11-27)

- Commit `641ea989535cb07a98725f7f71c012d2a9feace9` fixes a conflicting iOS build setting in `Assets/Editor/EnsureProjectSetupBeforeBuild.cs`: the pre-build hook was overriding the iPhone+iPad setting from `ProjectSetup` and forcing iPhone-only. It now sets `iOSTargetDevice.iPhoneAndiPad`.
- Commit `aabfd3c3b8974af4cd2b256bfaf8028c7e1780d3` adds `BETA_READINESS.md` with explicit acceptance gates for project import/compile, iOS export/build/sign/install, the patrol gameplay loop, world/traffic, performance/stability, and beta operations.
- Current source has core prototype systems, but the scene remains a generated blockout and the mobile HUD is still an immediate-mode GUI prototype. No Unity compilation, cloud build, Xcode build, signing, TestFlight upload, installation, or real-device tests have been completed in this work session. Treat all unchecked beta gates as unverified.


## Beta handling implementation (2026-11-27)

- Commit `d1ca0c1bad928bc76b0f17a82cc7e8d86ccd910c` replaces direct Transform movement in `PatrolVehicleController` with a required Rigidbody and FixedUpdate-based arcade movement. It configures interpolation, continuous collision detection, mass, and frozen roll/pitch; exposes acceleration, speed, steering, coast drag, and lateral grip tuning.
- Commit `498ad0c798baa5fbeb9f5dca6c148349ceba7e09` updates beta acceptance gates to require actual patrol vehicle collision/handling tuning. This does not yet provide WheelColliders, suspension, production vehicle meshes, or verified driving feel. Unity compile and device validation remain outstanding.


## Visual quality and mobile optimization pass (2026-11-27)

- No production vehicle models are integrated. The vehicle catalog contains real make/model/year metadata, but built-in entries have no visual prefabs; current traffic and patrol SUV art remain procedural placeholders.
- Commit `dc2f7b963dd0891ce0932cf0c7b11871a8692c85` removes the extra `Florida Sun` created by editor scene setup. `CountyWorldBootstrap` creates and assigns the single county sun to `WorldClockSystem`.
- Commit `3b17e8f5d120ae2e124cb4403b972fe562d80335` removes colliders from decorative Ocala dressing primitives and destroys the component-owned shared materials when the dressing component is destroyed. Gameplay collision remains on the base world geometry.
- Commit `0566b1bb0a3482afd09dc787f7e5452efc9cec51` throttles dynamic sun updates to a 0.15-second interval and applies shadow configuration when the sun is assigned rather than rewriting it each lighting tick.
- Commit `747c0a3e60036b9cced6a230d1806fa2b68a0b9b` adds `MobilePerformanceBootstrap`, a provisional 60 FPS/VSync-off baseline with LOD bias 1.0, 45 m global shadow distance, two cascades, background loading priority, and 256 MB mipmap-streaming budget. It is attached by `CountyWorldBootstrap` in commit `ceb2dedd9ae46bbf5fd4e3086b5931e112f4f5f7`.
- Commit `f547be738a9cfb97e02f565368cda0fe8b38407c` adds `DESIGN/MOBILE_VISUAL_QUALITY_BUDGET.md`, covering production art requirements, URP settings to inspect, profiling, and device quality tiers.
- Important: the generated URP asset still needs inspection/tuning in Unity 6.3.25f1. These source changes have not been compiled, visually inspected, profiled, or tested on iPhone/iPad. The 60 FPS value is a target cap, not a measured result.

- Follow-up URP configuration commits `eafcefd1b49ee0401aed8dca339f28a5d0fd3e87` and `a531a9b4be0f5222fb4373af2debf60975f04de0` configure the generated Unity 6.3 URP asset with HDR, 2x MSAA, 1.0 render scale, SRP Batcher, no dynamic batching, 45 m shadow distance, two cascades, 2048 main-light shadow map, soft main-light shadows, no additional-light shadows, a two-light per-object cap, and no depth/opaque texture unless later needed. These values use URP 17.3 public asset APIs and serialized shadow toggles. Verify the generated asset in the editor before build.

- Commit `47709ae53f7f7fba29783bf8444dc02f859af2bb` changes procedural civilian vehicles to share paint/glass/tire/trim/alloy/lamp materials and use per-renderer material property blocks for unique paint colors. Commit `57123039542119eacf1f3733d6e2e3a2e6f19c56` releases the shared traffic materials when the county world is regenerated; commit `626b19cc1d99156bf438646a34a210bcb7bb93a2` releases them when the county bootstrap is destroyed. Commit `3b4e1772806b9684dd57d0d14d7205449f51b76b` adds teardown cleanup for procedural patrol SUV materials. These changes reduce duplicate material allocations; no frame-time or memory measurement exists yet.

- Follow-up commit `1abd53e77c9d2ffc44cfabb38c1cd21d9f88a08b` makes the runtime bootstrap apply shadow distance/cascade values directly to the active `UniversalRenderPipelineAsset` (with QualitySettings fallback), so the runtime shadow budget is not dependent on built-in-pipeline settings.


## Production vehicle art pipeline (2026-11-27)

- Commit `fd284e4149c577c146bba7ebeb943bc18d7e6cc5` adds `Assets/Editor/VehiclePrefabValidator.cs`, an editor-only menu validator for all `VehicleModelCatalog` assets and a selected vehicle prefab. It reports missing prefabs as warnings (procedural fallback is intentional), and checks renderer presence, missing mesh/material references, LODGroup presence, renderer/material-slot budgets, root scale, and recommended wheel/light/interior anchors.
- Adds `DESIGN/VEHICLE_VISUAL_ASSET_STANDARD.md` defining legal asset provenance, prefab axes/hierarchy, wheel and optional light/interior anchors, LOD expectations, mobile budgets, and integration steps. Vehicle art must be original or properly licensed for commercial use and redistribution.
- The validator is source-only and has not been run in Unity. It does not validate license rights, visual quality, model dimensions, UVs, wheel placement, or actual mobile performance. No real vehicle model has been added; the catalog still falls back to procedural visuals until a valid prefab is assigned.


## Runtime mobile visual presets (2026-11-27)

- Commit `41c40494ad6fe8fd7629eca6af257d7f12c9db38` updates `MobilePerformanceBootstrap` with saved Performance, Balanced (default), and High presets. Presets apply frame-rate caps, LOD bias, shadow distance/cascades, MSAA, render scale, and HDR on the active URP asset; selection persists with PlayerPrefs.
- Adds `DESIGN/MOBILE_QUALITY_PRESETS.md` with the provisional preset matrix and required profiling/validation gates.
- No visible Settings UI is connected yet. Values are provisional; no compile, renderer validation, frame-time capture, thermal test, or iPhone/iPad test has been performed. Do not claim any preset achieves its target FPS.


## Frame-rate settings and ProMotion (2026-11-27)

- Commit `816c6e92577ca5642848ef7f6ed2090834f08220` introduces `MobileFrameRateMode` with 30, 60, 120 FPS, and Unlimited modes, saved separately from the visual-quality preset. Unlimited maps to Unity's `Application.targetFrameRate = -1`; it does not mean hardware can render infinitely fast.
- Commit `60d53841929e2bda9439f98855bb76082683219d` decouples the frame-rate choice from the visual-quality preset so changing graphics quality no longer overwrites the user's selected cap.
- Commit `166ea0f3703daac0d087327137d52710e986d6ee` adds a Settings button and in-game Frame Rate panel to the current prototype HUD. The panel exposes 30, 60, 120, and Unlimited and displays the selected mode.
- Commit `ae99b9657ec71b87e417b1068f7c72b9dc50d8eb` adds an iOS build postprocessor that sets `CADisableMinimumFrameDurationOnPhone=true` in the generated Info.plist. This is required for high refresh rates on supported ProMotion iPhones; iPad Pro does not require the key, but it is harmless.
- Unity's iOS behavior still follows device refresh support. The primary iPhone 16e target has a 60 Hz display, so it cannot physically show 120 FPS. ProMotion iPhones/iPad Pro models may support up to 120 Hz when enabled, but actual sustained game FPS is not guaranteed. Unlimited requests the platform's native maximum, not infinite rendering.
- The current HUD is still an immediate-mode prototype, not production UI. These changes have not been compiled or tested in Unity, exported to Xcode, or measured on hardware.

- Follow-up commit `f60687a58cc18cc43f060fa6cd43f47cd547025a` removes the final legacy frame-cap assignment from visual preset selection, so switching Performance/Balanced/High no longer overrides the separately selected frame-rate mode.
- Follow-up commit `e7831d15c883a658f162e7b147122a2a10898a54` moves the Settings panel draw call to the end of the prototype HUD pass so it renders above gameplay controls.
- Static source checks after these commits found balanced braces in all three changed C# files, all four frame-rate options wired, persistence present, Unlimited mapped to -1, and the ProMotion Info.plist key present. This is not a Unity compile or runtime test.


## Settings panel graphics controls (2026-11-27)

- Commit `ab82099a87ce8d7ec43eedc9de0ffdbbc239ca73` adds Performance, Balanced, and High graphics preset buttons to the in-game Settings panel. The buttons call `MobilePerformanceBootstrap.SetPreset`; quality and frame-rate preferences remain separate.
- Commit `0a6ae549ca8e558e5997bf0a4dbfc3d00ed79911` makes Settings modal while open (so gameplay controls are not processed behind it) and scales the panel against short screen heights.
- Current settings UI is still IMGUI prototype code. Static source checks only; no Unity compile, layout inspection, touch test, or device profiling has been completed.


## Input-release safety pass (2026-11-27)

- Commit `8db4deeef0bae5415071440f80f5a1854d4077e7` clears walking, sprint, throttle, and steering inputs while the Settings modal is open. This prevents a held sprint/gas input from remaining active behind the modal.
- The same change adds `OnDisable` cleanup to release movement and vehicle inputs when the player runtime controller is disabled.
- Static source checks only; Unity compilation and actual touch-input behavior remain unverified.


## HUD safe-area pass (2026-11-27)

- Commit `855fcd7f832714bd04cdcb0c2358ba64888dee92` moves the existing IMGUI HUD into the current `Screen.safeArea` rectangle. HUD layout width/height calculations now use the safe-area dimensions, and the GUI matrix is restored after both the Settings-modal and normal HUD draw paths.
- This is a first safe-area accommodation for notches, rounded corners, and home-indicator insets on iPhone/iPad. It is not a finished responsive UI; actual orientation changes, smallest supported screens, split-screen iPad layouts, and touch hit targets still require Unity/device validation.
- Static source review only; no Unity compilation or visual/device test was performed.


## Live frame performance readout (2026-11-27)

- Commit `7272dee6b3cc7b9ab4cb85a16d2428eac53551f1` adds smoothed unscaled frame-time sampling to `MobilePerformanceBootstrap`, exposing measured FPS and milliseconds per frame without allocating per sample.
- Commit `1e0939b7f109cb5da2828d1b4a3f0f6c812c9f2c` displays the live FPS/frame-time readout in the Settings panel and expands the panel slightly to fit it.
- These are runtime diagnostics, not a performance guarantee or a substitute for Unity Profiler CPU/GPU/memory/thermal captures. Metrics have not been verified in a Unity player or on devices.


## Three.js browser playtest companion (2026-11-27)

- Replaced the previous 2D web-demo/index.html preview with a standalone Three.js 0.180.0 ES-module scene rendered through WebGL.
- The preview is designed for mobile Safari on iPhone/iPad and responsive desktop browsers. It uses viewport-fit cover, safe-area insets, pointer/touch controls, adaptive renderer sizing, and a capped device-pixel ratio.
- The scene includes a schematic Ocala/Marion test district, road grid and lane markings, procedural buildings, trees/palms, civilian traffic, a patrol SUV with red/blue light emitters, a deputy avatar, a third-person follow camera, and camera drag look.
- Playtest actions include on/off duty, enter/exit patrol SUV, walk/sprint, basic driving/steering, emergency lights, location interaction prompts, dispatch call generation, and clearing a call by reaching its marker.
- A basic FPS readout is included for rough browser-side observation. It is not a benchmark or substitute for Safari/Web Inspector or Unity Profiler measurements.
- Three.js is loaded from the jsDelivr CDN; an internet connection is required. WebGL 2 support is required. The preview has not yet been verified in mobile Safari, on iPadOS, or on desktop browsers.
- The browser project is a separate prototype companion. It does not compile Unity C# into WebGL, share Unity runtime state, produce an IPA, or replace the native Unity iOS/iPadOS target.
- The browser map and art are schematic procedural placeholders, not an accurate GIS map or production-quality art. The browser driving model is intentionally simplified and is not the Unity Rigidbody vehicle implementation.
- The previous preview script contained a stale null element lookup for carInteract; replacing the page also removes that broken handler.
- GitHub Pages still requires repository Settings → Pages → Build and deployment → Source = GitHub Actions. The workflow must succeed before the expected URL can be called live: https://kremityssytb.github.io/Sheriff--American-Life/
- Source/documentation checks only. No successful Pages deployment, real browser launch, WebGL runtime test, touch test, or device performance test has yet been confirmed.


### GitHub Pages deployment confirmation (2026-11-27)
- The browser-preview workflow run #8 completed successfully for commit de0e4a142792d6d3fbee67a1ce5a045938e93f7a. GitHub Actions reported the Configure GitHub Pages, upload, and Deploy steps successful.
- Published preview URL: https://kremityssytb.github.io/Sheriff--American-Life/
- The deployment result confirms the workflow completed; it does not confirm that the page has been opened or that Three.js/WebGL works on a real iPhone or iPad. Those device checks remain outstanding.


## iOS frame-rate default adjustment (2026-11-28)

- Commit updates `MobilePerformanceBootstrap` to default to 60 FPS instead of 120 FPS. This avoids requesting a refresh rate above the 60 Hz display capability of the primary iPhone 16e target and provides a conservative baseline across supported iPhones/iPads.
- The optional 120 FPS and Unlimited modes remain user-selectable; the iOS ProMotion Info.plist postprocessor remains in place for compatible devices. Actual sustained performance and refresh behavior still require device profiling.
- Static source/documentation update only. No Unity compile, cloud build, Xcode build, signing, installation, or runtime test was performed.


## Mobile MDT safe-area pass (2026-11-28)

- Commit `8894fcdd52c74f2243f4de9b2f53196e3fbd037a` adds a dedicated safe-area RectTransform to the runtime-generated MDT Canvas. The MDT window and floating MDT toggle are now parented under that area, with anchors updated from `Screen.safeArea` when device insets or orientation change.
- Updated `DESIGN/MOBILE_MDT_INTERFACE.md` to record the implementation. This complements the existing IMGUI player HUD safe-area pass.
- Static source/documentation edit only. Unity compilation, notch/home-indicator layout inspection, portrait/landscape touch testing, and real iPhone/iPad validation remain outstanding.


## Responsive deputy touch HUD pass (2026-11-28)

- Commit `e6db81187f39539590cc16654073db23000c4594` updates `CountyPlayerRuntimeController.OnGUI` to derive HUD scale from both safe-area width and height, so short landscape layouts are considered rather than scaling from width alone. The status label now uses the remaining width beside the top-right action stack.
- Movement/vehicle button rectangles retain a minimum 54 GUI-point width/height after scaling. Font sizes follow the responsive scale. This is a source-level hit-area rule, not a guarantee of identical physical-pixel size on every display.
- Commit `cca15f9183505691b698800c936882ed7575ede1` documents the responsive sizing and outstanding device-layout validation.
- Static source change only. No Unity compilation, Play Mode inspection, touch test, or iPhone/iPad runtime test has been performed. Remaining checks include smallest supported iPhone, large iPhone, iPad portrait/landscape, split-screen/resizing, and contextual HUD overlap/clipping.


## Contextual HUD collision-avoidance pass (2026-11-28)

- Commit `69fa626e2f0c6c48d1c2de75aa75d59048552ae1` changes the prisoner-transport prompt to use a responsive width derived from safe-area width and places it in the upper-left contextual column while a traffic stop is active. This separates it from the traffic-stop document/action controls in the upper-right column.
- Commit `a1809d034e736dd3c38a79e95b2f16510134a554` records the layout rule in `DESIGN/MOBILE_MDT_INTERFACE.md`.
- Static source/documentation update only. No Unity compile, Game view inspection, or device touch/layout test has been performed. Verify all contextual HUD combinations, narrow phones, iPad split view, and long names/booking identifiers before treating the layout as complete.


## Prisoner-transport HUD placement refinement (2026-11-28)

- Commit `6656ef8bc089498edf4f6552876b9972e721ca8f` replaces the transport panel's side-column layout with a compact center-bottom strip above the vehicle control row. The strip combines intake distance and prisoner name; the booking action appears only within intake range. Its lower edge is kept above the movement/throttle buttons by a scaled gap.
- Commit `e7cdabde439ac9e0d67730cbcb83001e00586ab6` documents the new placement in `DESIGN/MOBILE_MDT_INTERFACE.md`.
- This reduces known side-column collisions in the source layout but is not proof of full-screen fit. Short landscape safe areas, unusually long prisoner names, and all combinations of active traffic-stop controls still require Unity Game view and device validation. No compile or runtime test was performed.


## Gameplay HUD Canvas migration audit (2026-11-28)

- Re-inspected current `CountyPlayerRuntimeController.cs` (blob `a6abbb9057279e909f5c0e9eb493069cd5a6a128`) and `MobileMdtScreen.cs` (blob `d416107ad1c924f75b793d6a83d70495c3e56e28`). The MDT is already a runtime-generated Screen Space Overlay Canvas with CanvasScaler, safe-area root, and InputSystemUIInputModule. The gameplay HUD remains IMGUI in `CountyPlayerRuntimeController.OnGUI`.
- Recorded a phased migration plan in `DESIGN/MOBILE_MDT_INTERFACE.md`, commit `cdc08108da687f519ca6457acf62e7f590989e48`. Order: (1) held touch movement/vehicle controls, (2) top-level duty/vehicle/camera/settings actions, (3) civilian/traffic-stop/transport contextual panels, (4) settings modal.
- Key safety requirement: held inputs must release on pointer-up, pointer-exit, focus loss, HUD disable, and vehicle-mode changes; movement/sprint and steering/throttle must support simultaneous touches. Canvas controls should forward to existing gameplay state rather than reimplement gameplay rules.
- This was a source audit and documentation-only step. No Canvas gameplay controls were implemented, no IMGUI controls were removed, and no Unity compile, Game view, or device test was performed. Next implementation step is the touch-control adapter, with duplicate IMGUI movement/vehicle controls removed in the same change.


## Gameplay HUD held-touch control implementation (2026-11-28)

- Commit `8050bd5259dbd6d54ac4b7140ff9f06dd20a9e8e` adds `Assets/Scripts/Systems/MobileTouchControls.cs`, a runtime-generated Screen Space Overlay Canvas for held walking/sprint and vehicle steering/throttle/brake controls.
- Commit `eec81c7d6e7c83780b0723f6d6759bd25f914dba` wires the adapter into `CountyPlayerRuntimeController`, maps independent held states to the existing `ThirdPersonWalker` and `PatrolVehicleController` inputs, and removes the old IMGUI movement/vehicle RepeatButtons to prevent duplicate controls.
- Follow-up commits `2d35f3d1122e8fde33de8a5d871f164e67917974`, `f3f1470189980b6db52542bcc0dea009a631412f`, `d8ffc22232cb349b79b09067078f7444684d11cb`, and `08abe057d3efdc67da7bd5f176833a5ac2d190b7` refine visibility lifecycle, disable behavior, use a top-level pointer handler component, and correct its runtime collection type.
- Held controls release on pointer-up, pointer-exit, button disable, app focus loss, application pause, vehicle-mode changes, settings-modal opening, and player-controller disable. Independent buttons allow simultaneous directional movement plus sprint and steering plus gas/brake.
- The touch Canvas uses a safe-area root and sorting order 40, below the MDT Canvas at sorting order 50. Existing duty/vehicle/camera/settings action buttons and civilian/traffic-stop/transport panels remain IMGUI; those are later migration phases.
- Static source checks performed: balanced braces in the new touch-control source and player controller; no remaining `GUI.RepeatButton` movement/vehicle controls; adapter callback and release paths present. These checks do not prove compilation or runtime behavior.
- No Unity compile, Play Mode test, device multi-touch test, visual layout inspection, cloud build, Xcode export, signing, or IPA installation has been performed. The implementation must be validated before being treated as working on iPhone/iPad.


## Gameplay HUD primary action migration (2026-11-28)

- Commit `b82f911aa0fc747f2ca6238a3c82f51445407a25` adds Canvas status text and duty, enter/exit vehicle, camera, and Settings action buttons to `MobileTouchControls`.
- Commit `513ac83c35f7fa2789e46a1f07b9cb9915fa622a` wires those actions to the existing `CountyPlayerRuntimeController` methods and removes their duplicate IMGUI status/action controls. Duty and vehicle labels are refreshed from current controller state.
- Commits `200a6a7aae7097943baf06b057431b26f549322e` and `2df6eb29c90e54e34337ea1a68a25c25f5230866` adjust the brake/settings touch hit areas and remove obsolete IMGUI layout variables.
- The first Canvas migration phases now cover held foot/vehicle controls and top-level status/actions. Civilian interactions, traffic-stop panels, prisoner transport, and the Settings modal remain IMGUI.
- Static source checks confirm balanced braces, correct touch-button collection types, held pointer lifecycle handlers, safe-area logic, controller event wiring, primary action dispatch, no old movement RepeatButtons, and no old top-level IMGUI action buttons. These are text-level checks only.
- Unity compile/runtime, actual multi-touch, visual layout, MDT overlap, portrait/landscape, iPad split view, cloud build, signing, and install remain unverified.


## Gameplay HUD civilian interaction Canvas migration (2026-11-28)

- Commit `bd7379dfd284ff4e15ad131a36608be0bba0b8b1` adds a contextual civilian panel to `MobileTouchControls`, including the nearby civilian name and eight interaction actions.
- Commit `3841c336b1ff6af37247c4c2a021b41a247a7691` wires the Canvas actions to the existing `OfficerInteractionController` methods and removes the duplicate civilian IMGUI label/buttons.
- Commit `afff9b8fa023319a63d1780afd89da9cb24dabfa` guards the per-frame contextual panel update when the touch-control component is unavailable.
- The panel visibility follows the existing focused-civilian state, is hidden in vehicle mode, and is hidden whenever the gameplay Canvas is disabled for the Settings modal. It uses safe-area-relative anchors and remains separate from the top-level action stack and foot movement buttons.
- `DESIGN/MOBILE_MDT_INTERFACE.md` records Phase 3a. Traffic-stop documents/decisions, prisoner transport, and Settings remain IMGUI; they are not migrated yet.
- Source-level checks only. Unity compilation, runtime UI/event routing, touch behavior, panel readability, and layout on portrait/landscape iPhone and iPad remain unverified.


## Gameplay HUD traffic-stop Canvas migration (2026-11-28)

- Commit `d27b1a967909d8038b25de03a7bd41c446d4f482` adds the traffic-stop panel and contextual Canvas action buttons to `MobileTouchControls`.
- Commit `19c93a753fbe3924f80a0372f15d501c309da0b8` refines the panel safe-area placement and dynamically lays out only the currently available actions.
- Commit `8565aa1b24d45949031568667eae1442005d7903` connects traffic-panel actions to existing controller methods and removes the duplicate traffic-stop IMGUI panel.
- Commit `4802bc347c46537b6c8a2a922891379bd0b98f1d` corrects line-break escaping in driver detail text.
- Commit `05dbf994d171b9eadf20fcc3038cbd3d41880604` moves End/Cancel Stop to the final position in the contextual action list.
- The Canvas shows the active stop status, driver name, plate, behavior disposition/response, available document checks, warning/citation choices, and stop termination. Pull Over appears for an eligible nearby traffic vehicle while on duty.
- The existing traffic-stop methods remain authoritative for driver responses, document checks, report logging, citations, driver history, and lightbar behavior. The old `DrawTrafficStopHud` IMGUI method and its call were removed.
- `DESIGN/MOBILE_MDT_INTERFACE.md` records Phase 3b. Civilian interactions and traffic stops are now Canvas panels; prisoner transport and the Settings modal remain IMGUI.
- Static checks confirm all nine UI action IDs exist and dispatch, the old traffic-stop IMGUI method/call are absent, and braces balance. No Unity compile, Play Mode, visual inspection, device touch test, cloud build, signing, or IPA installation has been performed.


## Gameplay HUD prisoner transport Canvas migration (2026-11-28)

- Commit `eeaaffff9011a5b43e24b3c4d6e447e7e30125cc` adds the Canvas prisoner transport panel, prisoner detail text, and BOOK INTAKE button.
- Commit `e7ded2940418f1fe99b4c71a646e4a53f5733216` connects the panel to the existing pending booking state, adds a fresh booking lookup for the button callback, and removes the old IMGUI transport strip.
- The panel appears only when the deputy is on duty and in the patrol vehicle with an escorted prisoner whose booking remains AwaitingTransport. It shows prisoner name, intake distance, and booking-range status; BOOK INTAKE appears only within 18 m.
- The action reuses `CompletePrisonerTransport`, which revalidates duty, vehicle, escort/booking identity, and intake distance before marking the booking Booked, restoring the civilian, recording the jail-intake report, and stopping the vehicle.
- Commit `87af666329205c73f15eae4a866c7b3e9b7e038f` documents Phase 3c in `DESIGN/MOBILE_MDT_INTERFACE.md`.
- Commit `69b173b1d458f7e64b09dd6b4e252c5b71d0370c` removes the obsolete `DrawPrisonerTransportHud` call and sizing helper after the method removal; the IMGUI transport path is fully disconnected.
- Civilian interaction, traffic-stop, and prisoner transport interfaces are now Canvas-based. Settings modal remains IMGUI. Static source inspection only; Unity compile, Play Mode, touch testing, visual layout, cloud build, signing, and IPA installation remain unverified.


## Gameplay HUD Settings Canvas migration (2026-11-28)

- Commit `28a1ddcd6553f96a8bb9378e7754ed88538da157` adds the runtime Canvas Settings modal and controls.
- Commit `d84ebcfebbeb0815dbd3a5c39a8193207e8aa910` wires the UI to the existing `MobilePerformanceBootstrap` quality and frame-rate setters and live performance readouts, and removes the old Settings IMGUI drawing methods and controller `OnGUI` method.
- Commit `904ec6fbff6d5d3f2879e705b0c7992850f23d37` preserves each gameplay HUD element's prior active state while the modal is open, restores that state on close, and widens the modal for narrow screens.
- Commit `546b2013b66c44177fa8197b2817cda6e7ec4c2a` documents Phase 4 in `DESIGN/MOBILE_MDT_INTERFACE.md`.
- Commit `3c3680e74189b026e43b103d7a52bbf734f037d0` increases the modal's safe-area height and button anchor bands; commit `d227509b104de2172d5a34b3dd05a1e787b2b0ad` updates the responsive-layout notes.
- The Canvas exposes Performance/Balanced/High graphics presets and 30/60/120/Unlimited frame-rate modes. It displays the active settings and existing measured FPS/frame time. Existing PlayerPrefs persistence and rendering configuration remain in `MobilePerformanceBootstrap`.
- All four gameplay HUD areas—civilian interaction, traffic stop, prisoner transport, and Settings—are now Canvas-based. Settings opening releases held inputs and hides other HUD elements; closing restores their prior visibility state.
- Static source checks confirm all eight settings action IDs exist in the UI and controller, the settings context is state-driven, the old Settings IMGUI methods and `OnGUI` are absent, and braces balance. Unity compilation, Play Mode, touch testing, visual layout on portrait/landscape iPhone/iPad, cloud build, signing, and IPA installation remain unverified.


## Mobile HUD source-level layout audit (2026-11-28)

- Commit `5b440934db5c5018e0c4eb82937705af149b1915` fixes traffic-stop action row spacing, moves the prisoner transport panel clear of the lower movement/steering controls, and separates the Settings frame-rate and bottom readout/close rows.
- Commit `b06028083f9309b00713ed4856fd2e39d79521ba` enables TMP auto-sizing for top-level HUD action labels and deputy status text.
- Commit `82bf3d66604b2ef5e89829029322c9de01ad196d` documents the source-level audit in `DESIGN/MOBILE_MDT_INTERFACE.md`.
- Static checks confirm traffic action rows use the revised in-panel spacing, transport and Settings anchors use the revised regions, action/status auto-sizing is enabled, and `MobileTouchControls.cs` braces balance.
- This was a source/normalized-anchor audit only. No Unity Editor, device rendering, safe-area rotation, touch target, or runtime tests were available. Actual pixel sizing and any remaining overlaps must be validated in Unity on portrait/landscape iPhone and iPad layouts.


## Phase 6 — gameplay interaction lifecycle audit (2026-11-28)

- Audited civilian interaction, arrest booking, prisoner escort/transport, traffic stop, incident reports, citations, dispatch lifecycle, and MDT event subscriptions.
- Found and fixed a one-prisoner capacity bug: a second arrest could create an AwaitingTransport booking even though `HandleArrestCompleted` refused to start a second escort. `MobileTouchControls.SetCivilianContext` now disables ARREST while an escort is active, and `CountyPlayerRuntimeController.HandleHudAction` repeats the guard so the rule is enforced outside the UI too.
- The existing controller remains gameplay authority; the Canvas only reflects availability and forwards the action.
- Static review only. No Unity compile, Play Mode, arrest/transport simulation, or iPhone/iPad runtime validation was performed.


## Phase 7 — booking release lifecycle audit (2026-11-28)

- Fixed a custody-state mismatch: marking a booking Released in the MDT previously updated only the ledger; the in-world civilian remained Arrested and their routine agent remained disabled.
- Added `CivilianCharacter.ReleaseFromCustody()`. `CountyPlayerRuntimeController` now listens to `ArrestBookingBook.BookingsChanged`, finds the matching Released booking's civilian by identification number, resets legal state to Free, and re-enables the civilian routine. The event subscription is cleaned up on controller destruction.
- This remains a prototype-level identity link. Duplicate identification numbers and release of offline/not-loaded civilians are not resolved by this scene-local synchronization.
- Static source/documentation checks only; no Unity compilation or runtime release test was performed.


## Phase 8 — traffic driver-history identity audit (2026-11-28)

- Fixed a false-merge risk in `TrafficDriverHistoryBook.FindByLicenseOrPlate`: the previous OR-match could join a driver to an unrelated history when only one of license or plate matched despite the other identifier conflicting.
- Matching now checks normalized license first, then plate, and rejects conflicting secondary identifiers. A record missing the secondary identifier may still be completed by a matching encounter.
- This is a local prototype identity heuristic, not a real identity verification system. Static source inspection only; no Unity compile or runtime test.


## Phase 9 — dispatch lifecycle validation audit (2026-11-28)

- `DispatchCallManager.Accept` now rejects blank unit names and trims accepted names. `Resolve` rejects blank dispositions. `Cancel` rejects blank reasons. Existing status-transition checks and terminal-state protection remain in place.
- These guards prevent incomplete assignment/closure metadata in the session-only dispatch ledger. Static source review only; no Unity compile or runtime MDT workflow test.


## Phase 10 — cross-system data lifecycle and persistence audit (2026-11-28)

- Audited the source paths for civilian interactions, custody/booking, traffic citations and driver history, witness statements, incident reports, dispatch calls, and MDT subscriptions.
- Verified storage boundaries: `ArrestBookingBook`, `TrafficCitationBook`, and `TrafficDriverHistoryBook` persist local JSON under `Application.persistentDataPath`. `IncidentReportBook`, `WitnessStatementBook`, and `DispatchCallManager` are session-only/in-memory. The MDT presents these stores but does not persist their session-only records.
- Phase 6–9 fixes remain committed: prevent second arrest during an active escort; synchronize a released booking back to the matching in-scene civilian and re-enable their routine; avoid driver-history merges on conflicting identifiers; require nonblank dispatch assignment/closure details.
- Static source checks performed: inspected C# brace balance and verified the expected guard/subscription patterns in the current `main` sources. No Unity compilation, Play Mode, automated tests, device validation, cloud build, signing, or IPA installation was performed.
- Stop point reached: Phase 10. Do not begin Phase 11 until the user explicitly asks to continue.


## 60-phase roadmap and Phase 11 update (2026-11-28)

- The user expanded the project plan from 20 to 60 phases. The ordered plan is stored at `DESIGN/60_PHASE_DEVELOPMENT_ROADMAP.md`; Phases 1–10 are complete, and Phase 11 is the current active milestone. Continue in order and do not treat planned phases as implemented.
- Phase 11: `IncidentReportBook` now loads/saves a versioned local JSON ledger at `Application.persistentDataPath/incident-reports.json`. Report IDs use a persisted sequence, are reconciled against loaded records, and the ledger is capped at 1,000 newest records. Writes stage through a `.tmp` file before copying to the primary path. Errors are caught/logged; there is no cloud sync or automatic migration/recovery yet.
- Phase 11 source and documentation commits are recorded in Git history. No Unity compilation, Play Mode, JSON round-trip, iOS filesystem, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 12 — persist witness statements with versioned JSON and stable statement numbering. Fetch current source and blob SHAs before editing.


## Phase 12 — persistent witness statements (2026-11-28)

- `WitnessStatementBook` now loads/saves versioned local JSON at `Application.persistentDataPath/witness-statements.json`; statement IDs continue from the persisted sequence and are reconciled against loaded IDs. The ledger is capped at 2,000 newest statements, and confidence is clamped to 0–1 on insertion.
- Save writes stage through a `.tmp` file before copying to the primary path. Exceptions are caught/logged. There is no cloud sync, schema migration, or automatic corruption recovery.
- Commit recorded in Git history. No Unity compilation, Play Mode, JSON round-trip, iOS filesystem, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 13 — persist dispatch calls and restore/validate dispatch lifecycle state. Fetch current source and blob SHAs before editing.


## Phase 13 — persistent dispatch calls (2026-11-28)

- `DispatchCallManager` now loads/saves versioned local JSON at `Application.persistentDataPath/dispatch-calls.json`; call IDs continue from a persisted sequence, and the source-incident duplicate-prevention index is rebuilt after load. The ledger is capped at 1,000 calls.
- New calls and valid lifecycle changes persist: Available → Accepted → EnRoute → OnScene → Resolved, with cancellation retained for non-terminal calls. Resolve/cancel continue writing incident reports. No server CAD, multiplayer sync, schema migration, or automatic corruption recovery was added.
- Commit recorded in Git history. No Unity compilation, Play Mode, JSON round-trip, restart lifecycle, iOS filesystem, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 14 — introduce shared local-save infrastructure, migration policy, and corruption-recovery behavior. Before refactoring, inspect all three new ledgers and their callers for compatibility.


## Phase 14 — shared local save infrastructure (2026-11-28)

- Added `Assets/Scripts/Systems/LocalJsonSave.cs` with typed JSON load, temporary-file writes, filename validation, error logging, and timestamped preservation of parse-corrupt save files. The helper does not auto-repair data or migrate schemas.
- Refactored `IncidentReportBook`, `WitnessStatementBook`, and `DispatchCallManager` to use the shared helper. Existing schema versions, ID sequencing, caps, dispatch state transitions, and report/witness events remain in their owning ledgers.
- `ArrestBookingBook`, `TrafficCitationBook`, and `TrafficDriverHistoryBook` still use their previous local save implementations; migration remains outstanding.
- Commits recorded in Git history. No Unity compilation, Play Mode, JSON round-trip, corruption test, iOS filesystem, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 15 — audit and add cross-ledger case references linking dispatch, reports, witnesses, citations, and bookings without changing their authority or inventing legal workflow.


## Phase 15 — cross-system case references (2026-11-28)

- Added `caseId` to `IncidentReport`, `WitnessStatement`, `DispatchCall`, `TrafficCitation`, and `ArrestBookingRecord`. On load, reports/witnesses/dispatch calls backfill empty case IDs from their legacy incident reference fields without changing their existing save schema versions; new optional JSON fields remain backward-compatible with old payloads.
- Added `CaseFileIndex` and `CaseFileSnapshot`, a read-only aggregation layer over the five local ledgers. `CountyPlayerRuntimeController.Initialize` adds the index to the runtime world root when absent; the index discovers the ledgers on that object.
- Dispatch resolution and cancellation reports inherit the call case ID. Arrest and jail-intake reports inherit the booking case ID. Citation follow-up reports inherit the citation case ID. New citation and booking records receive stable default case IDs and both books expose `LinkToCase` methods that persist explicit reassignment.
- This is a prototype local grouping feature. It does not infer relationships from names/plates/IDs, merge separate cases automatically, create a central legal record, or sync to a server. Existing witness statements and world incidents group by their incident IDs; independently created booking/citation cases require explicit linking to join another case.
- Static source review: checked brace balance for CaseFileIndex and all five ledgers plus OfficerInteractionController; inspected changed call sites for case ID propagation. No Unity compilation, Play Mode, runtime component wiring, save compatibility/round-trip, iOS filesystem, or iPhone/iPad test was performed.
- Current next phase: Phase 16 — add case-level grouping and search in the MDT, using CaseFileIndex as the data source. Inspect current MobileMdtController/Screen architecture and preserve existing tabs/actions.


## Phase 16 — MDT case search and grouping (2026-11-28)

- `CaseFileIndex.GetKnownCaseIds(query)` returns sorted unique case IDs and filters case-insensitively. `FindCase` continues to aggregate all five record ledgers.
- `MobileMdtController` now exposes `SearchCaseIds`, `FindCase`, `GetSelectedCaseFile`, and uses the case index for selected-call witness/report lookups, falling back to legacy incident matching if no index is available. Its `Configure` signature adds an optional `CaseFileIndex` parameter and can discover the component in the scene.
- `MobileMdtScreen` adds a CASES tab with a TMP single-line search input, search button, result rows, counts by record type, and a grouped selected-case summary. The six existing tabs were compressed into seven equal-width top-row tabs; touch sizing and visual readability remain unverified.
- Static brace-balance checks passed for `MobileMdtScreen`, `MobileMdtController`, `CaseFileIndex`, `DispatchCallManager`, `TrafficCitationBook`, `ArrestBookingBook`, and `CountyPlayerRuntimeController`. This does not prove C# compilation or Unity UI behavior.
- No Unity compilation, Play Mode, TMP input interaction, case-search runtime test, portrait/landscape/iPad layout inspection, or iPhone/iPad device test has been performed.
- Current next phase: Phase 17 — add save-slot/profile metadata and a clean new-game flow. First inspect current save ownership and avoid overwriting a user's existing local ledgers.


## Phase 17 — save profiles and clean new game (2026-11-28)

- Added `SaveProfileManager` and static `SaveProfileContext`. The profile catalog is versioned JSON at the persistent-data root; active profile ID is stored in PlayerPrefs. IDs are restricted to letters, digits, hyphens, and underscores.
- `CreateNewGameProfile` adds an isolated metadata slot but does not activate it. `StartNewGame` creates a profile, switches active ID, and reloads the current scene only if it is in Build Settings. `SelectProfile` validates catalog membership and reloads the current build-settings scene after switching. This avoids active in-memory ledgers writing to a different slot after selection.
- `LocalJsonSave` writes to `Profiles/<activeProfileId>/<fileName>`. On the Default profile only, if no scoped save exists, it copies an existing legacy root-level file into the Default folder before reading; the original root file is retained. Other profiles never import Default/root legacy data.
- Migrated `ArrestBookingBook`, `TrafficCitationBook`, and `TrafficDriverHistoryBook` to `LocalJsonSave`; the incident, witness, and dispatch books already used it. All six persistent gameplay ledgers are now profile-scoped.
- Invalid profile catalog content is copied to a timestamped `.invalid-*` backup before the default catalog is recreated. No profile deletion/wipe API exists. The manager is added to the runtime world root. A visible front-end profile menu remains future work.
- Static brace checks passed for the profile manager, helper, six ledgers, and runtime controller. No Unity compilation, profile switching, scene reload, legacy migration, JSON round-trip, iOS filesystem, or device test has been performed.
- Current next phase: Phase 18 — add save diagnostics and user-facing recovery messaging. Inspect existing settings/MDT surfaces and avoid exposing raw filesystem paths or personal device data.


## Phase 18 — save diagnostics and recovery messaging (2026-11-28)

- Added `LocalSaveDiagnostics` with session counters for successful loads, missing ledgers, successful writes, migrated files, and failed operations. Its Settings-facing summary reports state, counts, and active profile ID; it does not reveal device filesystem paths.
- `LocalJsonSave` records load/write/migration results. Corrupt JSON is preserved through the existing `.invalid-*` backup behavior; unsupported schema versions now use `PreserveUnsupportedVersion` to copy the current save to a timestamped `.unsupported-*` backup before the ledger proceeds with an empty in-memory collection. Migration and write failures increment diagnostics.
- `MobileTouchControls` adds a compact save-status label to Settings. `CountyPlayerRuntimeController` passes the current diagnostics summary and, when present, a short issue description. A failed-operation state warns the player to keep app data and not clear it.
- Diagnostics are in-memory for the current session only. They do not repair a save, guarantee that backup copying succeeded, or provide cloud backup/restore.
- Static brace checks passed for `LocalJsonSave`, `LocalSaveDiagnostics`, `SaveProfileManager`, the six persistent ledgers, `MobileTouchControls`, and `CountyPlayerRuntimeController`. No Unity compilation, Settings rendering, save-failure injection, backup restore test, iOS filesystem test, or iPhone/iPad runtime test was performed.
- Current next phase: Phase 19 — bounded retention, export-safe fictional record snapshots, and storage limits. Ensure exports exclude real-world personal/device identifiers and do not expose raw save paths.


## Phase 19 — retention and privacy-safe exports (2026-11-28)

- Added `MaximumCitations = 2000`; oldest citations are removed on insertion and older oversized saves are trimmed on load. Existing caps: IncidentReportBook 1,000; WitnessStatementBook 2,000; DispatchCallManager 1,000; ArrestBookingBook 500; TrafficDriverHistoryBook 500 records and 20 events per driver. SaveProfileManager caps the catalog at 10 profiles and does not delete old slots.
- Added `FictionalRecordExportService.BuildJson` and `MobileMdtController.BuildPrivacySafeExport`. The export DTO is deliberately allow-listed: record type, internal record ID, SHA-256-derived case grouping key, status/category label, timestamp, and citation amount. It excludes names, free text, license/plate/identification values, precise world positions, and file paths.
- The export API returns JSON in memory only. No share sheet, export file picker, email, or cloud transfer has been built.
- Static brace checks passed for export service, citation retention, profile manager, and MDT controller. No Unity compilation, large-save retention test, JSON export parse/round-trip, privacy review on device, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 20 — audit all gameplay records for restart consistency, duplicate IDs, and profile isolation. Include cross-ledger and legacy-migration checks before declaring the first 20 phases complete.


## Phase 20 — first save integrity audit (2026-11-28)

- Added `SaveIntegrityAudit.Run` to inspect report, witness, dispatch, citation, and booking ledgers for duplicate IDs, missing IDs, and missing case references. It also validates the active profile ID and checks that the resolved active profile directory remains within `Application.persistentDataPath/Profiles/`.
- Audit result is invoked by `CountyPlayerRuntimeController.Initialize` after the profile manager and ledgers are discovered. `LocalSaveDiagnostics.RecordAudit` includes the summary in Settings and flags duplicate/missing IDs or profile scope failures as CHECK REQUIRED.
- Audit is read-only. Missing case references are reported as a coverage warning; they do not fail the audit. Duplicate/missing record IDs and invalid profile scope fail it.
- Static source checks performed: brace balance verified for `SaveIntegrityAudit`, `LocalSaveDiagnostics`, `LocalJsonSave`, `SaveProfileManager`, export service, MDT, runtime controller, and six persistent ledgers. No Unity compilation, automated test execution, Play Mode, process restart, profile-switch, migration/restore, or iPhone/iPad test has been performed.
- Phases 1–20 are recorded as complete source-level milestones; the roadmap's first major data-integrity milestone is reached, but runtime validation remains outstanding.
- Current next phase: Phase 21 — connect duty state to dispatch availability and duty-only interactions. Inspect dispatch and duty-state code before changing status rules.


## Phase 21 — duty state and dispatch availability (2026-11-28)

- `DispatchCallManager.ConfigureDutyState` stores the runtime `CountyDutyState`; `Accept`, `MarkEnRoute`, `MarkOnScene`, `Resolve`, and `Cancel` reject while off duty. Call creation from world incidents remains enabled so calls can accumulate for the next shift.
- `CountyPlayerRuntimeController.Initialize` configures the dispatch manager with its duty state. The `duty` HUD action refuses to switch off duty while there is an active traffic stop, an escorted prisoner, or an Accepted/EnRoute/OnScene dispatch call assigned to `OCALA-1`. `BeginTrafficStop` independently requires on-duty state.
- `DispatchCallManager.CanOperateDispatch` is exposed through `MobileMdtController`; `MobileMdtScreen` shows ON DUTY/OFF DUTY. Manager-level guards remain authoritative even if a UI action is invoked directly.
- Existing `OfficerInteractionController.RequireOnDuty` gates identification, warnings, citations, detain, arrest, and release. Greeting/questions remain off-duty community interactions. Prisoner transport already independently checks duty.
- Static brace checks passed for `DispatchCallManager`, `CountyPlayerRuntimeController`, `MobileMdtController`, `MobileMdtScreen`, and `CountyDutyState`. No Unity compile, Play Mode, event workflow, duty-toggle regression, or iPhone/iPad test has been performed.
- Current next phase: Phase 22 — add department selection foundations, beginning with Marion County Sheriff. Preserve the current single-department playable setup and avoid claiming multi-agency gameplay.


## Phase 22 — department selection foundation (2026-11-28)

- Added `DepartmentProfile` and `DepartmentSelectionManager`. Profile metadata includes department ID, display name, jurisdiction, default unit callsign, radio channel, and `isPlayable`.
- Only `MARION_COUNTY_SHERIFF` / Marion County Sheriff's Office is currently playable. `SelectDepartment` rejects any ID not present and marked playable. Selection persists per active save profile using a profile-keyed PlayerPrefs preference.
- `CountyPlayerRuntimeController.Initialize` ensures the manager exists. Traffic citation officer-unit metadata and active-dispatch duty checks use `CurrentUnitCallsign`. `MobileMdtScreen` discovers the manager, displays the current callsign, and subscribes to `DepartmentChanged` for refresh.
- No Ocala PD, FHP, fire/rescue department gameplay, agency-specific missions, or multi-department progression is implemented.
- Static brace checks passed for `DepartmentSelectionManager`, `CountyPlayerRuntimeController`, `MobileMdtScreen`, and `DispatchCallManager`. No Unity compilation, profile persistence test, department event runtime test, or iPhone/iPad test has been performed.
- Current next phase: Phase 23 — add rank and XP career progression data models, keeping progression profile-scoped and separate from legal/case records.


## Phase 23 — deputy career progression model (2026-11-28)

- Added `DeputyCareerBook` and serializable `DeputyCareerProfile`/`CareerExperienceEntry`. Data is stored via `LocalJsonSave` in `deputy-career.json` within the active save profile.
- Model includes XP (0–1,000,000), completed shifts, career start timestamp, department ID, and up to 200 recent XP entries. Rank thresholds: Deputy Trainee 0; Deputy I 100; Deputy II 300; Corporal 600; Sergeant 1,000; Lieutenant 1,600. `ExperienceToNextRank` returns 0 at top rank.
- `AwardExperience` requires positive XP, nonblank reason/source ID, rejects duplicate source IDs in retained recent history, clamps total XP, persists, and emits career/rank events. Because history is capped at 200, duplicate protection is limited to that retained window, not permanent.
- `RecordCompletedShift` and `SetDepartment` persist profile changes. The book is registered on the runtime world root and subscribes to department changes. No gameplay action currently grants XP; future shift milestones will call the API.
- Static source checks only. No Unity compilation, JSON round-trip, XP threshold/duplicate test, runtime component wiring, or iPhone/iPad test has been performed.
- Current next phase: Phase 24 — add shift start/end, patrol assignment, and shift summary. Use a unique shift ID to prevent repeated rewards on duplicate end events.


## Phase 24 — patrol shifts and shift summaries (2026-11-28)

- Added `PatrolShiftBook` with profile-scoped `patrol-shifts.json`, unique `SHIFT-######` IDs, active shift restoration, recent completed shifts capped at 100, department/unit callsign, patrol assignment, timestamps, baseline record counts, and computed summary metrics.
- Runtime creates the book on the world root. On initialization it starts/resumes a shift for the selected department's unit callsign; if a conflicting active shift cannot be resumed, it disables duty. Duty toggle ends the active shift before switching off, and starts/resumes a shift before switching on. Existing `HasOutstandingDutyWork` prevents off-duty transition during active stop, escort, or assigned dispatch call.
- `EndShift` independently rejects if the assigned unit has Accepted/EnRoute/OnScene dispatch calls. Summary metrics are scoped to the assigned unit for resolved calls and use ledger count deltas for reports, citations, and bookings.
- Shift completion awards 50 base XP + 10 per resolved call, clamped to 200. `DeputyCareerBook.RecordCompletedShift(shiftId)` persists unique completed shift IDs (cap 500); `AwardExperience` uses shift ID as source, and the shift book reads an existing award amount if the source is already recorded.
- `MobileMdtController` exposes active/recent shifts, career profile/rank, and assignment editing. The MDT DETAILS view shows career XP/rank, completed shift count, active shift ID/unit/assignment/start time, or last shift summary. No dedicated patrol-zone picker, unit roster, or full shift dashboard exists yet.
- Static brace checks passed for `DeputyCareerBook`, `PatrolShiftBook`, `MobileMdtController`, `MobileMdtScreen`, and `CountyPlayerRuntimeController`. No Unity compilation, shift restart/resume test, duty transition simulation, dispatch guard test, XP idempotency test, metric accuracy test, or iPhone/iPad runtime test has been performed.
- Current next phase: Phase 25 — equipment inventory and duty-belt loadout data. Keep equipment data separate from actual weapon/gear asset implementation and ensure duty gating is enforced by gameplay controllers.


## Phase 25 — equipment inventory and duty-belt loadout (2026-11-28)

- Added `DeputyEquipmentBook` with profile-scoped `deputy-equipment.json`. Catalog slots: Radio, Flashlight, Restraints, Medical, BodyCamera, ProtectiveVest. The default loadout owns/equips one standard item per slot.
- `SetEquipped` validates catalog item, slot compatibility, and ownership; it rejects changes while `CountyDutyState.IsOnDuty`. `RemoveItem` is also off-duty-only. `GrantItem` validates catalog membership and rejects duplicates.
- Runtime world root creates the book and configures it with the active duty state. `MobileMdtController` exposes equipment profile, display-name lookup, and `SetEquipmentLoadout`; MDT DETAILS displays the equipped items and clarifies that they are metadata only.
- No 3D gear prefabs, visual attachment points, item gameplay effects, weapon handling, equipment animations, locker interaction, or loadout selection UI were added.
- Static brace checks passed for equipment book, runtime controller, MDT controller/screen. No Unity compilation, JSON round-trip, duty gating runtime test, visual inspection, or iPhone/iPad test has been performed.
- Current next phase: Phase 26 — uniform selection and role-appropriate appearance slots. Keep appearance metadata separate from production character models and do not claim actual uniform assets are integrated.


## Phase 26 — uniform and appearance selection metadata (2026-11-28)

- Added `DeputyAppearanceBook` with profile-scoped `deputy-appearance.json`; slots: Uniform, Shirt, Trousers, Boots, Headwear, Badge. `DeputyRole` includes PatrolDeputy/Supervisor/Detective, but only PatrolDeputy is currently allowed in `SetRole` and has catalog entries.
- Appearance options are validated for catalog availability, selected department, role, and slot. `SetAppearance` and `SetRole` are off-duty-only. Department changes reset appearance to defaults and persist the new department association.
- Runtime world root creates the appearance book and configures duty state. `MobileMdtController` exposes profile, selected appearance names, and a setter; MDT DETAILS displays role, department, and selected appearance names.
- These are metadata only. No clothing meshes, character model swaps, materials, badge attachment, uniform animations, or visual appearance application are implemented.
- Static brace checks passed for `DeputyAppearanceBook`, `DeputyEquipmentBook`, runtime controller, MDT controller/screen. No Unity compile, save round-trip, duty-gating, department-change runtime test, or iPhone/iPad visual test has been performed.
- Current next phase: Phase 27 — add radio channel and basic radio event model. Keep radio events local and avoid implying voice chat or multiplayer dispatch.


## Phase 27 — radio channel and event model (2026-11-28)

- Added `RadioEventBook` with profile-scoped `radio-events.json`, `RAD-######` IDs, a 200-entry cap, event type, unit callsign, channel, related call ID, timestamp, and message capped at 160 characters. Events require on-duty state to transmit.
- Added MARION-PRIMARY and MARION-TAC channels, persisted active channel, validation against the available channel list, and MDT channel controls. Current department primary channel remains the default.
- `DispatchCallManager` can be configured with `RadioEventBook`; status transitions (Accepted, EnRoute, OnScene) and terminal actions (Resolved, Cancelled) create local text radio updates. `MobileMdtController` exposes channel/event APIs; MDT DETAILS shows the current channel and last five events.
- `CountyPlayerRuntimeController` registers/configures the radio book with current duty and department state. No voice audio, push-to-talk, network transmission, multiplayer, or server CAD integration exists.
- Static brace checks passed for `RadioEventBook`, `DispatchCallManager`, `MobileMdtController`, `MobileMdtScreen`, and runtime controller. No Unity compilation, save round-trip, channel switching, event ordering, duty gating runtime test, or iPhone/iPad test has been performed.
- Current next phase: Phase 28 — add backup request and responding-unit state. Keep it single-player/local and distinguish a requested unit from a confirmed/responding unit.


## Phase 28 — backup requests and responding-unit state (2026-11-28)

- Added `BackupRequestBook` with profile-scoped `backup-requests.json`, `BACKUP-######` IDs, 100-record cap, requesting unit, responding unit, reason, world position, status, timestamps, and cancellation reason.
- Lifecycle: Requested → Acknowledged → EnRoute → OnScene → Cleared. Cancellation is allowed only before OnScene. Request requires on-duty state and rejects a second active request from the same requesting unit. Acknowledgement requires a nonblank responding unit different from requester.
- Each transition persists and writes a local radio event. MDT exposes request/acknowledge/en-route/on-scene/clear/cancel methods and displays the latest five backup request states.
- Runtime creates/configures the book with duty, department, and radio systems. Active backup requests (including OnScene until cleared) block off-duty transition; `PatrolShiftBook.EndShift` also rejects while a backup request is active.
- This is a local workflow model only. It does not spawn AI deputies, simulate response travel, or dispatch networked units. Responding unit state is manually supplied through API.
- Static brace checks passed for `BackupRequestBook`, `PatrolShiftBook`, `MobileMdtController`, `MobileMdtScreen`, and runtime controller. No Unity compilation, persistence round-trip, transition regression, duty/shift guard runtime test, or iPhone/iPad test has been performed.
- Current next phase: Phase 29 — patrol zones and beat assignment. Start with authored local zone metadata and assign a shift to a known zone; do not claim geographic GIS coverage.


## Phase 29 — patrol zones and beat assignment (2026-11-28)

- Added `PatrolZoneManager` with authored IDs: `OCALA_CENTRAL` playable; `OCALA_NORTH`, `OCALA_SOUTH`, and `BELLEVIEW` planned/unavailable. Metadata includes display name and descriptive scope only; no coordinates or GIS geometry are defined.
- `PatrolShiftRecord` now stores `patrolZoneId` separately from `patrolAssignment` display label. `StartShift` defaults to `OCALA_CENTRAL` and rejects unavailable zone IDs when the manager is configured. `SetPatrolAssignment` validates/selects a playable zone. Legacy active shifts with blank zone ID attempt a display-name match, then fall back to `OCALA_CENTRAL`.
- Runtime creates the zone manager before the shift book and configures it. `MobileMdtController` exposes zone metadata and validates assignment IDs; MDT DETAILS displays playable/planned zones and an assignment button for playable zones.
- No GIS boundaries, GPS coverage, road graph, routing, or zone-enforced gameplay systems are implemented.
- Static brace checks passed for `PatrolZoneManager`, `PatrolShiftBook`, `MobileMdtController`, `MobileMdtScreen`, and runtime controller. No Unity compilation, legacy shift migration, assignment runtime, MDT layout, or iPhone/iPad test has been performed.
- Current next phase: Phase 30 — complete one repeatable deputy shift loop with persisted career results. Audit duty start, patrol assignment, dispatch, traffic/custody tasks, shift close, XP, and restart continuity end-to-end.


## Phase 30 — repeatable deputy shift loop (2026-11-28)

- `PatrolShiftBook` now accepts `ConfigureDutyBlocker(Func<bool>)`; runtime supplies `HasOutstandingDutyWork`, covering active traffic stop, escorted prisoner, assigned dispatch call, and active backup request. `EndShift` checks this callback itself, in addition to dispatch/backup guards, so direct API calls cannot bypass the runtime blocker.
- Shift start, beat assignment changes, and shift end produce local radio unit-status events. Shift summaries include reports, citations, bookings, backup requests, unit-resolved calls, and XP. Assignment is validated against `PatrolZoneManager` and stored as zone ID plus display label.
- `MobileMdtScreen` now includes backup request actions for selected dispatch calls: create request, simulate OCALA-2 acknowledgement, mark en route, on scene, cleared, or cancel before arrival. This is local simulated responder state; no AI deputy, route movement, or network dispatch exists.
- `SaveIntegrityAudit.Run` accepts career, shift, backup, radio, and patrol-zone managers. It checks duplicate/missing shift/career/backup/radio IDs, active shift unit/zone fields, active zone availability, profile storage scope, and original ledger case references. `LocalSaveDiagnostics` flags audit failures.
- Career shift completion uses persisted shift IDs for idempotent completed-shift counts and XP source IDs. Shift XP: 50 base + 10 per resolved call, max 200; current source API remains local prototype progression.
- Static source review: brace balance verified for shift, career, backup, radio, patrol-zone, audit, MDT, and runtime files. No Unity compile, Play Mode, end-to-end deputy shift simulation, restart/resume, XP duplicate-award, backup transition, or iPhone/iPad test has been performed.
- Phases 1–30 are recorded complete at source level. Current next phase: Phase 31 — add interaction points for one usable convenience store. Keep the first business interaction local, small, and mobile-friendly; do not introduce real-money purchases.


## Phase 31 — first usable convenience store interaction (2026-11-28)

- In `CountyWorldBootstrap`, replaced the single solid Gas Station block with an `Ocala Quick Stop` greybox built from floor, back/side/front wall segments, roof, window, sign, shelves, and counter. The front wall leaves a 10-unit entrance opening; the store interaction root is at world position (55, 0, 120).
- Added `ConvenienceStoreInteraction` with store ID/name, configurable XZ interaction radius (19), range validation, and open/close event state.
- `CountyPlayerRuntimeController` discovers the child store, refreshes proximity each frame, shows the store action only on foot and in range, toggles the store, and closes it when leaving range or opening Settings.
- `MobileTouchControls` adds ENTER STORE/CLOSE STORE action and centered store panel with close button. Text explicitly says purchases/checkout are coming in Phase 32. No transaction/currency or product stock system exists yet.
- Static checks: balanced braces and no escaped newline tokens outside string literals in `ConvenienceStoreInteraction`, `CountyWorldBootstrap`, `CountyPlayerRuntimeController`, and `MobileTouchControls`. No Unity compile, Play Mode, collider/entrance validation, iPhone/iPad layout, or runtime device test has been performed.
- Current next phase: Phase 32 — add a fictional in-game currency and store purchase transaction model. Keep transactions local/profile-scoped and ensure no real-money payment integration.


## Phase 32 — fictional currency and convenience-store checkout (2026-11-28)

- Added `StoreEconomyBook` with profile-scoped `store-economy.json`, starting wallet balance 250 County Credits, four catalog items, inventory, and recent transaction list capped at 200.
- Catalog: bottled_water 2 CC; snack_pack 3 CC; first_aid_kit 25 CC; flashlight_batteries 5 CC. UI purchase buttons buy quantity 1. API accepts quantities 1–10 and caps each item stack at 999. No method accepts real payment data or calls external payment services.
- `Purchase` requires store open and player within the store interaction radius. It validates product/quantity/funds, mutates balance/inventory, records transaction ID and balance-after, then persists. If save fails, in-memory wallet/inventory/transaction sequence is rolled back and result reports no charge retained.
- Runtime adds the economy book; mobile store panel displays County Credits, inventory summary, and purchase buttons. Items are inventory metadata only; no consumable/equipment gameplay effects yet.
- `SaveIntegrityAudit.Run` now validates wallet nonnegative balance, inventory catalog membership/positive quantity, transaction ID uniqueness, positive quantity/nonnegative price/balance, and overflow-safe total arithmetic. Runtime passes store economy into startup audit; diagnostics flag invalid store data.
- Static brace and escaped-newline checks passed for `StoreEconomyBook`, `MobileTouchControls`, `CountyPlayerRuntimeController`, `SaveIntegrityAudit`, and `CountyWorldBootstrap`. No Unity compile, save round-trip, purchase success/failure, save rollback injection, store range, mobile panel, or iPhone/iPad test has been performed.
- Current next phase: Phase 33 — add one enterable residential interior and a simple home interaction loop. Use the same mobile proximity/action pattern; keep ownership/privacy data fictional and profile-scoped.


## Phase 33 — enterable residential starter home (2026-11-28)

- Added `Assets/Scripts/Systems/ResidentialHomeInteraction.cs`. `TryToggle` validates the exterior interaction radius, switches `IsInside`, and returns either the interior spawn point or exterior return point. This state is runtime-only and is not persisted.
- `CountyWorldBootstrap` builds the exterior starter home around (-170, 0, 100) and a separate interior around (340, 0, 340). The room includes floor, wall segments with an entrance gap, ceiling, sofa, table, kitchen counter, and bed placeholders. These are primitive greybox pieces generated with the existing `Make` helper.
- `CountyPlayerRuntimeController` discovers the home, refreshes availability, handles the `home` HUD action, closes the store before teleporting, and offsets the destination upward for the CharacterController. It blocks entry while in a vehicle or Settings. `MobileTouchControls` shows ENTER HOME only when in range and EXIT HOME while inside.
- The home is one local single-player property. No ownership/rent economy, persisted residence, spawn point selection, sleep/time skip, wardrobe, storage, NPC household, burglary, furnishing, or customization system exists. No scene streaming is involved.
- Static checks passed: brace balances are zero with no negative nesting in all four changed C# files; expected home interaction, bootstrap geometry, HUD action, and runtime wiring references are present; no accidental escaped-newline token found. No Unity compilation, Play Mode, teleport/collision, interior geometry, mobile HUD layout, or iPhone/iPad test has been performed.
- Current next phase: Phase 34 — add home utility interactions (sleep/rest and time advance) with explicit time-control bounds and save-safe behavior. Do not add health restoration or persistent player needs unless separately implemented and tested.


## Phase 34 — home rest and bounded time advance (2026-11-28)

- `WorldClockSystem.AdvanceHours(float hours)` rejects values <= 0 or > 12 and otherwise calls `SetTime(CurrentHour + hours)`, preserving the existing lighting refresh behavior. This API is intentionally bounded.
- `MobileTouchControls` adds a REST 8 HOURS action. `SetRestContext` controls visibility independently of the home enter/exit action.
- `CountyPlayerRuntimeController.RefreshHomeFocus` enables rest only while the deputy is inside the home, off duty, and `PatrolShiftBook.ActiveShift` is null. The `rest` action repeats these checks before calling `AdvanceHours(8f)`, so direct HUD invocation cannot bypass them.
- Rest advances only world time and writes a debug log with the resulting time label. It does not restore player health/energy/needs, skip NPC schedules, persist time, or trigger a saved-game checkpoint. Time remains runtime-only and resets from `WorldClockSystem.startHour` on world creation.
- Static checks passed: brace balances are zero with no negative nesting in clock, touch UI, and player controller sources; expected `AdvanceHours`, rest button, visibility gate, and runtime guard references are present. No Unity compilation, Play Mode, lighting update, rest workflow, duty/shift guard, or iPhone/iPad test has been performed.
- Current next phase: Phase 35 — add a basic home storage container with validated item IDs and bounded stack quantities, using the existing store inventory catalog as the only allowed item source until a broader item catalog exists.


## Phase 35 — profile-backed home storage (2026-11-28)

- Extended `StoreEconomyBook.SaveData` with `homeStorage` while retaining schema version 1. Older version-1 files where the new field is absent load with an empty home-storage list. Pocket inventory and home storage are persisted together in `store-economy.json` under the active save profile.
- `DepositToHomeStorage` and `WithdrawFromHomeStorage` route through `TransferItem`. Transfers validate product catalog membership, quantity 1–10, available source count, and destination stack <=999. Both lists are changed, then one `Save()` is attempted; if it fails, both in-memory quantities are restored. `EconomyChanged` fires only after successful persistence.
- `MobileTouchControls` adds a STORAGE action visible only inside the home and a panel showing pocket/home totals for bottled water, snack pack, first-aid kit, and flashlight batteries. One tap moves one unit from pocket to home if pocket stock exists; otherwise it withdraws one unit from home. The panel includes Close and Exit Home controls.
- `CountyPlayerRuntimeController` gates storage actions on `ResidentialHomeInteraction.IsInside`, closes the panel when leaving or opening Settings, and updates quantities/status each frame. `SaveIntegrityAudit` validates home-storage catalog IDs and positive quantities capped at 999.
- Scope remains intentionally narrow: one home, four store catalog items, no container capacity upgrades, furniture placement, multiple properties, item condition, consumption effects, or inventory equipment integration. The transfer API does not yet distinguish explicit deposit versus withdraw UI; direction is inferred from pocket inventory availability.
- Static checks passed: brace balances are zero with no negative nesting in economy, touch UI, player controller, and audit scripts; expected persistence, transfer, panel, and validation references are present. No Unity compilation, JSON round-trip, save-failure injection, UI interaction, or iPhone/iPad test has been performed.
- Current next phase: Phase 36 — add item-use actions for bottled water and snack packs with bounded effects and duplicate-tap protection. Keep item effects local and do not introduce health/medical treatment claims for the first-aid kit.


## Phase 36 — basic consumable use and needs values (2026-11-28)

- Extended `StoreEconomyBook.SaveData` with integer `hydration` and `satiety` values. New profiles initialize both to 75; loaded values are clamped to 0–100. Because the economy save schema remains version 1, legacy files missing these integer fields deserialize to the serializer's default value; no explicit migration/version bump is performed.
- `UseConsumable` currently supports only `bottled_water` (+25 hydration) and `snack_pack` (+20 satiety), each clamped at 100. It requires positive pocket inventory and rejects use when the matching need is already full. First-aid kits and batteries remain non-usable metadata items. Home storage items must be withdrawn to pocket inventory before use.
- Consumption removes one pocket item and updates the need value before a single save operation. If saving fails, the item quantity and both need values are restored in memory; `EconomyChanged` fires only after successful persistence.
- `MobileTouchControls` displays needs in the home inventory panel and adds USE WATER / USE SNACK actions. `CountyPlayerRuntimeController` only permits these actions while inside the home and displays a result message. `SaveIntegrityAudit` checks hydration and satiety ranges in addition to inventory/home-storage data.
- Needs are static values after initialization: no passive decay, movement penalties, stamina/health effects, sickness, medical treatment, automatic consumption, or sleep restoration is implemented.
- Static checks passed: brace balances are zero with no negative nesting in economy, touch UI, player controller, and audit sources; expected `UseConsumable`, save/rollback, UI action, and audit checks are present. No Unity compilation, JSON round-trip, failed-save injection, cap/consumption test, mobile layout, or iPhone/iPad test has been performed.
- Current next phase: Phase 37 — add a lightweight daily needs progression tick with capped elapsed-time processing and persistence-safe updates. Do not let app suspension create unbounded needs loss.


## Phase 37 — bounded needs progression (2026-11-28)

- Added `lastNeedsUpdateUtcTicks` to `StoreEconomyBook.SaveData`. New/legacy profiles initialize a missing timestamp to `DateTime.UtcNow.Ticks` and persist it. The economy schema remains version 1; legacy saves missing the field are accepted.
- `ApplyElapsedNeeds` computes elapsed UTC ticks, applies one hydration and one satiety point of decay per 30 minutes, and floors both at zero. It processes at most eight hours per check. When elapsed time exceeds the cap, the timestamp resets to now so an old backlog cannot be drained in repeated batches. Otherwise it advances by whole processed intervals and preserves the partial remainder.
- Checks run once per 60 seconds using unscaled game time and on application resume. A backward system-clock change resets the timestamp without applying negative time. Save failure restores both need values and the previous timestamp; `EconomyChanged` fires only after successful persistence.
- This is local prototype progression based on the device UTC clock, not a tamper-resistant server clock. Needs currently have no movement/health penalties, mission gating, NPC effects, or treatment system.
- Static checks passed: brace balances are zero with no negative nesting in economy, touch UI, player controller, and save audit sources; expected elapsed-time cap, resume hook, rollback, and UI references are present. No Unity compilation, elapsed-time simulation, pause/resume test, clock rollback test, save-failure injection, or iPhone/iPad test has been performed.
- Current next phase: Phase 38 — add a basic home wardrobe interaction that changes the selected outfit metadata only while off duty, reusing `DeputyAppearanceBook` rather than creating a separate appearance save.


## Phase 38 — home wardrobe interaction (2026-11-28)

- Added three alternate entries to `DeputyAppearanceBook` catalog: `marion_lightweight_patrol_uniform`, `short_sleeve_tan_patrol_shirt`, and `marion_sheriff_campaign_hat`. Existing standard uniform, shirt, and cap options remain. Added `GetSelectedOptionId` for controller-side cycling.
- `SetAppearance` now remembers the previous option and restores it if `LocalJsonSave.TrySave` fails. `SetRole` similarly restores the previous role on save failure. The `Save` helper now returns its persistence result; existing load/default/department-change callers may still ignore that result.
- `MobileTouchControls` adds a WARDROBE action and panel with uniform, shirt, and headwear selectors. `CountyPlayerRuntimeController` exposes it only while inside the home, off duty, and with no active shift; the storage and wardrobe panels are mutually exclusive. Cycling reuses `DeputyAppearanceBook.SetAppearance` and toggles between the standard and alternate IDs.
- Scope remains metadata-only. There is no mesh/material/model update, clothing attachment, character customization camera, role selection, or uniform-specific gameplay effect. Save rollback is implemented for the explicit `SetAppearance`/`SetRole` calls; department-change save failure recovery is not addressed.
- Static checks passed: brace balances are zero with no negative nesting in appearance, touch UI, and player controller files; expected catalog IDs, selection API, UI actions, controller gates, and save rollback references are present. No Unity compilation, save-failure injection, runtime interaction, visual model test, or iPhone/iPad test has been performed.
- Current next phase: Phase 39 — add a profile-backed vehicle ownership/garage record for the existing patrol SUV and one civilian starter vehicle. Keep vehicle ownership separate from production vehicle meshes and do not add a purchase loop yet.


## Phase 39 — vehicle ownership and garage registry (2026-11-28)

- Added `Assets/Scripts/Systems/VehicleOwnershipBook.cs` with profile-scoped `vehicle-ownership.json`, `VehicleOwnershipRecord`, unique IDs, display name, ownership type, garage ID, `isPlayerOwned`, `isStored`, and UTC registration timestamp. Registration and stored-state changes roll back memory when `LocalJsonSave.TrySave` fails.
- New profiles get `PLAYER_STARTER_SEDAN` (“Starter Sedan (Placeholder)”, Player Owned, stored at `OCALA_STARTER_HOME`) and `MARION_PATROL_SUV` (Department Fleet, assigned to `MARION_SHERIFF_STATION`). Existing saves are extended idempotently; duplicate IDs are rejected during registration and filtered on load.
- `CountyPlayerRuntimeController.Initialize` creates the book on the world root before the startup save audit. `MobileMdtController.VehicleOwnerships` lazily discovers it because the MDT can be configured before player runtime initialization. `MobileMdtScreen` DETAILS lists each record's ownership type and garage status.
- `SaveIntegrityAudit.Run` accepts the ownership book as an optional final parameter, checks unique vehicle IDs and required metadata, and includes invalid ownership records in its pass/fail result.
- This is registry metadata only. The starter sedan has no world model and is explicitly a placeholder; no garage geometry, vehicle spawn/selection, purchase/sale, keys, fuel, damage, customization, or ownership transfer is implemented. The patrol SUV in this registry is department fleet, not player-owned.
- Static checks passed: brace balances are zero with no negative nesting in ownership, runtime, MDT, and audit sources; expected registration, lazy discovery, display, and audit references are present; registry summary line breaks were checked. No Unity compilation, JSON round-trip, duplicate registration, save-failure injection, startup ordering, or iPhone/iPad test has been performed.
- Current next phase: Phase 40 — add a small home driveway/parking marker and a garage assignment field for the placeholder starter vehicle. Keep the vehicle non-spawnable until a real civilian vehicle prefab and safe spawn/return lifecycle exist.


## Phase 40 — starter home driveway and parking slot (2026-11-28)

- Added `ResidentialGarageSlot` with `garageId`, `slotId`, configurable radius, and XZ range check. `CountyWorldBootstrap` builds a driveway slab and two parking boundary lines at the Ocala starter home and adds one marker configured as `OCALA_STARTER_HOME / HOME_DRIVEWAY_SLOT_01`.
- Extended `VehicleOwnershipRecord` with `garageSlotId`. `VehicleOwnershipBook.AssignGarageSlot` validates a player-owned record and nonblank IDs, rejects another player-owned vehicle occupying the same garage/slot, is idempotent for the existing assignment, persists, and restores previous values on save failure. Legacy records missing slot IDs are retained with `UNASSIGNED` rather than discarded.
- `CountyPlayerRuntimeController.Initialize` discovers the home slot and binds `PLAYER_STARTER_SEDAN` to it. MDT registry rows now display garage and slot IDs. `SaveIntegrityAudit` validates that garage slot IDs are present.
- No actual vehicle is spawned, moved, or parked. There is no garage door, collision-based parking, vehicle selection, keys, storage access, or physical vehicle-to-slot occupancy tracking. The driveway is a visual marker only.
- Static checks passed: brace balances are zero with no negative nesting in garage slot, ownership book, world bootstrap, player controller, save audit, and MDT screen; expected assignment, legacy fallback, and audit references are present. No Unity compilation, prefab/scene geometry, physical parking, persistence migration, or iPhone/iPad test has been performed.
- Current next phase: Phase 41 — add a small vehicle status/maintenance record for the registered starter sedan (fuel and condition metadata only). Keep values local/profile-scoped and do not claim a functional vehicle simulation until connected to an actual vehicle controller.


## Phase 41 — vehicle maintenance metadata (2026-11-28)

- Extended `VehicleOwnershipRecord` with `fuelPercent` (default 100), `conditionPercent` (default 100), `odometerKm` (default 0), and `statusInitialized`. Legacy records missing the initialization flag are migrated to full fuel/condition and a nonnegative odometer; values are clamped on load.
- `RecordDrivingUsage` is a profile save API for player-owned vehicles only. It rejects NaN/infinite/negative distances, distances above 1,000 km per call, and fuel/condition deltas outside 0–100. It increments odometer and decreases fuel/condition with a zero floor; save failure restores all previous values.
- `RefuelVehicle` and `RepairVehicle` increase fuel/condition respectively, clamp requested gains to 0–100 and resulting values to 100, and restore old values on save failure. These are data APIs only and currently have no UI/cost/workshop action.
- `MobileMdtScreen` displays fuel, condition, and odometer for registered vehicles. `SaveIntegrityAudit` validates percentages and rejects negative, NaN, or infinite odometer values.
- No civilian vehicle is spawned or driven by this phase. The APIs are not connected to vehicle physics, fuel consumption, collisions, damage, breakdown, fuel stations, repair shops, or maintenance costs. Department fleet records are not player-owned and cannot use the player maintenance APIs.
- Static checks passed: brace balances are zero with no negative nesting in ownership, audit, and MDT screen sources; required status fields, bounded methods, display, and audit references are present. No Unity compilation, JSON migration/round-trip, input bounds, save-failure injection, driving integration, or iPhone/iPad test has been performed.
- Current next phase: Phase 42 — add a basic vehicle service point marker and local refuel/repair interaction using existing fictional County Credits. Keep the service interaction profile-backed and do not add real-money transactions.


## Phase 42 — Ocala Auto Service (2026-11-28)

- Added `Assets/Scripts/Systems/VehicleServicePoint.cs`, a configurable horizontal-range interaction marker. `CountyWorldBootstrap` now builds an Ocala Auto Service pad, sign, and lift marker at (93, 0, 140), separated from the Quick Stop interaction area.
- `CountyPlayerRuntimeController` discovers the service point, exposes controls only while on foot, in range, off duty, and with no active shift, and services only `PLAYER_STARTER_SEDAN` when its ownership record is player-owned.
- Refuel adds 20 fuel percentage points for 10 County Credits; repair adds 20 condition points for 25 County Credits. Already-full values are rejected. `MobileTouchControls` displays the wallet balance, service actions, and latest service result.
- `StoreEconomyBook.TrySpendCredits` and `RefundCredits` persist wallet debits/refunds with in-memory rollback on save failure. Vehicle update follows the debit; if vehicle save fails, a refund is attempted. These are separate files, so this is compensating rollback, not an atomic cross-file transaction.
- Updated the 60-phase roadmap to match implemented phases 31–42 and the remaining planned work.
- Static review confirms the new service component, world marker, HUD actions, duty/range guards, fixed service costs, wallet debit/refund calls, and README/roadmap/continuity entries. Static structural check passed: brace balances are zero with no negative nesting in `VehicleServicePoint`, `StoreEconomyBook`, `MobileTouchControls`, `CountyWorldBootstrap`, and `CountyPlayerRuntimeController`; required service component, world marker, HUD actions, off-duty/range guards, 20-point service increments, 10/25 CC costs, and debit/refund calls are present. This is not a C# compile. No Unity compilation, Play Mode, persistence round-trip, save-failure injection, UI layout, or iPhone/iPad test has been performed.
- Current next phase: Phase 43 — implement a safe spawn/return lifecycle for the registered starter sedan. Keep spawn unavailable until a real vehicle prefab is available; do not spawn the placeholder as a fake production vehicle.


## Phase 43 — personal vehicle prefab readiness gate (2026-11-28)

- Added `Assets/Scripts/Systems/VehiclePrefabReadinessGate.cs`. It accepts an optional candidate prefab and requires root `Rigidbody`, `PatrolVehicleController`, and `Collider` components. It exposes a readiness status and never instantiates the candidate.
- Added serialized `starterCivilianVehiclePrefab` to `CountyWorldBootstrap`; the generated world root receives a configured readiness gate. No candidate prefab is assigned by default because the repository currently has no personal drivable vehicle prefab asset.
- The home driveway HUD shows a disabled garage readiness status while the player is in the parking-slot radius. This prevents the metadata-only starter sedan from being presented as a working vehicle. The visual traffic catalog is not treated as a drivable prefab source.
- Roadmap Phase 44 is now the safe spawn/return lifecycle, dependent on a validated drivable prefab and player-control integration.
- Static structural checks passed: brace balances are zero with no negative nesting in `VehiclePrefabReadinessGate`, `CountyWorldBootstrap`, `CountyPlayerRuntimeController`, and `MobileTouchControls`; the root Rigidbody/controller/Collider requirements, serialized prefab handoff, garage-range UI, and disabled-until-ready status are present. The 60-phase roadmap contains all 50 planned entries from 11–60. This is not a Unity compile. No Unity compilation, prefab validation in the Unity Editor, runtime UI test, or iPhone/iPad test has been performed.
- Current next phase: Phase 44 — implement spawn/return and player-control integration only after a valid drivable prefab is available; if none exists, keep the spawn path safely unavailable and improve the prefab validation/build preflight.


## Phase 44 — guarded personal vehicle spawn/return lifecycle (2026-11-29)

- Added `Assets/Scripts/Systems/VehicleGarageLifecycle.cs` and exposed the validated candidate prefab from `VehiclePrefabReadinessGate`.
- `CountyPlayerRuntimeController.Initialize` configures the lifecycle with the gate, `VehicleOwnershipBook`, and `ResidentialGarageSlot`. The garage HUD displays the lifecycle's availability status.
- `TrySpawn` requires a valid assigned prefab, player-owned stored starter record, configured home slot, no active spawned instance, and a clear driveway volume. It instantiates only the validated prefab. The ownership registry changes to not-stored only after instantiation succeeds; a failed save cancels and destroys the new instance.
- `TryReturn` requires the spawned instance to be within the garage slot radius and a successful save of stored=true before destroying it. Scene teardown also destroys the temporary object and attempts to restore stored=true because the spawned object is not serialized.
- At the initial Phase 44 implementation, no personal drivable prefab was assigned. The Phase 44–46 follow-up now creates a temporary low-poly sedan template at runtime and wires personal vehicle entry/controls; this is still unverified in Unity.
- Static structural checks passed: brace balances are zero with no negative nesting in the prefab gate, garage lifecycle, runtime controller, mobile HUD, and ownership book. Source assertions confirm prefab/ownership guards, non-allocating driveway clearance with player-collider exclusion and conservative buffer-full rejection, registry rollback on failed spawn save, save-before-destroy on return, runtime wiring, and HUD status. This is not a C# compile. No Unity compile, prefab validation, Play Mode spawn/return test, obstruction test, save-failure injection, or iPhone/iPad test has been performed.
- Current next phase: Phase 45 — connect real vehicle driving distance, fuel consumption, and condition wear to the actual player-controlled vehicle, only after a valid personal vehicle prefab and control path are available.


## Phases 44–46 — personal vehicle prototype continuation (2026-11-29)

- Added `ProceduralStarterVehicleFactory`. If no custom prefab is assigned, `CountyWorldBootstrap` creates an inactive low-poly sedan template with root Rigidbody, BoxCollider, and `PatrolVehicleController`; the readiness gate validates it. This is an original temporary prototype, not a production asset.
- Garage HUD shows an unavailable status or enables SPAWN VEHICLE when the player is in the driveway, off duty, and has no active shift. RETURN VEHICLE is exposed while the spawned personal vehicle exists and the player is back at the garage.
- `VehicleGarageLifecycle` activates the instantiated template after the profile-backed stored-state update. It attaches `OwnedVehicleUsageTracker`.
- Runtime vehicle entry selects the closest vehicle within 5 m between the patrol SUV and the spawned personal sedan. Mobile controls and camera follow the selected controller. Exiting uses safe-position checks relative to the active vehicle. Prisoner transport remains on the patrol SUV.
- Phase 45: `OwnedVehicleUsageTracker` accumulates horizontal travel and persists odometer in 0.1 km batches, fuel at 1% per 15 km, and condition at 1% per 30 km. Failed saves retain pending distance for retry.
- Phase 46: collision relative speed applies 1–3 condition points of wear at 6/10/18 m/s thresholds through the existing vehicle ledger.
- Static structural checks passed for brace balance across the touched scripts and source assertions for factory, fallback wiring, tracker attachment, odometer/fuel/wear, collision wear, spawn/return controls, active personal-vehicle selection, and off-duty garage guards. This is not a C# compile.
- No Unity compilation, Play Mode, actual spawn/drive/return test, iOS build, signing, or iPhone/iPad test has been performed. Risks to verify include generated prefab lifecycle, Rigidbody behavior, camera anchor cleanup, overlap-box clearance, and control handoff.
- Current next phase: Phase 47 — traffic lane-change and obstacle-avoidance planning. For the 5 PM playable target, immediate release blockers are Unity compilation, runtime test, and a verified build/signing route; these cannot be inferred from source checks.


## Phase 47 — traffic lane-change avoidance (2026-11-29)

- Updated `Assets/Scripts/World/CountyTrafficVehicleAgent.cs` with forward sphere-cast obstruction detection, fixed-size left/right clearance overlap checks, and a bounded 2.7 m lateral route offset.
- Avoidance runs only when not managed by a four-way-stop controller and not approaching a configured traffic-signal stop line. It prefers a stable side based on instance ID, holds the selected offset for 1.5 seconds to reduce oscillation, and falls back to existing following/braking if both sides are blocked or the clearance buffer is saturated.
- This is a first-pass greybox maneuver. It does not model legal passing, lane graph topology, turn-lane selection, or guarantee collision-free behavior in dense traffic.
- Static structural checks pending final pass. No Unity compile, Play Mode, traffic simulation, intersection regression, or mobile performance test has been performed.
- Current next phase: Phase 48 — traffic signal phase controller and intersection conflict checks. Before claiming a playable build, still require Unity compilation, Play Mode, iOS export, signing, and device verification.


## Phase 48 — traffic signal and intersection conflict hardening (2026-11-29)

- Updated TrafficSignalController: OnValidate clamps green to at least 5 s, amber to at least 1 s, and all-red to at least 1 s. Added IsAllRed and PhaseTimeRemaining. CanProceed returns true only for the green phase of the requested axis; amber and all-red explicitly block entry.
- Updated CountyFourWayStopController: arrival registration rejects zero IDs and invalid timestamps; arbitration delay is clamped to 0–2 s and simultaneous-arrival tolerance to 0–1 s.
- Updated CountyIntersectionRules.MustYieldAtFourWayStop: invalid arrival timestamps force a yield instead of being treated as simultaneous arrivals.
- Existing four-way-stop arbitration retains exclusive occupancy, pedestrian conflict blocking, earlier-arrival priority, right-side priority for simultaneous arrivals, and oncoming left-turn conflict checks.
- Static source checks pending. No Unity compile, Play Mode intersection simulation, signal cycle test, multi-vehicle conflict test, pedestrian crossing test, or iPhone/iPad test has been performed.
- Current next phase: Phase 49 — emergency-vehicle pull-over behavior for civilian traffic.


## Phase 49 — emergency vehicle traffic yielding (2026-11-29)

- Added IsEnabled to CountyEmergencyLightbar and a mobile EMERGENCY LIGHTS action visible only while on duty in the patrol SUV. Toggling it enables/disables the existing red/blue lightbar.
- CountyPlayerRuntimeController scans nearby traffic within 22 m every 0.6 s while the patrol lightbar is active. Each civilian traffic agent is asked to yield to a clear shoulder on the right, then left as fallback.
- CountyTrafficVehicleAgent now supports RequestEmergencyYield and a separate pull-over state. It validates shoulder clearance with a fixed-size overlap buffer, steers to the shoulder, stops, holds for four seconds, and resumes traffic. If it cannot reach the shoulder within six seconds, it cancels the attempt. Existing officer traffic stops are not overridden.
- This does not include siren audio, dispatch-based emergency priority, or real traffic law simulation. Static source checks pending. No Unity compile, runtime traffic simulation, shoulder obstruction test, or iPhone/iPad UI test has been performed.
- Current next phase: Phase 50 — pursuit state machine and safe termination conditions.


## Phase 50 — bounded pursuit state machine (2026-11-29)

- Added `Assets/Scripts/Systems/PursuitStateMachine.cs` with Idle, Active, Searching, and Terminated states. A pursuit begins only when an on-duty deputy initiates a traffic stop on a driver whose fictional disposition is Fleeing.
- The fleeing driver's initial straight-line evasion window is now six seconds before the existing pull-over steering/braking behavior takes over. This is a short greybox behavior, not a realistic chase-driving AI.
- The state machine tracks patrol-to-subject distance and elapsed time. It enters Searching after visual contact exceeds 100 m, returns to Active inside 75 m, and terminates after 12 seconds without reacquiring the subject. It also terminates if the subject pulls over, either actor becomes unavailable, duty ends, or the two-minute safety cap is reached.
- The existing traffic-stop panel displays pursuit state, elapsed time, distance, and the latest state message. The existing END / CANCEL STOP action releases the subject and resets the pursuit state.
- Pursuit state is runtime-only and single-player. No dispatch pursuit call, siren, spike strips, roadblocks, backup AI, multiplayer, or production pursuit navigation is implemented.
- Static source checks: replacement anchors verified; braces balanced in the new pursuit class and changed scripts; begin conditions, state transitions, timeout guards, HUD status, and reset wiring inspected. This is not a Unity compile. No Unity compilation, Play Mode pursuit simulation, physics test, iPhone/iPad test, or build/sign/install verification has been performed.
- Current next phase: Phase 51 — vehicle roster validation, prefab fallback rules, and ownership-to-prefab mapping.
