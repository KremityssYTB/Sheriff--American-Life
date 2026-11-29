using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SheriffAmericanLife
{
    /// <summary>Runtime-generated held touch controls for deputy movement and patrol driving.</summary>
    public sealed class MobileTouchControls : MonoBehaviour
    {
        private readonly Dictionary<string, MobileHoldButton> buttons = new Dictionary<string, MobileHoldButton>();
        private readonly Dictionary<string, TextMeshProUGUI> actionLabels = new Dictionary<string, TextMeshProUGUI>();
        private readonly Dictionary<string, GameObject> actionButtons = new Dictionary<string, GameObject>();
        private GameObject storePanel;
        private TextMeshProUGUI storePanelTitle;
        private TextMeshProUGUI storePanelDetails;
        private GameObject homeStoragePanel;
        private TextMeshProUGUI homeStorageDetails;
        private readonly Dictionary<string, TextMeshProUGUI> homeStorageLabels = new Dictionary<string, TextMeshProUGUI>();
        private GameObject wardrobePanel;
        private readonly Dictionary<string, TextMeshProUGUI> wardrobeLabels = new Dictionary<string, TextMeshProUGUI>();
        private readonly Dictionary<string, Button> contextButtons = new Dictionary<string, Button>();
        private GameObject civilianPanel;
        private TextMeshProUGUI civilianHeader;
        private GameObject trafficPanel;
        private TextMeshProUGUI trafficHeader;
        private TextMeshProUGUI trafficDetails;
        private readonly Dictionary<string, Button> trafficButtons = new Dictionary<string, Button>();
        private GameObject transportPanel;
        private TextMeshProUGUI transportDetails;
        private Button transportButton;
        private GameObject settingsPanel;
        private TextMeshProUGUI settingsQualityStatus;
        private TextMeshProUGUI settingsFrameRateStatus;
        private TextMeshProUGUI settingsPerformanceStatus;
        private TextMeshProUGUI settingsSaveStatus;
        private bool settingsVisible;
        private readonly Dictionary<GameObject, bool> visibilityBeforeModal = new Dictionary<GameObject, bool>();
        private Canvas canvas;
        private RectTransform safeRoot;
        private Rect lastSafeArea;
        private bool vehicleMode;

        public event Action<string, bool> ControlChanged;
        public event Action<string> ActionTriggered;

        public void SetStoreContext(bool inRange, string storeName, bool isOpen, int balance = 0, string inventorySummary = null, string statusMessage = null)
        {
            if (actionButtons.TryGetValue("store", out GameObject storeButton))
                storeButton.SetActive(inRange);
            if (actionLabels.TryGetValue("store", out TextMeshProUGUI storeLabel))
                storeLabel.text = isOpen ? "CLOSE STORE" : "ENTER STORE";
            if (storePanel != null) storePanel.SetActive(isOpen);
            if (storePanelTitle != null) storePanelTitle.text = storeName ?? "CONVENIENCE STORE";
            if (storePanelDetails != null)
                storePanelDetails.text = "COUNTY CREDITS: " + balance +
                    "\nINVENTORY: " + (inventorySummary ?? "Inventory empty") +
                    "\n" + (string.IsNullOrWhiteSpace(statusMessage)
                        ? "Select an item below. Fictional in-game currency only."
                        : statusMessage);
        }

        public void SetVehicleServiceContext(bool inRange, bool isOpen, int fuel, int condition,
            int balance, string statusMessage)
        {
            if (actionButtons.TryGetValue("vehicle_service_toggle", out GameObject serviceButton))
                serviceButton.SetActive(inRange);
            if (actionLabels.TryGetValue("vehicle_service_toggle", out TextMeshProUGUI serviceLabel))
                serviceLabel.text = isOpen && !string.IsNullOrWhiteSpace(statusMessage)
                    ? statusMessage
                    : isOpen ? "CLOSE SERVICE  |  " + balance + " CC" : "AUTO SERVICE  |  " + balance + " CC";
            if (actionButtons.TryGetValue("vehicle_service_refuel", out GameObject refuelButton))
                refuelButton.SetActive(inRange && isOpen);
            if (actionButtons.TryGetValue("vehicle_service_repair", out GameObject repairButton))
                repairButton.SetActive(inRange && isOpen);
            if (actionLabels.TryGetValue("vehicle_service_refuel", out TextMeshProUGUI refuelLabel))
                refuelLabel.text = fuel >= 100 ? "FUEL FULL" : "REFUEL +20%  |  10 CC";
            if (actionLabels.TryGetValue("vehicle_service_repair", out TextMeshProUGUI repairLabel))
                repairLabel.text = condition >= 100 ? "CONDITION FULL" : "REPAIR +20%  |  25 CC";
        }

        public void SetEmergencyContext(bool visible, bool enabled)
        {
            if (actionButtons.TryGetValue("emergency_lights", out GameObject lightButton))
                lightButton.SetActive(visible);
            if (actionLabels.TryGetValue("emergency_lights", out TextMeshProUGUI lightLabel))
                lightLabel.text = enabled ? "EMERGENCY LIGHTS | ON" : "EMERGENCY LIGHTS | OFF";
        }

        public void SetGarageContext(bool inRange, bool canSpawn, bool hasSpawnedVehicle, string status)
        {
            if (actionButtons.TryGetValue("vehicle_garage_status", out GameObject garageButton))
            {
                garageButton.SetActive(inRange);
                Button button = garageButton.GetComponent<Button>();
                if (button != null) button.interactable = canSpawn;
            }
            if (actionLabels.TryGetValue("vehicle_garage_status", out TextMeshProUGUI garageLabel))
                garageLabel.text = canSpawn ? "SPAWN VEHICLE" :
                    "GARAGE | " + (string.IsNullOrWhiteSpace(status) ? "UNAVAILABLE" : status);
            if (actionButtons.TryGetValue("vehicle_garage_return", out GameObject returnButton))
                returnButton.SetActive(inRange && hasSpawnedVehicle);
        }

        public void SetHomeContext(bool available, bool inside, string homeName)
        {
            if (actionButtons.TryGetValue("home", out GameObject homeButton))
                homeButton.SetActive(available);
            if (actionLabels.TryGetValue("home", out TextMeshProUGUI homeLabel))
                homeLabel.text = inside ? "HOME" : "ENTER HOME";
            if (actionButtons.TryGetValue("storage", out GameObject storageButton))
                storageButton.SetActive(inside && available);
        }

        public void SetWardrobeContext(bool available, bool visible, string uniform, string shirt, string headwear)
        {
            if (actionButtons.TryGetValue("wardrobe", out GameObject wardrobeButton))
                wardrobeButton.SetActive(available);
            if (wardrobePanel == null) return;
            wardrobePanel.SetActive(visible);
            if (!visible) return;
            if (wardrobeLabels.TryGetValue("uniform", out TextMeshProUGUI uniformLabel))
                uniformLabel.text = "UNIFORM  |  " + (uniform ?? "Not selected");
            if (wardrobeLabels.TryGetValue("shirt", out TextMeshProUGUI shirtLabel))
                shirtLabel.text = "SHIRT  |  " + (shirt ?? "Not selected");
            if (wardrobeLabels.TryGetValue("headwear", out TextMeshProUGUI headwearLabel))
                headwearLabel.text = "HEADWEAR  |  " + (headwear ?? "Not selected");
        }

        public void SetRestContext(bool available)
        {
            if (actionButtons.TryGetValue("rest", out GameObject restButton))
                restButton.SetActive(available);
        }

        public void SetHomeStorageContext(bool visible, string inventorySummary, string storageSummary,
            string needsSummary, string statusMessage, string[] itemCaptions)
        {
            if (homeStoragePanel == null) return;
            homeStoragePanel.SetActive(visible);
            if (!visible) return;
            if (homeStorageDetails != null)
                homeStorageDetails.text = "POCKET INVENTORY: " + (inventorySummary ?? "Empty") +
                    "\nHOME STORAGE: " + (storageSummary ?? "Empty") +
                    "\n" + (needsSummary ?? "NEEDS UNAVAILABLE") +
                    "\n" + (string.IsNullOrWhiteSpace(statusMessage)
                        ? "Tap an item to transfer one unit, or use water/snack. Local inventory only."
                        : statusMessage);
            string[] ids = { "water", "snack", "first_aid", "batteries" };
            for (int i = 0; i < ids.Length; i++)
                if (homeStorageLabels.TryGetValue(ids[i], out TextMeshProUGUI label) &&
                    itemCaptions != null && i < itemCaptions.Length)
                    label.text = itemCaptions[i];
        }

        public void SetSettingsContext(bool visible, string quality, string frameRate, string performance, string saveStatus = null)
        {
            if (settingsPanel == null) return;
            settingsVisible = visible;
            if (canvas != null) canvas.enabled = true;
            settingsPanel.SetActive(visible);
            if (!visible) return;
            if (settingsQualityStatus != null) settingsQualityStatus.text = quality ?? "GRAPHICS SETTINGS";
            if (settingsFrameRateStatus != null) settingsFrameRateStatus.text = frameRate ?? "FRAME RATE";
            if (settingsPerformanceStatus != null) settingsPerformanceStatus.text = performance ?? "LIVE PERFORMANCE";
            if (settingsSaveStatus != null) settingsSaveStatus.text = saveStatus ?? LocalSaveDiagnostics.Summary;
        }

        public void SetTransportContext(bool visible, string details, bool canBook)
        {
            if (transportPanel == null) return;
            transportPanel.SetActive(visible);
            if (!visible) return;
            if (transportDetails != null) transportDetails.text = details ?? "PRISONER TRANSPORT";
            if (transportButton != null)
            {
                transportButton.gameObject.SetActive(canBook);
                TextMeshProUGUI label = transportButton.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null) label.text = "BOOK INTAKE";
            }
        }

        public void SetTrafficContext(bool visible, string header, string details, string[] visibleActions)
        {
            if (trafficPanel == null) return;
            trafficPanel.SetActive(visible);
            if (!visible) return;
            if (trafficHeader != null) trafficHeader.text = header ?? "TRAFFIC STOP";
            if (trafficDetails != null) trafficDetails.text = details ?? string.Empty;
            foreach (KeyValuePair<string, Button> pair in trafficButtons)
                pair.Value.gameObject.SetActive(false);
            if (visibleActions == null) return;
            for (int i = 0; i < visibleActions.Length; i++)
            {
                if (!trafficButtons.TryGetValue(visibleActions[i], out Button button)) continue;
                RectTransform rect = button.GetComponent<RectTransform>();
                int column = i % 2;
                int row = i / 2;
                float xMin = .04f + column * .48f;
                float xMax = xMin + .44f;
                float yMax = .48f - row * .09f;
                rect.anchorMin = new Vector2(xMin, yMax - .08f);
                rect.anchorMax = new Vector2(xMax, yMax);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                button.gameObject.SetActive(true);
            }
        }

        public void SetCivilianContext(bool visible, string personName, bool canArrest)
        {
            if (civilianPanel == null) return;
            civilianPanel.SetActive(visible);
            if (civilianHeader != null)
                civilianHeader.text = string.IsNullOrEmpty(personName) ? "CIVILIAN CONTACT" : "NEARBY: " + personName;
            if (contextButtons.TryGetValue("civilian_arrest", out Button arrestButton))
                arrestButton.interactable = canArrest;
        }

        public void SetHudState(bool onDuty, bool inVehicle)
        {
            SetActionLabel("vehicle", inVehicle ? "EXIT VEHICLE" : "ENTER VEHICLE");
            SetActionLabel("duty", onDuty ? "GO OFF DUTY" : "GO ON DUTY");
            SetStatus("MARION COUNTY SHERIFF  |  " + (onDuty ? "ON DUTY" : "OFF DUTY"));
        }

        private void SetStatus(string value)
        {
            if (actionLabels.TryGetValue("status", out TextMeshProUGUI label) && label.text != value)
                label.text = value;
        }

        private void SetActionLabel(string id, string value)
        {
            if (actionLabels.TryGetValue(id, out TextMeshProUGUI label) && label.text != value)
                label.text = value;
        }

        private void Awake()
        {
            Build();
            SetVehicleMode(false);
        }

        private void OnDisable() { ReleaseAll(); }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) ReleaseAll();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) ReleaseAll();
        }

        private void Update()
        {
            ApplySafeArea();
        }

        public void SetVehicleMode(bool enabled)
        {
            vehicleMode = enabled;
            ReleaseAll();
            foreach (KeyValuePair<string, MobileHoldButton> pair in buttons)
                pair.Value.gameObject.SetActive(IsVehicleControl(pair.Key) == vehicleMode);
        }

        public void SetControlsVisible(bool visible)
        {
            if (canvas != null) canvas.enabled = true;
            if (safeRoot == null) return;
            if (!visible)
            {
                if (visibilityBeforeModal.Count > 0) return;
                ReleaseAll();
                for (int i = 0; i < safeRoot.childCount; i++)
                {
                    GameObject child = safeRoot.GetChild(i).gameObject;
                    visibilityBeforeModal[child] = child.activeSelf;
                    child.SetActive(false);
                }
                return;
            }

            foreach (KeyValuePair<GameObject, bool> pair in visibilityBeforeModal)
                if (pair.Key != null) pair.Key.SetActive(pair.Value);
            visibilityBeforeModal.Clear();
        }

        public void ReleaseAll()
        {
            foreach (MobileHoldButton button in buttons.Values)
                if (button != null) button.Release();
        }

        private bool IsVehicleControl(string id)
        {
            return id == "steer_left" || id == "steer_right" || id == "gas" || id == "brake";
        }

        private void Build()
        {
            if (EventSystem.current == null)
            {
                GameObject eventSystemObject = new GameObject("Gameplay Event System",
                    typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystemObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            else if (EventSystem.current.GetComponent<BaseInputModule>() == null)
            {
                EventSystem.current.gameObject.AddComponent<InputSystemUIInputModule>()
                    .AssignDefaultActions();
            }

            GameObject canvasObject = new GameObject("Gameplay Touch Canvas", typeof(RectTransform),
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(844f, 390f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject safeObject = new GameObject("Gameplay Touch Safe Area", typeof(RectTransform));
            safeObject.transform.SetParent(canvasObject.transform, false);
            safeRoot = safeObject.GetComponent<RectTransform>();
            ApplySafeArea();

            // Foot controls occupy the lower-left; sprint is separated on the lower-right.
            AddButton("move_left", "◀", new Vector2(.025f,.055f), new Vector2(.13f,.22f));
            AddButton("move_right", "▶", new Vector2(.285f,.055f), new Vector2(.39f,.22f));
            AddButton("move_up", "▲", new Vector2(.155f,.23f), new Vector2(.26f,.395f));
            AddButton("move_down", "▼", new Vector2(.155f,.055f), new Vector2(.26f,.22f));
            AddButton("sprint", "SPRINT", new Vector2(.30f,.25f), new Vector2(.46f,.40f));

            // Vehicle steering remains on the left; accelerator and brake are on the right.
            AddButton("steer_left", "LEFT", new Vector2(.025f,.055f), new Vector2(.15f,.22f));
            AddButton("steer_right", "RIGHT", new Vector2(.17f,.055f), new Vector2(.295f,.22f));
            AddButton("gas", "GAS", new Vector2(.84f,.12f), new Vector2(.975f,.30f));
            AddButton("brake", "BRAKE\nREV", new Vector2(.84f,.32f), new Vector2(.975f,.46f));

            AddActionButton("vehicle", "ENTER VEHICLE", new Vector2(.84f,.84f), new Vector2(.975f,.95f));
            AddActionButton("duty", "GO ON DUTY", new Vector2(.84f,.71f), new Vector2(.975f,.82f));
            AddActionButton("camera", "CAMERA", new Vector2(.84f,.58f), new Vector2(.975f,.69f));
            AddActionButton("settings", "SETTINGS", new Vector2(.84f,.48f), new Vector2(.975f,.59f));
            AddActionButton("store", "ENTER STORE", new Vector2(.84f,.36f), new Vector2(.975f,.47f));
            AddActionButton("home", "ENTER HOME", new Vector2(.84f,.23f), new Vector2(.975f,.34f));
            AddActionButton("storage", "STORAGE", new Vector2(.68f,.23f), new Vector2(.82f,.34f));
            AddActionButton("wardrobe", "WARDROBE", new Vector2(.68f,.10f), new Vector2(.82f,.21f));
            AddActionButton("rest", "REST 8 HOURS", new Vector2(.84f,.10f), new Vector2(.975f,.21f));
            AddActionButton("vehicle_garage_status", "GARAGE", new Vector2(.68f,.74f), new Vector2(.82f,.85f));
            AddActionButton("emergency_lights", "EMERGENCY LIGHTS", new Vector2(.68f,.74f), new Vector2(.82f,.85f));
            AddActionButton("vehicle_garage_return", "RETURN VEHICLE", new Vector2(.68f,.86f), new Vector2(.82f,.96f));
            AddActionButton("vehicle_service_toggle", "VEHICLE SERVICE", new Vector2(.68f,.36f), new Vector2(.82f,.47f));
            AddActionButton("vehicle_service_refuel", "REFUEL 20%  |  10 CC", new Vector2(.68f,.48f), new Vector2(.82f,.59f));
            AddActionButton("vehicle_service_repair", "REPAIR 20%  |  25 CC", new Vector2(.68f,.60f), new Vector2(.82f,.71f));
            AddStatusLabel();
            BuildCivilianPanel();
            BuildTrafficPanel();
            BuildTransportPanel();
            BuildStorePanel();
            BuildHomeStoragePanel();
            BuildWardrobePanel();
            BuildSettingsPanel();
        }


        private void BuildStorePanel()
        {
            storePanel = new GameObject("Convenience Store Panel", typeof(RectTransform), typeof(Image));
            storePanel.transform.SetParent(safeRoot, false);
            RectTransform panelRect = storePanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(.22f,.18f);
            panelRect.anchorMax = new Vector2(.78f,.82f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            storePanel.GetComponent<Image>().color = new Color(.025f,.045f,.055f,.96f);

            GameObject titleObject = new GameObject("Store Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleObject.transform.SetParent(storePanel.transform, false);
            RectTransform titleRect = titleObject.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(.06f,.83f);
            titleRect.anchorMax = new Vector2(.94f,.97f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            storePanelTitle = titleObject.GetComponent<TextMeshProUGUI>();
            storePanelTitle.text = "OCALA QUICK STOP";
            storePanelTitle.fontSize = 26f;
            storePanelTitle.enableAutoSizing = true;
            storePanelTitle.fontSizeMin = 14f;
            storePanelTitle.fontSizeMax = 26f;
            storePanelTitle.fontStyle = FontStyles.Bold;
            storePanelTitle.alignment = TextAlignmentOptions.Center;
            storePanelTitle.color = Color.white;
            storePanelTitle.raycastTarget = false;

            GameObject detailsObject = new GameObject("Store Details", typeof(RectTransform), typeof(TextMeshProUGUI));
            detailsObject.transform.SetParent(storePanel.transform, false);
            RectTransform detailsRect = detailsObject.GetComponent<RectTransform>();
            detailsRect.anchorMin = new Vector2(.08f,.67f);
            detailsRect.anchorMax = new Vector2(.92f,.81f);
            detailsRect.offsetMin = Vector2.zero;
            detailsRect.offsetMax = Vector2.zero;
            storePanelDetails = detailsObject.GetComponent<TextMeshProUGUI>();
            storePanelDetails.text = "WELCOME";
            storePanelDetails.fontSize = 22f;
            storePanelDetails.enableAutoSizing = true;
            storePanelDetails.fontSizeMin = 12f;
            storePanelDetails.fontSizeMax = 22f;
            storePanelDetails.alignment = TextAlignmentOptions.Center;
            storePanelDetails.color = Color.white;
            storePanelDetails.raycastTarget = false;

            GameObject closeObject = new GameObject("Close Store", typeof(RectTransform), typeof(Image), typeof(Button));
            closeObject.transform.SetParent(storePanel.transform, false);
            RectTransform closeRect = closeObject.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(.32f,.06f);
            closeRect.anchorMax = new Vector2(.68f,.2f);
            closeRect.offsetMin = Vector2.zero;
            closeRect.offsetMax = Vector2.zero;
            Image closeImage = closeObject.GetComponent<Image>();
            closeImage.color = new Color(.12f,.18f,.2f,1f);
            Button closeButton = closeObject.GetComponent<Button>();
            closeButton.targetGraphic = closeImage;
            closeButton.onClick.AddListener(() => ActionTriggered?.Invoke("store_close"));

            GameObject closeLabelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            closeLabelObject.transform.SetParent(closeObject.transform, false);
            RectTransform closeLabelRect = closeLabelObject.GetComponent<RectTransform>();
            closeLabelRect.anchorMin = Vector2.zero;
            closeLabelRect.anchorMax = Vector2.one;
            closeLabelRect.offsetMin = Vector2.zero;
            closeLabelRect.offsetMax = Vector2.zero;
            TextMeshProUGUI closeLabel = closeLabelObject.GetComponent<TextMeshProUGUI>();
            closeLabel.text = "CLOSE";
            closeLabel.fontSize = 20f;
            closeLabel.alignment = TextAlignmentOptions.Center;
            closeLabel.color = Color.white;
            closeLabel.raycastTarget = false;

            CreateStoreProductButton("store_buy_water", "WATER  |  2 CC", new Vector2(.07f,.46f), new Vector2(.48f,.62f));
            CreateStoreProductButton("store_buy_snack", "SNACK  |  3 CC", new Vector2(.52f,.46f), new Vector2(.93f,.62f));
            CreateStoreProductButton("store_buy_first_aid", "FIRST AID  |  25 CC", new Vector2(.07f,.27f), new Vector2(.48f,.43f));
            CreateStoreProductButton("store_buy_batteries", "BATTERIES  |  5 CC", new Vector2(.52f,.27f), new Vector2(.93f,.43f));
            storePanel.SetActive(false);
        }

        private void BuildHomeStoragePanel()
        {
            homeStoragePanel = new GameObject("Home Storage Panel", typeof(RectTransform), typeof(Image));
            homeStoragePanel.transform.SetParent(safeRoot, false);
            RectTransform panel = homeStoragePanel.GetComponent<RectTransform>();
            panel.anchorMin = new Vector2(.12f,.12f);
            panel.anchorMax = new Vector2(.88f,.88f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;
            homeStoragePanel.GetComponent<Image>().color = new Color(.025f,.045f,.055f,.97f);

            CreateHomeStorageLabel("HOME STORAGE", new Vector2(.05f,.84f), new Vector2(.95f,.97f), 23f, null);
            CreateHomeStorageLabel("POCKET INVENTORY / HOME STORAGE", new Vector2(.06f,.65f), new Vector2(.94f,.82f), 16f, out homeStorageDetails);

            CreateHomeStorageButton("home_storage_water", "WATER", "water", new Vector2(.05f,.49f), new Vector2(.48f,.63f));
            CreateHomeStorageButton("home_storage_snack", "SNACK", "snack", new Vector2(.52f,.49f), new Vector2(.95f,.63f));
            CreateHomeStorageButton("home_storage_first_aid", "FIRST AID", "first_aid", new Vector2(.05f,.33f), new Vector2(.48f,.47f));
            CreateHomeStorageButton("home_storage_batteries", "BATTERIES", "batteries", new Vector2(.52f,.33f), new Vector2(.95f,.47f));
            CreateHomeStorageButton("home_use_water", "USE WATER", null, new Vector2(.05f,.17f), new Vector2(.48f,.29f));
            CreateHomeStorageButton("home_use_snack", "USE SNACK", null, new Vector2(.52f,.17f), new Vector2(.95f,.29f));
            CreateHomeStorageButton("home_storage_close", "CLOSE", null, new Vector2(.05f,.03f), new Vector2(.46f,.14f));
            CreateHomeStorageButton("home_exit", "EXIT HOME", null, new Vector2(.54f,.03f), new Vector2(.95f,.14f));
            homeStoragePanel.SetActive(false);
        }

        private void BuildWardrobePanel()
        {
            wardrobePanel = new GameObject("Home Wardrobe Panel", typeof(RectTransform), typeof(Image));
            wardrobePanel.transform.SetParent(safeRoot, false);
            RectTransform panel = wardrobePanel.GetComponent<RectTransform>();
            panel.anchorMin = new Vector2(.18f,.18f);
            panel.anchorMax = new Vector2(.82f,.82f);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;
            wardrobePanel.GetComponent<Image>().color = new Color(.025f,.045f,.055f,.97f);

            CreateWardrobeLabel("WARDROBE", new Vector2(.05f,.84f), new Vector2(.95f,.97f), 23f, null);
            CreateWardrobeButton("wardrobe_uniform", "UNIFORM", "uniform", new Vector2(.06f,.62f), new Vector2(.94f,.78f));
            CreateWardrobeButton("wardrobe_shirt", "SHIRT", "shirt", new Vector2(.06f,.42f), new Vector2(.94f,.58f));
            CreateWardrobeButton("wardrobe_headwear", "HEADWEAR", "headwear", new Vector2(.06f,.22f), new Vector2(.94f,.38f));
            CreateWardrobeButton("wardrobe_close", "CLOSE", null, new Vector2(.3f,.04f), new Vector2(.7f,.17f));
            wardrobePanel.SetActive(false);
        }

        private void CreateWardrobeLabel(string value, Vector2 anchorMin, Vector2 anchorMax,
            float fontSize, TextMeshProUGUI ignored)
        {
            GameObject obj = new GameObject("Wardrobe Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(wardrobePanel.transform, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(4f,2f);
            rect.offsetMax = new Vector2(-4f,-2f);
            TextMeshProUGUI label = obj.GetComponent<TextMeshProUGUI>();
            label.text = value;
            label.fontSize = fontSize;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9f;
            label.fontSizeMax = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void CreateWardrobeButton(string action, string caption, string labelId,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject obj = new GameObject(action, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(wardrobePanel.transform, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = obj.GetComponent<Image>();
            image.color = new Color(.1f,.16f,.18f,1f);
            Button button = obj.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(action));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(obj.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(3f,3f);
            labelRect.offsetMax = new Vector2(-3f,-3f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.fontSize = 16f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8f;
            label.fontSizeMax = 16f;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            if (!string.IsNullOrEmpty(labelId)) wardrobeLabels[labelId] = label;
        }

        private void CreateHomeStorageLabel(string value, Vector2 anchorMin, Vector2 anchorMax,
            float fontSize, out TextMeshProUGUI label)
        {
            GameObject obj = new GameObject("Home Storage Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(homeStoragePanel.transform, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(4f,2f);
            rect.offsetMax = new Vector2(-4f,-2f);
            label = obj.GetComponent<TextMeshProUGUI>();
            label.text = value;
            label.fontSize = fontSize;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9f;
            label.fontSizeMax = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void CreateHomeStorageLabel(string value, Vector2 anchorMin, Vector2 anchorMax,
            float fontSize, TextMeshProUGUI ignored)
        {
            CreateHomeStorageLabel(value, anchorMin, anchorMax, fontSize, out _);
        }

        private void CreateHomeStorageButton(string action, string caption, string labelId,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject obj = new GameObject(action, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(homeStoragePanel.transform, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = obj.GetComponent<Image>();
            image.color = new Color(.1f,.16f,.18f,1f);
            Button button = obj.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(action));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(obj.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(3f,3f);
            labelRect.offsetMax = new Vector2(-3f,-3f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.fontSize = 16f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8f;
            label.fontSizeMax = 16f;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            if (!string.IsNullOrEmpty(labelId)) homeStorageLabels[labelId] = label;
        }

        private void CreateStoreProductButton(string action, string caption, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("Store Product " + action,
                typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(storePanel.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.1f,.16f,.18f,1f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(action));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(3,3);
            labelRect.offsetMax = new Vector2(-3,-3);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.fontSize = 17f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9f;
            label.fontSizeMax = 17f;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void BuildSettingsPanel()
        {
            settingsPanel = new GameObject("Settings Panel", typeof(RectTransform), typeof(Image));
            settingsPanel.transform.SetParent(safeRoot, false);
            RectTransform panelRect = settingsPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(.04f, .02f);
            panelRect.anchorMax = new Vector2(.96f, .98f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            settingsPanel.GetComponent<Image>().color = new Color(.018f, .028f, .04f, .97f);

            CreateSettingsLabel("Title", "GAME SETTINGS", new Vector2(.04f,.88f), new Vector2(.96f,.98f), 19f, out _);
            CreateSettingsLabel("Graphics Heading", "GRAPHICS QUALITY", new Vector2(.05f,.75f), new Vector2(.95f,.85f), 14f, out settingsQualityStatus);
            CreateSettingsButton("quality_performance", "PERFORMANCE", new Vector2(.05f,.60f), new Vector2(.34f,.73f));
            CreateSettingsButton("quality_balanced", "BALANCED", new Vector2(.355f,.60f), new Vector2(.645f,.73f));
            CreateSettingsButton("quality_high", "HIGH", new Vector2(.66f,.60f), new Vector2(.95f,.73f));

            CreateSettingsLabel("Frame Rate Heading", "FRAME RATE", new Vector2(.05f,.49f), new Vector2(.95f,.59f), 14f, out settingsFrameRateStatus);
            CreateSettingsButton("fps_30", "30 FPS", new Vector2(.05f,.34f), new Vector2(.48f,.45f));
            CreateSettingsButton("fps_60", "60 FPS", new Vector2(.52f,.34f), new Vector2(.95f,.45f));
            CreateSettingsButton("fps_120", "120 FPS", new Vector2(.05f,.20f), new Vector2(.48f,.31f));
            CreateSettingsButton("fps_unlimited", "UNLIMITED", new Vector2(.52f,.20f), new Vector2(.95f,.31f));

            CreateSettingsLabel("Save Diagnostics", "SAVE CHECK: WAITING FOR DATA", new Vector2(.04f,.155f), new Vector2(.96f,.195f), 9f, out settingsSaveStatus);
            CreateSettingsLabel("Performance Readout", "LIVE: Measuring frame performance...", new Vector2(.05f,.06f), new Vector2(.68f,.16f), 11f, out settingsPerformanceStatus);
            CreateSettingsButton("settings_close", "CLOSE", new Vector2(.72f,.06f), new Vector2(.95f,.16f));
            settingsPanel.SetActive(false);
        }

        private void CreateSettingsLabel(string objectName, string value, Vector2 anchorMin,
            Vector2 anchorMax, float fontSize, out TextMeshProUGUI label)
        {
            GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(settingsPanel.transform, false);
            RectTransform rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(3f,2f);
            rect.offsetMax = new Vector2(-3f,-2f);
            label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = value;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = fontSize;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9f;
            label.fontSizeMax = fontSize;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void CreateSettingsButton(string action, string caption, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("Settings " + action, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(settingsPanel.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.07f,.105f,.135f,.98f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(action));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(2f,2f);
            labelRect.offsetMax = new Vector2(-2f,-2f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 12f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8f;
            label.fontSizeMax = 12f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void BuildTransportPanel()
        {
            transportPanel = new GameObject("Prisoner Transport Panel", typeof(RectTransform), typeof(Image));
            transportPanel.transform.SetParent(safeRoot, false);
            RectTransform panelRect = transportPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(.47f, .24f);
            panelRect.anchorMax = new Vector2(.82f, .36f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            transportPanel.GetComponent<Image>().color = new Color(.025f, .04f, .055f, .92f);

            GameObject detailObject = new GameObject("Transport Details", typeof(RectTransform), typeof(TextMeshProUGUI));
            detailObject.transform.SetParent(transportPanel.transform, false);
            RectTransform detailRect = detailObject.GetComponent<RectTransform>();
            detailRect.anchorMin = new Vector2(.03f, .05f);
            detailRect.anchorMax = new Vector2(.62f, .95f);
            detailRect.offsetMin = new Vector2(3f, 2f);
            detailRect.offsetMax = new Vector2(-3f, -2f);
            transportDetails = detailObject.GetComponent<TextMeshProUGUI>();
            transportDetails.text = "PRISONER TRANSPORT";
            transportDetails.fontSize = 13f;
            transportDetails.enableAutoSizing = true;
            transportDetails.fontSizeMin = 8f;
            transportDetails.fontSizeMax = 13f;
            transportDetails.fontStyle = FontStyles.Bold;
            transportDetails.color = Color.white;
            transportDetails.alignment = TextAlignmentOptions.Center;
            transportDetails.raycastTarget = false;

            GameObject buttonObject = new GameObject("Book Intake", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(transportPanel.transform, false);
            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(.65f, .08f);
            buttonRect.anchorMax = new Vector2(.97f, .92f);
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;
            Image buttonImage = buttonObject.GetComponent<Image>();
            buttonImage.color = new Color(.08f, .12f, .15f, .98f);
            transportButton = buttonObject.GetComponent<Button>();
            transportButton.targetGraphic = buttonImage;
            transportButton.onClick.AddListener(() => ActionTriggered?.Invoke("transport_book"));

            GameObject buttonLabelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            buttonLabelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform buttonLabelRect = buttonLabelObject.GetComponent<RectTransform>();
            buttonLabelRect.anchorMin = Vector2.zero;
            buttonLabelRect.anchorMax = Vector2.one;
            buttonLabelRect.offsetMin = new Vector2(2f, 2f);
            buttonLabelRect.offsetMax = new Vector2(-2f, -2f);
            TextMeshProUGUI buttonLabel = buttonLabelObject.GetComponent<TextMeshProUGUI>();
            buttonLabel.text = "BOOK INTAKE";
            buttonLabel.alignment = TextAlignmentOptions.Center;
            buttonLabel.fontSize = 11f;
            buttonLabel.enableAutoSizing = true;
            buttonLabel.fontSizeMin = 8f;
            buttonLabel.fontSizeMax = 11f;
            buttonLabel.fontStyle = FontStyles.Bold;
            buttonLabel.color = Color.white;
            buttonLabel.raycastTarget = false;
            transportPanel.SetActive(false);
        }

        private void BuildTrafficPanel()
        {
            trafficPanel = new GameObject("Traffic Stop Panel", typeof(RectTransform), typeof(Image));
            trafficPanel.transform.SetParent(safeRoot, false);
            RectTransform panelRect = trafficPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(.025f, .22f);
            panelRect.anchorMax = new Vector2(.43f, .90f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            trafficPanel.GetComponent<Image>().color = new Color(.025f, .04f, .055f, .91f);

            trafficHeader = AddTrafficText("Traffic Header", new Vector2(.04f,.85f), new Vector2(.96f,.98f), 15f, true);
            trafficDetails = AddTrafficText("Traffic Details", new Vector2(.04f,.50f), new Vector2(.96f,.83f), 12f, false);
            trafficDetails.alignment = TextAlignmentOptions.TopLeft;

            string[] ids = { "traffic_pull_over", "traffic_calm", "traffic_firm", "traffic_license",
                "traffic_registration", "traffic_insurance", "traffic_warning", "traffic_citation", "traffic_end" };
            string[] captions = { "PULL OVER", "CALM APPROACH", "FIRM APPROACH", "CHECK LICENSE",
                "CHECK REG", "CHECK INSURANCE", "WARNING", "CITATION", "END / CANCEL STOP" };
            for (int i = 0; i < ids.Length; i++)
            {
                int column = i % 2;
                int row = i / 2;
                float xMin = .04f + column * .48f;
                float xMax = xMin + .44f;
                float yMax = .48f - row * .09f;
                float yMin = yMax - .08f;
                AddTrafficButton(ids[i], captions[i], new Vector2(xMin,yMin), new Vector2(xMax,yMax));
            }
            trafficPanel.SetActive(false);
        }

        private TextMeshProUGUI AddTrafficText(string objectName, Vector2 anchorMin, Vector2 anchorMax,
            float fontSize, bool centered)
        {
            GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(trafficPanel.transform, false);
            RectTransform rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(3f,2f);
            rect.offsetMax = new Vector2(-3f,-2f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8f;
            label.fontSizeMax = fontSize;
            label.fontStyle = centered ? FontStyles.Bold : FontStyles.Normal;
            label.alignment = centered ? TextAlignmentOptions.Center : TextAlignmentOptions.TopLeft;
            label.color = Color.white;
            label.raycastTarget = false;
            return label;
        }

        private void AddTrafficButton(string id, string caption, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("Traffic Action " + id, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(trafficPanel.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.08f, .12f, .15f, .98f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(id));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(2f,2f);
            labelRect.offsetMax = new Vector2(-2f,-2f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 11f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 7f;
            label.fontSizeMax = 11f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            trafficButtons.Add(id, button);
        }

        private void BuildCivilianPanel()
        {
            civilianPanel = new GameObject("Civilian Interaction Panel", typeof(RectTransform), typeof(Image));
            civilianPanel.transform.SetParent(safeRoot, false);
            RectTransform panelRect = civilianPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(.47f, .40f);
            panelRect.anchorMax = new Vector2(.82f, .88f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            civilianPanel.GetComponent<Image>().color = new Color(.025f, .04f, .055f, .88f);

            GameObject headerObject = new GameObject("Civilian Contact Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            headerObject.transform.SetParent(civilianPanel.transform, false);
            RectTransform headerRect = headerObject.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(.03f, .82f);
            headerRect.anchorMax = new Vector2(.97f, .98f);
            headerRect.offsetMin = Vector2.zero;
            headerRect.offsetMax = Vector2.zero;
            civilianHeader = headerObject.GetComponent<TextMeshProUGUI>();
            civilianHeader.text = "CIVILIAN CONTACT";
            civilianHeader.fontSize = 15f;
            civilianHeader.enableAutoSizing = true;
            civilianHeader.fontSizeMin = 9f;
            civilianHeader.fontSizeMax = 15f;
            civilianHeader.fontStyle = FontStyles.Bold;
            civilianHeader.color = Color.white;
            civilianHeader.alignment = TextAlignmentOptions.Center;
            civilianHeader.raycastTarget = false;

            string[] ids = { "civilian_greet", "civilian_questions", "civilian_id", "civilian_warn",
                "civilian_cite", "civilian_detain", "civilian_arrest", "civilian_release" };
            string[] captions = { "GREET", "QUESTIONS", "ID", "WARN", "CITE", "DETAIN", "ARREST", "RELEASE" };
            for (int i = 0; i < ids.Length; i++)
            {
                int column = i % 2;
                int row = i / 2;
                float xMin = .035f + column * .49f;
                float xMax = xMin + .455f;
                float yMax = .79f - row * .19f;
                float yMin = yMax - .16f;
                AddContextButton(ids[i], captions[i], new Vector2(xMin, yMin), new Vector2(xMax, yMax));
            }
            civilianPanel.SetActive(false);
        }

        private void AddContextButton(string id, string caption, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("Context Action " + id, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(civilianPanel.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.08f, .12f, .15f, .98f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(id));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(2f, 2f);
            labelRect.offsetMax = new Vector2(-2f, -2f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 13f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8f;
            label.fontSizeMax = 13f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            contextButtons.Add(id, button);
        }

        private void AddStatusLabel()
        {
            GameObject labelObject = new GameObject("Deputy Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(safeRoot, false);
            RectTransform rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.025f,.90f);
            rect.anchorMax = new Vector2(.70f,.98f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = "MARION COUNTY SHERIFF  |  OFF DUTY";
            label.fontSize = 17f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9f;
            label.fontSizeMax = 17f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            actionLabels.Add("status", label);
        }

        private void AddActionButton(string id, string caption, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("HUD Action " + id, typeof(RectTransform),
                typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(safeRoot, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.055f,.075f,.095f,.88f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ActionTriggered?.Invoke(id));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(3f,3f);
            labelRect.offsetMax = new Vector2(-3f,-3f);
            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = caption;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 15f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 7f;
            label.fontSizeMax = 15f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
            label.raycastTarget = false;
            actionLabels.Add(id, label);
            actionButtons.Add(id, buttonObject);
        }

        private void AddButton(string id, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = new GameObject("Touch " + id, typeof(RectTransform),
                typeof(Image), typeof(MobileHoldButton));
            buttonObject.transform.SetParent(safeRoot, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.055f,.075f,.095f,.78f);
            image.raycastTarget = true;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(3f,3f);
            labelRect.offsetMax = new Vector2(-3f,-3f);
            TextMeshProUGUI text = labelObject.GetComponent<TextMeshProUGUI>();
            text.text = label;
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 17f;
            text.fontStyle = FontStyles.Bold;
            text.color = Color.white;
            text.raycastTarget = false;

            MobileHoldButton hold = buttonObject.GetComponent<MobileHoldButton>();
            hold.controlId = id;
            hold.changed = (control, pressed) => ControlChanged?.Invoke(control, pressed);
            buttons.Add(id, hold);
        }

        private void ApplySafeArea()
        {
            if (safeRoot == null || Screen.width <= 0 || Screen.height <= 0) return;
            Rect safe = Screen.safeArea;
            if (safe == lastSafeArea) return;
            lastSafeArea = safe;
            safeRoot.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            safeRoot.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            safeRoot.offsetMin = Vector2.zero;
            safeRoot.offsetMax = Vector2.zero;
        }
    }

    public sealed class MobileHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public string controlId;
        public Action<string, bool> changed;
        private bool held;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (held) return;
            held = true;
            changed?.Invoke(controlId, true);
        }

        public void OnPointerUp(PointerEventData eventData) { Release(); }
        public void OnPointerExit(PointerEventData eventData) { Release(); }
        private void OnDisable() { Release(); }

        public void Release()
        {
            if (!held) return;
            held = false;
            changed?.Invoke(controlId, false);
        }
    }
}
