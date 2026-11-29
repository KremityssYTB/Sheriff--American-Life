# SHERIFF: AMERICAN LIFE — 60-Phase Development Roadmap

This is a planning roadmap, not a claim that every planned system is implemented. Phases 1–49 have committed source-level milestones; Phases 50–60 remain planned. Each phase should be implemented in small, reviewable commits, with Unity compilation and runtime/device verification reported separately.

## Current execution status (2026-11-29)
- Completed through Phase 50 in source: personal vehicle garage and procedural sedan integration (Phases 44–46), traffic lane-change avoidance (Phase 47), intersection conflict hardening (Phase 48), emergency traffic yielding (Phase 49), and a bounded pursuit state machine (Phase 50).
- Phases 51–60 remain planned. Source-level completion is not equivalent to Unity compilation or a playable device build.
- The runtime generates a temporary low-poly starter sedan when no custom prefab is assigned. This is a prototype vehicle, not production vehicle art.
- Unity Editor compilation, Play Mode, iPhone/iPad testing, iOS export, signing, and installation remain unverified.

## Data integrity and gameplay foundations
11. Persist incident reports locally with versioned JSON and stable report numbering.
12. Persist witness statements and reconcile statement IDs after reload.
13. Persist dispatch calls and validate call lifecycle restoration.
14. Add shared local-save infrastructure, schema migration policy, and corruption recovery.
15. Add cross-ledger case references, a read-only case index, and explicit citation/booking linking.
16. Add MDT case-level grouping, searchable case IDs, and cross-ledger case summaries.
17. Add save-slot/profile metadata, profile-scoped ledgers, legacy-save migration, and a non-destructive new-game flow.
18. Add save diagnostics, unsupported-version backups, and user-facing recovery messaging.
19. Add bounded retention, privacy-minimized fictional record exports, and profile/storage limits.
20. Audit all gameplay records for restart consistency, duplicate/missing IDs, case-reference coverage, and profile isolation.

## Deputy career and duty loop
21. Gate dispatch operations and enforcement interactions by duty state, and block ending duty with active response work.
22. Add department selection foundations with Marion County Sheriff as the only playable department and profile-scoped selection.
23. Add profile-scoped deputy rank/XP career data, bounded XP history, and duplicate-award protection.
24. Add persistent shift start/end, patrol assignment, unit-scoped shift metrics, and career rewards.
25. Add profile-scoped equipment inventory and duty-belt loadout metadata with off-duty-only changes.
26. Add profile-scoped uniform and role-appropriate appearance metadata with off-duty selection guards.
27. Add profile-scoped radio channel selection and local text radio events tied to dispatch lifecycle.
28. Add persistent backup request/acknowledge/en-route/on-scene/cleared lifecycle and unit tracking.
29. Add authored patrol zone metadata, validate shift beat assignments, and expose playable/planned zones in the MDT.
30. Complete and audit one repeatable duty/dispatch/backup/shift/career loop with persisted results.

## Civilian life and world interactions
31. Add the Ocala Quick Stop greybox and mobile store interaction.
32. Add profile-scoped County Credits, convenience-store catalog, inventory, and local checkout transactions.
33. Add an enterable residential starter-home interior and interaction loop.
34. Add home rest interaction and bounded in-game time advance.
35. Add profile-backed home storage and validated inventory transfers.
36. Add water/snack consumable use and basic hydration/satiety values.
37. Add capped elapsed-time needs progression with resume and clock-change guards.
38. Add off-duty home wardrobe selection using profile-backed appearance metadata.
39. Add profile-backed vehicle ownership and garage registry for the starter sedan and department SUV.
40. Add a starter-home driveway and unique garage-slot assignment.
41. Add profile-backed fuel, condition, and odometer metadata with bounded update APIs.
42. Add the Ocala Auto Service marker and off-duty refuel/repair actions using County Credits.

## Vehicles, traffic, and response
43. Add a drivable-prefab readiness gate and explicit unavailable-state feedback; never spawn the placeholder registry entry.
44. Add a safe civilian vehicle spawn/return lifecycle after a validated drivable prefab and player-control integration exist.
45. Connect vehicle driving distance, fuel use, and condition loss to the actual civilian vehicle controller.
46. Add vehicle collision response and recovery behavior with obstruction regression cases.
47. Add bounded lane-change and obstacle-avoidance planning for traffic agents. [COMPLETED 2026-11-29]
48. Harden signal phases and four-way-stop conflict arbitration against invalid timing and overlapping right-of-way. [COMPLETED 2026-11-29]
49. Add bounded emergency-vehicle shoulder yielding and patrol-lightbar control. [COMPLETED 2026-11-29]
50. Add a pursuit state machine and safe termination conditions. [COMPLETED 2026-11-29]
51. Add vehicle roster validation, prefab fallback rules, and ownership-to-prefab mapping.
52. Add mobile vehicle camera and control calibration options.
53. Audit traffic density, physics cost, and mobile performance budgets.

## World, presentation, and release readiness
54. Improve the Ocala district layout with connected road and block data.
55. Add county map coordinates and in-game waypoint foundations.
56. Add route guidance prototype using authored road graph data.
57. Add weather transitions and wet-road response hooks.
58. Add audio mix groups, radio levels, and accessibility controls.
59. Add scalable visual quality tiers, localization-ready UI text, automated source validation, and build preflight checks.
60. Complete the first end-to-end Ocala deputy vertical-slice review and define the county expansion gate.

## Phase completion rules

- A phase is complete only when its code/documentation changes are committed and its stated checks are recorded.
- Source inspection is not Unity compilation. Unity compilation is not Play Mode validation. Neither is an iPhone/iPad device test.
- Do not claim multiplayer, production assets, full county coverage, or a signed installable app unless those capabilities are actually implemented and verified.
- Preserve the iPhone-only and zero-budget workflow; avoid paid cloud desktop dependencies.


## Phase 15 — cross-system case references (2026-11-28)

- Added a shared `caseId` field to incident reports, witness statements, dispatch calls, traffic citations, and arrest bookings. Legacy report `relatedIncidentId`, witness `incidentId`, and dispatch `sourceIncidentId` values are used as fallbacks when loading older records.
- Added `CaseFileIndex`, a read-only lookup that collects all five record types for a case ID. It is attached to the runtime world root by `CountyPlayerRuntimeController` and discovers the existing ledgers on that object.
- Dispatch-generated reports inherit the call's case ID. Arrest reports and jail-intake reports inherit the booking case ID. Citation-generated follow-up reports inherit the citation case ID. Citations and bookings receive stable default case IDs and expose explicit `LinkToCase` methods for joining an existing case.
- This is a local prototype index, not a real records-management system. It does not merge unrelated cases, infer identity, provide legal authority, or synchronize across devices. Witness/dispatch records with an existing world incident ID naturally group under that ID; separately created arrest/citation cases remain separate until explicitly linked.
- Static source checks only. Unity compilation, runtime component wiring, lookup behavior, save compatibility, and device tests remain outstanding.


## Phase 16 — MDT case search and grouping (2026-11-28)

- Added case-ID discovery/filtering to `CaseFileIndex` and exposed it through `MobileMdtController`.
- Added a CASES tab to `MobileMdtScreen` with a text search field, search action, matching case list, per-case record counts, and grouped summaries for reports, witnesses, dispatch calls, citations, and bookings.
- The selected-call witness/report panels now prefer the shared case index while retaining the legacy incident lookup fallback if the index is unavailable. The MDT controller accepts an optional index reference and can locate one in the scene.
- The seven MDT tabs use narrower equal-width buttons to retain the existing top-row layout. This is source-authored responsive UI; actual touch target sizes and readability have not been device-tested.
- Static source checks only. Unity compilation, TMP input behavior, case search results, portrait/landscape layout, and iPhone/iPad tests remain outstanding.


## Phase 17 — save profiles and clean new game (2026-11-28)

- Added `SaveProfileManager` and `SaveProfileContext` with a versioned local profile catalog, a persistent active-profile preference, profile selection, and new-game profile creation. Starting a new profile or selecting another profile reloads the active scene so existing in-memory ledgers do not accidentally write into the newly selected slot.
- `LocalJsonSave` now writes under `Application.persistentDataPath/Profiles/<profileId>/`. When the Default profile has no scoped copy, it copies any legacy root-level ledger save into the Default folder before loading; the original legacy file is retained.
- Migrated all six persistent gameplay ledgers—incident reports, witness statements, dispatch calls, bookings, citations, and driver history—to the shared profile-aware JSON helper.
- Invalid profile catalogs are preserved as timestamped copies before a replacement default catalog is written. No profile deletion or save wiping is provided.
- `SaveProfileManager` is registered on the runtime world root. The profile creation/selection APIs are available for a future front-end menu; no visible save-slot menu was built in this phase.
- Static source checks only. Unity compilation, profile switching, legacy migration, JSON round-trip, scene reload, and device tests remain outstanding.


## Phase 18 — save diagnostics and recovery messaging (2026-11-28)

- Added session-only `LocalSaveDiagnostics` counters for successful loads, missing ledgers, successful writes, legacy migrations, and failed operations. The settings summary exposes the active profile ID and a concise health state without showing filesystem paths.
- `LocalJsonSave` records load/write/migration outcomes. Parse-corrupt saves and unsupported schema versions are preserved as timestamped backup copies before a later save can replace the active file. Migration failures and save failures surface a generic recovery warning.
- Added a compact save-health line to the gameplay Settings panel. If any operation failed, the status explicitly tells the player to keep app data rather than clearing it.
- Diagnostics are session-only and do not claim a backup succeeded if the copy itself failed. They do not repair data or sync saves to cloud storage.
- Static source checks only. Unity compilation, settings rendering, actual save-failure simulation, backup restore, and device tests remain outstanding.


## Phase 19 — retention and privacy-safe exports (2026-11-28)

- Added a 2,000-record cap to traffic citations, trimming the oldest entries on load and insertion. Existing caps remain: reports 1,000; witness statements 2,000; dispatch calls 1,000; bookings 500; driver-history records 500 with 20 events per driver. Local save profiles are capped at 10.
- Added `FictionalRecordExportService` and an MDT controller API that returns a JSON snapshot. Export entries include record type, internal record ID, anonymized case-group key, status/category label, timestamp, and citation amount only.
- Case IDs are SHA-256 hashed for export grouping. Export excludes names, free-text narratives/descriptions, license/plate/identification values, precise world positions, and raw filesystem paths.
- Export generation currently returns JSON in memory; no file picker, share sheet, email, or cloud upload is implemented.
- Static source checks only. Unity compilation, retention behavior with large saves, JSON export validation, privacy review of all future DTO changes, and device tests remain outstanding.


## Phase 20 — first save integrity audit (2026-11-28)

- Added `SaveIntegrityAudit` to inspect duplicate/missing record IDs across reports, witnesses, dispatch, citations, and bookings; count records without case references; validate the active profile ID; and verify the active save directory remains under the expected Profiles root.
- The audit runs during gameplay initialization and its result is added to the Settings save diagnostics. Duplicate/missing IDs or profile-scope failures change the status to CHECK REQUIRED and advise preserving app data.
- This completes the first 20-phase roadmap milestone at source level. It does not prove save/restart correctness; only actual Unity runtime tests can establish that.
- Static source checks confirmed balanced braces across the audit, save/profile helpers, all six ledgers, export service, MDT, and runtime controller. No Unity compilation, automated test execution, Play Mode, restart test, profile-switch test, or iPhone/iPad test has been performed.


## Phase 21 — duty state and dispatch availability (2026-11-28)

- `DispatchCallManager` now receives the runtime `CountyDutyState` and rejects accept, en-route, on-scene, resolve, and cancel actions while off duty. New world incidents may still be recorded as available calls.
- The runtime controller prevents ending duty while the deputy has an active traffic stop, an escorted prisoner, or an accepted/en-route/on-scene dispatch call assigned to OCALA-1. `BeginTrafficStop` also checks duty state directly rather than relying only on HUD visibility.
- The MDT displays ON DUTY/OFF DUTY and dispatch actions remain validated by the manager. Existing civilian enforcement methods continue to use `OfficerInteractionController.RequireOnDuty`; community greeting and questions remain available off duty.
- Static source checks only. Unity compilation, event/UI behavior, duty toggle regression tests, and runtime dispatch workflow tests remain outstanding.


## Phase 22 — department selection foundation (2026-11-28)

- Added `DepartmentSelectionManager` and `DepartmentProfile` metadata for department ID, display name, jurisdiction, unit callsign, radio channel, and playable availability.
- Marion County Sheriff's Office is the only playable department in this milestone. Selection is validated against the available list and stored per save profile in PlayerPrefs; unavailable/future departments cannot be selected.
- Runtime traffic citations and active-duty checks now use the selected department's callsign. The MDT displays that callsign and refreshes if the selected department changes.
- No second agency, alternate jurisdiction, separate agency gameplay loop, or multi-department progression has been implemented.
- Static source checks only. Unity compilation, profile-specific selection persistence, MDT event behavior, and device tests remain outstanding.


## Phase 23 — deputy career progression model (2026-11-28)

- Added `DeputyCareerBook` with profile-scoped JSON persistence, XP totals, completed shift count, department association, rank thresholds, XP-to-next-rank calculation, and a bounded 200-entry XP history.
- Rank ladder: Deputy Trainee (0), Deputy I (100), Deputy II (300), Corporal (600), Sergeant (1,000), Lieutenant (1,600). XP is capped at 1,000,000.
- XP awards require a positive amount, nonblank reason, and source ID; a source ID already present in the retained history cannot award again. The event history is bounded, so this is a recent-window duplicate guard rather than a permanent reward ledger.
- The career book is registered on the runtime world root and updates its department association when department selection changes. No XP rewards are issued by gameplay yet; future shift milestones will call the API.
- Static source checks only. Unity compilation, save round-trip, rank threshold behavior, duplicate reward behavior, and runtime UI remain outstanding.


## Phase 24 — patrol shifts and shift summaries (2026-11-28)

- Added profile-scoped `PatrolShiftBook` with unique shift IDs, active shift restoration, unit callsign, department, patrol assignment, start/end timestamps, and a bounded 100-shift history.
- The runtime starts/resumes a shift when entering duty and ends the active shift when going off duty, after the existing active-work guard passes. Shift closure also rejects while the assigned unit has unresolved active dispatch calls.
- Shift summaries count unit-resolved dispatch calls plus reports, citations, and bookings created during the shift. XP award is 50 base plus 10 per resolved call, capped at 200; career shift completion and XP source IDs are idempotent within their retained history.
- Patrol assignment can be changed through `MobileMdtController.SetActivePatrolAssignment`; the MDT details view displays active assignment, shift ID, start time, career rank, XP, and completed shifts. No patrol-zone picker or full duty roster UI is included yet.
- Static source checks only. Unity compilation, shift restart behavior, duty transitions, reward idempotency, summary metric accuracy, and device tests remain outstanding.


## Phase 25 — equipment inventory and duty-belt loadout (2026-11-28)

- Added profile-scoped `DeputyEquipmentBook` with a six-slot catalog: radio, flashlight, restraints, medical kit, body camera, and protective vest. Default profile owns and equips one standard item per slot.
- Loadout changes/removal are rejected while on duty. The MDT controller exposes the loadout and an API for future selection UI; the DETAILS panel displays equipped items.
- Inventory/loadout are data only. No 3D gear models, weapon systems, animations, item effects, locker interaction, or visual attachment points were added.
- Static source checks only. Unity compilation, save round-trip, duty gating, MDT rendering, and device tests remain outstanding.


## Phase 26 — uniform and appearance selection metadata (2026-11-28)

- Added `DeputyAppearanceBook` with profile-scoped uniform, shirt, trousers, boots, headwear, and badge selections. The only available appearance role is Marion County Patrol Deputy.
- Appearance changes are rejected while on duty and validated against department, role, slot, and catalog availability. Department changes reset selections to the new department's defaults.
- MDT DETAILS displays the selected appearance profile. No clothing meshes, character model swaps, materials, animations, or visible badge/uniform attachments are implemented.
- Static source checks only. Unity compilation, profile persistence, duty gating, department-change behavior, and device visual tests remain outstanding.


## Phase 27 — radio channel and event model (2026-11-28)

- Added profile-scoped `RadioEventBook` with a 200-entry event log, sequential IDs, timestamps, unit callsign, channel, event type, optional related dispatch call, and messages capped at 160 characters.
- Added Marion County PRIMARY and TAC channel selection in the MDT. Channel selection is persisted; invalid channel names are rejected.
- Dispatch accept/en-route/on-scene/resolve/cancel transitions publish local text radio updates. The controller also exposes a manual-message API and unit-status event API; transmission requires on-duty state.
- This is local text logging only. No voice audio, push-to-talk, network radio, multiplayer, or server dispatch integration is implemented.
- Static source checks only. Unity compilation, persistence, channel selection, dispatch-radio event ordering, and device tests remain outstanding.


## Phase 28 — backup requests and responding-unit state (2026-11-28)

- Added profile-scoped `BackupRequestBook` with request IDs, requesting unit, responding unit, reason, location, timestamps, and lifecycle: Requested → Acknowledged → EnRoute → OnScene → Cleared, with cancellation before arrival.
- Requests require on-duty state, only one active request per requesting unit, and valid non-self responding unit acknowledgement. All transitions persist and publish local radio events.
- Active backup requests block going off duty and block patrol shift closure until cleared/cancelled. MDT displays the latest five requests and responding-unit status.
- This is local state only. Acknowledgement is supplied through the controller API; no AI deputy is spawned, no actual route is simulated, and no networked unit is dispatched.
- Static source checks only. Unity compilation, state transition tests, restart persistence, duty/shift guards, and device tests remain outstanding.


## Phase 29 — patrol zones and beat assignment (2026-11-28)

- Added `PatrolZoneManager` with authored zone IDs, display names, and descriptions. Ocala Central is the only playable zone; Ocala North, Ocala South, and Belleview are explicitly marked planned/unavailable.
- `PatrolShiftBook` now stores a patrol zone ID separately from its display label, validates assignments against playable zones, and migrates legacy active shift labels to the default zone ID when possible.
- MDT DETAILS lists playable and planned zones and allows assigning the active shift to an available beat. No map polygon, GPS/GIS boundary, route graph, or patrol enforcement radius is defined in this phase.
- Static source checks only. Unity compilation, save migration, zone assignment, MDT layout, and device tests remain outstanding.


## Phase 30 — repeatable deputy shift loop (2026-11-28)

- Hardened shift closure with a runtime duty-blocker callback covering active traffic stops, escorted prisoners, active dispatch calls, and active backup requests. `PatrolShiftBook.EndShift` checks the blocker itself, not only the HUD toggle.
- Shift start, patrol assignment changes, and shift end write local radio status events. Shift summaries now include resolved calls, reports, citations, bookings, backup requests, and XP.
- The MDT now offers a local backup workflow: request backup for a selected dispatch call, simulate OCALA-2 acknowledgement, mark en route/on scene/cleared, or cancel before arrival. The UI labels this as simulated; no AI responder is spawned.
- Extended startup save integrity audit to career shift IDs, active shift unit/zone, backup request IDs, and radio event IDs. Career XP progress and completed shift count are included in audit summary.
- The complete source-level loop is: go on duty → start/resume shift → assign Ocala Central beat → process dispatch/traffic/custody → optionally request/clear simulated backup → close shift → persist summary and idempotent XP.
- Static source checks only. No Unity compilation, Play Mode, end-to-end shift simulation, save/restart, XP reward, backup transition, or device tests have been performed.


## Phase 31 — first usable convenience store interaction (2026-11-28)

- Replaced the generic gas-station block with an Ocala Quick Stop greybox: floor, open-front wall layout, roof, front window/sign, interior shelves, and counter. The front entrance is left open in the blockout.
- Added `ConvenienceStoreInteraction` with range checking, open/close state, and store identity. The runtime discovers the store, shows an ENTER STORE action when on foot and nearby, and closes the panel when the player leaves or enters settings.
- Added a mobile store panel with a close action and clear placeholder text. It currently provides entry/exit only; stock, prices, purchases, and currency arrive in Phase 32.
- Static source checks passed for balanced braces and no escaped newline tokens outside strings in the four changed files. Unity compilation, collision/entry behavior, mobile layout, and device tests remain outstanding.


## Phase 32 — fictional currency and convenience-store checkout (2026-11-28)

- Added `StoreEconomyBook` with a starting balance of 250 County Credits, a four-item catalog, profile-scoped inventory, and up to 200 recent purchase transactions.
- Products: bottled water (2 CC), snack pack (3 CC), basic first-aid kit (25 CC), and flashlight batteries (5 CC). Each purchase is one item per tap; API quantity is limited to 1–10 and each inventory stack is capped at 999.
- Checkout requires the Ocala Quick Stop to be open and the player to be in range. Insufficient funds, invalid quantity, or save failure rejects the purchase; failed persistence rolls back the in-memory wallet/inventory change.
- Store UI displays balance and inventory, with purchase buttons. Wallet/inventory/transactions are local profile data; no real-money payment, ads, external purchase provider, or item gameplay effects exist.
- Extended save integrity audit to validate wallet balance, inventory item IDs/quantities, transaction IDs, and transaction arithmetic.
- Static source checks only. Unity compilation, checkout/save failure injection, purchase round-trip, store range, and device UI tests remain outstanding.


## Phase 33 — enterable residential starter home (2026-11-28)

- Added `ResidentialHomeInteraction` for a fictional Ocala starter property with a validated exterior interaction radius and a local enter/exit state. Entering moves the player to a separate interior blockout; exiting returns them to the exterior door.
- `CountyWorldBootstrap` now builds a small exterior home shell and a separate interior room with living-room, kitchen, and bedroom placeholder geometry. The interior uses a dedicated world-space area and is not a streamed scene or furnished production asset.
- `CountyPlayerRuntimeController` exposes ENTER HOME when on foot and within range, and EXIT HOME while inside. The mobile HUD action is hidden outside the interaction range. Vehicle entry and settings state prevent starting the interaction.
- No property ownership, rent, saving/spawning at home, sleep/rest, wardrobe, storage, NPC household, burglary, or home customization is implemented. This is a single-player local greybox interaction.
- Static source checks passed for balanced braces and expected interaction/UI references in the home, world bootstrap, mobile HUD, and player controller scripts. No Unity compile, Play Mode, collision/teleport test, visual inspection, or iPhone/iPad test has been performed.


## Phase 34 — home rest and bounded time advance (2026-11-28)

- Added `WorldClockSystem.AdvanceHours`, which accepts only positive advances up to 12 in-game hours and routes through the existing lighting/time update path.
- The home interior now exposes REST 8 HOURS while the deputy is inside, off duty, and has no active patrol shift. The action advances world time by eight in-game hours and logs the resulting clock label.
- The mobile HUD hides REST outside the interior or while on duty. The controller independently checks home occupancy, duty state, and shift state before advancing time.
- Rest currently changes only the world clock. It does not restore health, energy, hunger, thirst, or other player needs, and it does not persist the clock across app restarts.
- Static brace checks passed for clock, touch UI, and player controller. No Unity compilation, clock/lighting runtime test, duty-state workflow test, or device test has been performed.


## Phase 35 — profile-backed home storage (2026-11-28)

- Extended `StoreEconomyBook` with a home-storage ledger saved in the same `store-economy.json` profile file as pocket inventory and wallet data. This keeps each transfer within one persisted save operation rather than coordinating separate files.
- Added deposit/withdraw APIs with catalog validation, quantities limited to 1–10 per operation, per-item stacks capped at 999, source-balance checks, save-failure rollback, and economy-change notifications.
- Added an in-home mobile storage panel showing pocket and home quantities for water, snack, first-aid kits, and flashlight batteries. Each item button moves one unit from pocket to home while pocket stock exists, then allows withdrawal when pocket stock is empty. The panel also provides Close and Exit Home actions.
- Extended `SaveIntegrityAudit` to validate home-storage item IDs and quantities. Older version-1 economy saves with no home-storage field load as empty storage.
- Storage currently supports only the four existing convenience-store catalog items. No furniture/container placement, capacity upgrades, multiple homes, item condition, or use/consumption effects exist.
- Static source checks passed for balanced braces and expected transfer/UI/audit references in economy, mobile controls, player controller, and audit scripts. No Unity compilation, save round-trip, transfer rollback injection, mobile layout, or iPhone/iPad test has been performed.


## Phase 36 — basic consumable use and needs values (2026-11-28)

- Extended the profile economy save with hydration and satiety values (0–100). New profiles start at 75 for each value; existing saves without these fields deserialize to their serialized/default integer value.
- Added `UseConsumable`: one bottled water restores up to 25 hydration, and one snack pack restores up to 20 satiety. Use requires one item in pocket inventory and rejects unknown/non-consumable items or a need already at 100. First-aid kits and batteries are not consumables in this phase.
- Consumable removal and needs update are persisted together; failed saves restore both inventory quantity and needs values. The home inventory panel now shows needs and includes USE WATER / USE SNACK actions.
- `SaveIntegrityAudit` validates hydration and satiety remain within 0–100.
- Needs do not passively decay, do not affect movement/performance, and are not connected to health, injury, sleep, or medical systems. No automatic use or treatment behavior exists.
- Static source checks passed for brace balance and required use/persistence/UI/audit references. No Unity compilation, save round-trip, failed-save injection, need cap test, UI layout, or iPhone/iPad test has been performed.


## Phase 37 — bounded needs progression (2026-11-28)

- Added UTC timestamp tracking to the profile economy save. Hydration and satiety each decrease by one point per 30 minutes of elapsed real time, to a floor of zero.
- The book checks elapsed time once per minute while active and again when the application resumes. Offline elapsed processing is capped at eight hours per check, preventing long suspension from creating unbounded needs loss.
- Partial 30-minute intervals are retained in the timestamp. If the device clock moves backward, the timestamp is reset safely rather than applying negative elapsed time. Failed persistence restores the previous needs values and timestamp.
- This is a simple local prototype meter. It does not affect movement, health, injury, NPC behavior, or mission eligibility. Device clock manipulation is not treated as a secure authoritative clock.
- Static source checks passed for balanced braces and expected timestamp/cap/decay references. No Unity compilation, clock simulation, pause/resume, save-failure injection, or device test has been performed.


## Phase 38 — home wardrobe interaction (2026-11-28)

- Added a WARDROBE action available inside the starter home while fully off duty with no active patrol shift. The panel cycles uniform, shirt, and headwear appearance metadata.
- Added alternate metadata options for a lightweight patrol uniform, short-sleeve tan shirt, and campaign hat. Existing standard options remain available; selection uses the existing `DeputyAppearanceBook` profile.
- Appearance selection remains off-duty-only and validates department, role, slot, and catalog membership. `SetAppearance` now rolls back its in-memory change if persistence fails.
- The wardrobe is metadata-only. No clothing meshes, materials, badge rendering, character model swaps, or visible avatar changes are implemented.
- Static source checks passed for brace balance and expected appearance/UI/controller references. No Unity compilation, save-failure injection, wardrobe interaction, visual rendering, or iPhone/iPad test has been performed.


## Phase 39 — vehicle ownership and garage registry (2026-11-28)

- Added `VehicleOwnershipBook` with profile-scoped `vehicle-ownership.json`, unique vehicle IDs, ownership type, display name, garage ID, stored/assigned state, and registration timestamp.
- New profiles receive a placeholder player-owned starter sedan record stored at the Ocala starter home and a separate Marion County Sheriff fleet SUV record assigned to the station. These are registry entries, not spawned vehicles.
- Registration and stored-state changes validate required metadata and roll back in-memory state if persistence fails. Duplicate vehicle IDs are rejected.
- The MDT DETAILS view now lists registered vehicles and garage metadata. Startup save-integrity audit checks vehicle record IDs and required fields.
- No garage building, civilian vehicle model, vehicle purchase/sale, spawn/selection, keys, fuel, damage, or ownership transfer is implemented. The starter sedan is explicitly marked as a placeholder.
- Static source checks passed for balanced braces and registry/MDT/audit wiring. No Unity compilation, profile save round-trip, duplicate registration, save-failure injection, or iPhone/iPad test has been performed.


## Phase 40 — starter home driveway and parking slot (2026-11-28)

- Added a greybox driveway slab and two parking boundary lines outside the Ocala starter home. A `ResidentialGarageSlot` marks the single home driveway slot with garage and slot IDs plus a local interaction radius.
- Extended vehicle ownership records with `garageSlotId` and an idempotent `AssignGarageSlot` API. Player-owned vehicles cannot share the same garage/slot pair; changes roll back if persistence fails. Legacy records missing the field are retained with `UNASSIGNED` before the starter sedan is bound to the home slot.
- The runtime binds the placeholder starter sedan to `OCALA_STARTER_HOME / HOME_DRIVEWAY_SLOT_01`. MDT registry details and save audit now include the slot ID.
- The driveway is visual/metadata only. No car is spawned, no parking collision or vehicle positioning is implemented, and the garage slot does not control vehicle access.
- Static source checks passed for balanced braces and driveway/slot/registry/audit wiring. No Unity compilation, scene geometry test, vehicle parking simulation, persistence migration test, or iPhone/iPad test has been performed.


## Phase 41 — vehicle maintenance metadata (2026-11-28)

- Extended player-owned vehicle records with fuel percentage, condition percentage, and odometer kilometers. New vehicles start at 100% fuel/condition and 0 km; legacy records without initialized status are migrated to those defaults.
- Added save-safe APIs for recording driving usage, refueling, and repairing. Usage rejects invalid/negative distances, distances over 1,000 km per call, and fuel/condition changes outside 0–100; fuel and condition are clamped at zero. Refuel/repair are clamped at 100.
- MDT vehicle registry now displays fuel, condition, and odometer. Save integrity audit validates percentage ranges and rejects negative, NaN, or infinite odometer values.
- These APIs are not connected to a drivable civilian vehicle. No fuel consumption, damage, breakdown, repair shop, fuel station, maintenance cost, or driving penalty is implemented.
- Static source checks passed for brace balance and status/audit/MDT references. No Unity compilation, persistence test, usage bounds test, save-failure injection, or iPhone/iPad test has been performed.


## Phase 44 — guarded personal vehicle spawn/return lifecycle (2026-11-29)

- Added `VehicleGarageLifecycle` and connected it to the runtime world root. It uses the readiness gate, player-owned starter vehicle record, and authored home garage slot.
- Spawn requires a validated prefab, a stored player-owned starter record, a valid garage slot, no already-spawned instance, and a clear driveway clearance volume. It instantiates only the assigned prefab; it never substitutes the traffic catalog mesh or metadata-only placeholder.
- The registry is marked not stored only after successful instantiation. If the registry save fails, the instance is destroyed and spawn is cancelled. Return requires the spawned instance to be within the garage slot range and a successful stored-state save before destruction.
- Scene teardown destroys the temporary instance and attempts to restore the stored state, preventing an in-memory-only spawned vehicle from leaving the profile marked as permanently out.
- The garage HUD now reports the lifecycle's current unavailable/ready status. The action remains non-interactive until a real prefab is assigned and validated.
- No personal drivable prefab is assigned in the current repository. Therefore actual spawn/return cannot yet be exercised in-game; Phase 44 provides a fail-closed lifecycle, not a completed player-driving experience.
- Static structural checks only. No Unity compilation, prefab validation, spawn/return Play Mode test, obstruction test, save-failure injection, or iPhone/iPad test has been performed.


## Phase 47 — bounded traffic lane-change avoidance (2026-11-29)

- Added a forward sphere-cast obstruction probe to waypoint-driven civilian traffic.
- On straight approaches away from configured traffic-signal stop lines and four-way-stop controllers, an approaching obstruction triggers a clearance check for left/right lateral paths.
- The agent selects a clear side using a stable per-instance preference and holds the offset briefly to reduce oscillation. If both paths are blocked or the overlap buffer fills, it does not attempt a lane change and retains existing following/braking behavior.
- The behavior uses fixed-size non-allocating physics buffers. It is a greybox lane-offset maneuver, not full lane topology, legal passing logic, or a guarantee against every multi-agent collision.
- Static structural checks only; no Unity compile, Play Mode traffic simulation, dense-traffic test, intersection regression, or mobile performance test has been performed.


## Phase 48 — intersection phase and conflict hardening (2026-11-29)

- Hardened TrafficSignalController with clamped minimum green/amber/all-red durations, explicit all-red reporting, remaining-phase time, and a conservative CanProceed gate that permits only the currently green axis.
- Hardened four-way-stop arrival registration against NaN/infinite timestamps and bounded arbitration timing in the inspector.
- CountyIntersectionRules.MustYieldAtFourWayStop now fails safely by yielding when either arrival timestamp is invalid.
- Existing four-way-stop arbitration continues to enforce one occupying vehicle, pedestrian conflict blocking, earlier-arrival priority, simultaneous right-side priority, and oncoming left-turn yield rules.
- Static structural checks only; no Unity compilation, multi-agent intersection simulation, signal-cycle timing test, pedestrian crossing test, or device test has been performed.


## Phase 49 — emergency-vehicle traffic yielding (2026-11-29)

- Added an on-duty patrol emergency-light control to the mobile HUD. The control is available only while seated in the patrol SUV and on duty.
- Nearby civilian traffic within 22 m is asked to move to a clear left/right shoulder position when the patrol lightbar is active. Traffic vehicles validate the shoulder clearance volume, pull over, hold briefly, then resume their route.
- Yield attempts time out after six seconds if a safe shoulder cannot be reached. Existing player-initiated traffic stops take priority and are not overwritten.
- The feature uses the existing red/blue lightbar; no siren audio or realistic emergency-response right-of-way model is included.
- Static source checks only; no Unity compile, multi-vehicle pull-over simulation, shoulder obstruction test, or mobile UI test has been performed.


## Phase 50 — bounded pursuit state machine (2026-11-29)

- Added a local pursuit lifecycle with Idle, Active, Searching, and Terminated states. Only an on-duty traffic stop involving a fictional Fleeing driver can begin a pursuit.
- The subject has a six-second initial evasion window, followed by the existing pull-over behavior. The state machine enters Searching beyond 100 m, reacquires within 75 m, and ends the search after 12 seconds without contact.
- Safe termination occurs when the subject stops, the unit/subject becomes unavailable, duty ends, or the two-minute maximum is reached. The traffic-stop HUD reports state, elapsed time, distance, and the latest message; END / CANCEL STOP clears the subject and pursuit.
- This is a bounded single-player prototype. It does not include dispatch integration, siren, backup AI, spike strips, roadblocks, or production pursuit driving/navigation.
- Static source review only. Unity compilation, Play Mode, pursuit physics, HUD layout/touch behavior, and iPhone/iPad tests remain outstanding.
