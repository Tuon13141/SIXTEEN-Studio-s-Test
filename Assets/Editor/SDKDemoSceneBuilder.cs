using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SixteenStudio.SDKIntegration.AdMob;
using SixteenStudio.SDKIntegration.AppLovin;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.Firebase;
using SixteenStudio.SDKIntegration.IAP;
using SixteenStudio.SDKIntegration.ScriptableObjects;
using SixteenStudio.SDKIntegration.UI;

namespace SixteenStudio.SDKIntegration.Editor
{
    public static class SDKDemoSceneBuilder
    {
        private const string SceneDirectory = "Assets/Scenes";
        private const string ScenePath = "Assets/Scenes/SDKIntegrationDemo.unity";
        private const string ConfigPath = "Assets/ScriptableObjects/SDKConfig.asset";

        // Modern Visual Palette
        private static readonly Color ColorBgMain       = new Color(0.06f, 0.07f, 0.09f, 1f); // #0F1217
        private static readonly Color ColorCardBg       = new Color(0.10f, 0.12f, 0.16f, 1f); // #1A1F29
        private static readonly Color ColorCardHeader   = new Color(0.14f, 0.17f, 0.23f, 1f); // #242B3A
        private static readonly Color ColorConsoleBg    = new Color(0.04f, 0.05f, 0.07f, 1f); // #0B0E12
        private static readonly Color ColorBadgeBg      = new Color(0.12f, 0.15f, 0.20f, 1f); // #1F2633

        // SDK Accent Colors
        private static readonly Color ColorFirebase     = new Color(0.12f, 0.48f, 0.95f, 1f); // Vibrant Blue
        private static readonly Color ColorIAP          = new Color(0.55f, 0.28f, 0.92f, 1f); // Royal Purple
        private static readonly Color ColorAdMob        = new Color(0.95f, 0.52f, 0.08f, 1f); // Deep Amber
        private static readonly Color ColorAppLovin     = new Color(0.08f, 0.72f, 0.42f, 1f); // Emerald Green
        private static readonly Color ColorNeutralBtn   = new Color(0.18f, 0.22f, 0.30f, 1f); // Dark Slate

        private static readonly Color ColorScrollTrack  = new Color(0.08f, 0.10f, 0.13f, 1f);
        private static readonly Color ColorScrollHandle = new Color(0.30f, 0.36f, 0.48f, 1f);

        [MenuItem("SIXTEEN Studio/Open SDK Demo Scene", priority = 0)]
        public static void OpenDemoScene()
        {
            if (!File.Exists(ScenePath))
            {
                BuildDemoScene();
            }
            else
            {
                EditorSceneManager.OpenScene(ScenePath);
            }
        }

        [MenuItem("SIXTEEN Studio/Build SDK Demo Scene", priority = 1)]
        public static void BuildDemoScene()
        {
            EnsureTMPResources();

            if (!Directory.Exists(SceneDirectory))
            {
                Directory.CreateDirectory(SceneDirectory);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDKIntegrationDemo";

            // 1. Camera
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColorBgMain;
            cam.orthographic = true;
            camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";

            // 2. Managers Root
            var managersGo = new GameObject("--- SDK MANAGERS ---");
            var firebaseManager = managersGo.AddComponent<FirebaseManager>();
            var iapManager = managersGo.AddComponent<IAPManager>();
            var adMobManager = managersGo.AddComponent<AdMobManager>();
            var appLovinManager = managersGo.AddComponent<AppLovinManager>();

            var configAsset = AssetDatabase.LoadAssetAtPath<SDKConfig>(ConfigPath);
            if (configAsset != null)
            {
                AssignConfig(firebaseManager, configAsset);
                AssignConfig(iapManager, configAsset);
                AssignConfig(adMobManager, configAsset);
                AssignConfig(appLovinManager, configAsset);
            }

            // 3. EventSystem
            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();

            // 4. Canvas
            var canvasGo = new GameObject("Canvas_SDKIntegrationDemo");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -1;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            var integrationUI = canvasGo.AddComponent<SDKIntegrationUI>();

            // 5. Background
            var bgGo = CreateUIObject("Background", canvasGo.transform);
            SetFullStretch(bgGo.GetComponent<RectTransform>());
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = ColorBgMain;
            bgImg.raycastTarget = false;

            // 6. Safe Area Container
            var containerGo = CreateUIObject("SafeAreaContainer", canvasGo.transform);
            SetFullStretch(containerGo.GetComponent<RectTransform>(), 24, 24, 30, 24);

            // 7. Header (Title & Subtitle)
            var headerGo = CreateUIObject("HeaderPanel", containerGo.transform);
            var headerRect = headerGo.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.anchoredPosition = Vector2.zero;
            headerRect.sizeDelta = new Vector2(0, 130);

            var titleText = CreateTMPText("AppTitle", headerGo.transform, "SDK INTEGRATION DEMO", 44, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetAnchorTop(titleText.rectTransform, 0, 60);
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 22;
            titleText.fontSizeMax = 44;
            titleText.textWrappingMode = TextWrappingModes.NoWrap;

            var subTitleText = CreateTMPText("AppSubtitle", headerGo.transform, "SIXTEEN STUDIO - VERIFICATION DASHBOARD", 20, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            subTitleText.color = new Color(0.6f, 0.65f, 0.75f, 1f);
            SetAnchorTop(subTitleText.rectTransform, 60, 40);
            subTitleText.enableAutoSizing = true;
            subTitleText.fontSizeMin = 13;
            subTitleText.fontSizeMax = 20;
            subTitleText.textWrappingMode = TextWrappingModes.NoWrap;

            // 8. Tab Navigation Bar (4 Clickable Tabs with Integrated Status Indicators)
            var (tabNav, tabFb, bgFb, txtFb, dotFb, tabIap, bgIap, txtIap, dotIap, tabAdmob, bgAdmob, txtAdmob, dotAdmob, tabApplovin, bgApplovin, txtApplovin, dotApplovin)
                = CreateTabBar(containerGo.transform);

            var statusUI = tabNav.gameObject.AddComponent<SDKStatusUI>();
            AssignStatusUIFields(statusUI, txtFb, dotFb, txtIap, dotIap, txtAdmob, dotAdmob, txtApplovin, dotApplovin);

            // 9. Console Panel (Bottom Stretch, Height: 420)
            var consoleGo = CreateUIObject("ConsolePanel", containerGo.transform);
            var consoleRect = consoleGo.GetComponent<RectTransform>();
            consoleRect.anchorMin = new Vector2(0, 0);
            consoleRect.anchorMax = new Vector2(1, 0);
            consoleRect.pivot = new Vector2(0.5f, 0);
            consoleRect.anchoredPosition = Vector2.zero;
            consoleRect.sizeDelta = new Vector2(0, 420);

            var consoleBg = consoleGo.AddComponent<Image>();
            consoleBg.color = ColorConsoleBg;
            consoleBg.sprite = GetDefaultSprite();
            consoleBg.type = Image.Type.Sliced;

            // Console Header Bar
            var consoleHeader = CreateUIObject("ConsoleHeader", consoleGo.transform);
            var chRect = consoleHeader.GetComponent<RectTransform>();
            chRect.anchorMin = new Vector2(0, 1);
            chRect.anchorMax = new Vector2(1, 1);
            chRect.pivot = new Vector2(0.5f, 1);
            chRect.sizeDelta = new Vector2(0, 50);

            var consoleTitle = CreateTMPText("Title", consoleHeader.transform, "REALTIME SYSTEM & SDK LOG", 20, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            SetFullStretch(consoleTitle.rectTransform, left: 16, bottom: 0, top: 0, right: 150);
            consoleTitle.enableAutoSizing = true;
            consoleTitle.fontSizeMin = 14;
            consoleTitle.fontSizeMax = 20;
            consoleTitle.textWrappingMode = TextWrappingModes.NoWrap;

            var btnClear = CreateButton("BtnClearLog", consoleHeader.transform, "Clear", 20, ColorNeutralBtn);
            var bcr = btnClear.GetComponent<RectTransform>();
            bcr.anchorMin = new Vector2(1, 0.5f);
            bcr.anchorMax = new Vector2(1, 0.5f);
            bcr.pivot = new Vector2(1, 0.5f);
            bcr.anchoredPosition = new Vector2(-12, 0);
            bcr.sizeDelta = new Vector2(110, 36);

            // Console Scroll Area
            var scrollGo = CreateUIObject("LogScrollView", consoleGo.transform);
            var scrollRect = scrollGo.GetComponent<RectTransform>();
            SetFullStretch(scrollRect, 10, 10, 55, 38); // Leave 38px on right for scrollbar

            var consoleScroll = scrollGo.AddComponent<ScrollRect>();
            consoleScroll.horizontal = false;
            consoleScroll.vertical = true;
            consoleScroll.movementType = ScrollRect.MovementType.Clamped;

            var consoleViewportGo = CreateUIObject("Viewport", scrollGo.transform);
            SetFullStretch(consoleViewportGo.GetComponent<RectTransform>());
            consoleViewportGo.AddComponent<RectMask2D>();
            consoleScroll.viewport = consoleViewportGo.GetComponent<RectTransform>();

            var contentGo = CreateUIObject("Content", consoleViewportGo.transform);
            var contentRect = contentGo.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0, 1);
            contentRect.sizeDelta = new Vector2(0, 300);

            var logTMP = contentGo.AddComponent<TextMeshProUGUI>();
            logTMP.fontSize = 19;
            logTMP.color = Color.white;
            logTMP.richText = true;
            logTMP.textWrappingMode = TextWrappingModes.Normal;
            logTMP.horizontalAlignment = HorizontalAlignmentOptions.Left;
            logTMP.verticalAlignment = VerticalAlignmentOptions.Top;
            logTMP.margin = new Vector4(8, 6, 8, 6);

            var csf = contentGo.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            consoleScroll.content = contentRect;

            // Console Vertical Scrollbar
            var consoleScrollbar = CreateVerticalScrollbar("ConsoleScrollbar", consoleGo.transform);
            var csbRect = consoleScrollbar.GetComponent<RectTransform>();
            csbRect.anchorMin = new Vector2(1, 0);
            csbRect.anchorMax = new Vector2(1, 1);
            csbRect.pivot = new Vector2(1, 0.5f);
            csbRect.anchoredPosition = new Vector2(-8, 0);
            csbRect.sizeDelta = new Vector2(22, -65);

            consoleScroll.verticalScrollbar = consoleScrollbar;
            consoleScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            // 10. Dedicated Workspace Area (1210px of dedicated height per tab)
            var workspaceGo = CreateUIObject("WorkspaceArea", containerGo.transform);
            var wsRect = workspaceGo.GetComponent<RectTransform>();
            wsRect.anchorMin = new Vector2(0, 0);
            wsRect.anchorMax = new Vector2(1, 1);
            wsRect.offsetMin = new Vector2(0, 435);  // Above bottom console
            wsRect.offsetMax = new Vector2(0, -265); // Below top tab bar

            // Panel 1: Firebase
            var (panelFb, btnInitFb, btnFbLog, btnFbParams, btnFbUser) = CreateFirebasePanel(workspaceGo.transform);

            // Panel 2: IAP Store Sandbox
            var (panelIap, btnInitIap, btnBuyCoins, btnBuyAds, btnRestoreIap, coinsText, adsText) = CreateIAPPanel(workspaceGo.transform);

            // Panel 3: Google AdMob
            var (panelAdmob, btnInitAdmob, btnAdmobBanner, btnAdmobHideBanner, btnAdmobInter, btnAdmobRewarded) = CreateAdMobPanel(workspaceGo.transform);

            // Panel 4: AppLovin MAX
            var (panelApplovin, btnInitApplovin, btnApplovinBanner, btnApplovinHideBanner, btnApplovinInter, btnApplovinRewarded) = CreateAppLovinPanel(workspaceGo.transform);

            // Wire Tab Navigation
            AssignTabNavFields(
                tabNav,
                tabFb, tabIap, tabAdmob, tabApplovin,
                panelFb, panelIap, panelAdmob, panelApplovin,
                bgFb, bgIap, bgAdmob, bgApplovin
            );

            // 11. Wire all to SDKIntegrationUI
            AssignIntegrationUIFields(
                integrationUI,
                firebaseManager, iapManager, adMobManager, appLovinManager,
                statusUI,
                btnInitFb, btnFbLog, btnFbParams, btnFbUser,
                btnInitIap, btnBuyCoins, btnBuyAds, btnRestoreIap,
                btnInitAdmob, btnAdmobBanner, btnAdmobHideBanner, btnAdmobInter, btnAdmobRewarded,
                btnInitApplovin, btnApplovinBanner, btnApplovinHideBanner, btnApplovinInter, btnApplovinRewarded,
                coinsText, adsText,
                logTMP, consoleScroll, btnClear
            );

            // 12. Visual Ad & Sandbox Overlay System
            CreateAdVisualOverlay(canvasGo.transform);

            // Save Scene
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AddSceneToBuildSettings(ScenePath);

            Debug.Log($"[SDKDemoSceneBuilder] Scene built and saved successfully to {ScenePath}!");
        }

        private static Scrollbar CreateVerticalScrollbar(string name, Transform parent)
        {
            var scrollbarGo = CreateUIObject(name, parent);
            var sbImage = scrollbarGo.AddComponent<Image>();
            sbImage.color = ColorScrollTrack;
            sbImage.sprite = GetDefaultBackgroundSprite();
            sbImage.type = Image.Type.Sliced;

            var scrollbar = scrollbarGo.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            var slidingArea = CreateUIObject("Sliding Area", scrollbarGo.transform);
            SetFullStretch(slidingArea.GetComponent<RectTransform>());

            var handle = CreateUIObject("Handle", slidingArea.transform);
            var handleRect = handle.GetComponent<RectTransform>();
            SetFullStretch(handleRect, 2, 2, 2, 2);

            var handleImg = handle.AddComponent<Image>();
            handleImg.color = ColorScrollHandle;
            handleImg.sprite = GetDefaultSprite();
            handleImg.type = Image.Type.Sliced;

            var colors = scrollbar.colors;
            colors.normalColor = ColorScrollHandle;
            colors.highlightedColor = ColorScrollHandle * 1.25f;
            colors.pressedColor = ColorScrollHandle * 1.45f;
            scrollbar.colors = colors;

            scrollbar.targetGraphic = handleImg;
            scrollbar.handleRect = handleRect;

            return scrollbar;
        }

        private static (
            SDKTabNavigationUI tabNav,
            Button tabFb, Image bgFb, TextMeshProUGUI txtFb, Image dotFb,
            Button tabIap, Image bgIap, TextMeshProUGUI txtIap, Image dotIap,
            Button tabAdmob, Image bgAdmob, TextMeshProUGUI txtAdmob, Image dotAdmob,
            Button tabApplovin, Image bgApplovin, TextMeshProUGUI txtApplovin, Image dotApplovin
        ) CreateTabBar(Transform parent)
        {
            var barGo = CreateUIObject("TabBarPanel", parent);
            var barRt = barGo.GetComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0, 1);
            barRt.anchorMax = new Vector2(1, 1);
            barRt.pivot = new Vector2(0.5f, 1);
            barRt.anchoredPosition = new Vector2(0, -135);
            barRt.sizeDelta = new Vector2(0, 125);

            var barBg = barGo.AddComponent<Image>();
            barBg.color = ColorCardBg;
            barBg.sprite = GetDefaultSprite();
            barBg.type = Image.Type.Sliced;

            var tabNav = barGo.AddComponent<SDKTabNavigationUI>();

            var hLayout = barGo.AddComponent<HorizontalLayoutGroup>();
            hLayout.childForceExpandWidth = true;
            hLayout.childForceExpandHeight = true;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
            hLayout.spacing = 8;
            hLayout.padding = new RectOffset(8, 8, 8, 8);

            var (tabFb, bgFb, txtFb, dotFb) = CreateTabButton("Tab_Firebase", barGo.transform, "Firebase", ColorFirebase);
            var (tabIap, bgIap, txtIap, dotIap) = CreateTabButton("Tab_IAP", barGo.transform, "IAP Store", ColorIAP);
            var (tabAdmob, bgAdmob, txtAdmob, dotAdmob) = CreateTabButton("Tab_AdMob", barGo.transform, "AdMob Ads", ColorAdMob);
            var (tabApplovin, bgApplovin, txtApplovin, dotApplovin) = CreateTabButton("Tab_AppLovin", barGo.transform, "AppLovin", ColorAppLovin);

            return (tabNav, tabFb, bgFb, txtFb, dotFb, tabIap, bgIap, txtIap, dotIap, tabAdmob, bgAdmob, txtAdmob, dotAdmob, tabApplovin, bgApplovin, txtApplovin, dotApplovin);
        }

        private static (Button btn, Image bg, TextMeshProUGUI statusTxt, Image dot) CreateTabButton(string name, Transform parent, string label, Color accentColor)
        {
            var tabGo = CreateUIObject(name, parent);
            var bg = tabGo.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.15f, 0.20f, 0.85f);
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            var btn = tabGo.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            btn.colors = colors;

            var vlg = tabGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 8, 8);
            vlg.spacing = 6;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;

            var lblText = CreateTMPText("Label", tabGo.transform, label.ToUpper(), 16, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            lblText.color = accentColor;
            lblText.raycastTarget = false;
            lblText.enableAutoSizing = true;
            lblText.fontSizeMin = 11;
            lblText.fontSizeMax = 16;
            lblText.textWrappingMode = TextWrappingModes.NoWrap;
            var lblLe = lblText.gameObject.AddComponent<LayoutElement>();
            lblLe.minHeight = 24;
            lblLe.preferredHeight = 24;

            var rowGo = CreateUIObject("StatusRow", tabGo.transform);
            var rowLe = rowGo.AddComponent<LayoutElement>();
            rowLe.minHeight = 26;
            rowLe.preferredHeight = 26;

            var hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childAlignment = TextAnchor.MiddleCenter;

            var dotGo = CreateUIObject("DotIndicator", rowGo.transform);
            var dotImg = dotGo.AddComponent<Image>();
            dotImg.color = new Color(0.6f, 0.6f, 0.6f, 1f);
            dotImg.sprite = GetDefaultKnobSprite();
            dotImg.raycastTarget = false;
            var dotRt = dotGo.GetComponent<RectTransform>();
            dotRt.sizeDelta = new Vector2(14, 14);

            var statusText = CreateTMPText("StatusText", rowGo.transform, "Not Initialized", 14, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            statusText.color = new Color(0.6f, 0.6f, 0.6f, 1f);
            statusText.raycastTarget = false;
            statusText.enableAutoSizing = true;
            statusText.fontSizeMin = 9;
            statusText.fontSizeMax = 14;
            statusText.textWrappingMode = TextWrappingModes.NoWrap;
            statusText.rectTransform.sizeDelta = new Vector2(130, 24);

            return (btn, bg, statusText, dotImg);
        }

        private static GameObject CreatePanelHeader(string name, Transform parent, string title, Color accentColor)
        {
            var headerGo = CreateUIObject(name, parent);
            var hrRt = headerGo.GetComponent<RectTransform>();
            hrRt.anchorMin = new Vector2(0, 1);
            hrRt.anchorMax = new Vector2(1, 1);
            hrRt.pivot = new Vector2(0.5f, 1);
            hrRt.anchoredPosition = Vector2.zero;
            hrRt.sizeDelta = new Vector2(0, 65);

            var hrImg = headerGo.AddComponent<Image>();
            hrImg.color = ColorCardHeader;
            hrImg.sprite = GetDefaultSprite();
            hrImg.type = Image.Type.Sliced;

            var accent = CreateUIObject("AccentBar", headerGo.transform);
            var acRt = accent.GetComponent<RectTransform>();
            acRt.anchorMin = new Vector2(0, 0);
            acRt.anchorMax = new Vector2(0, 1);
            acRt.pivot = new Vector2(0, 0.5f);
            acRt.anchoredPosition = Vector2.zero;
            acRt.sizeDelta = new Vector2(8, 0);
            var acImg = accent.AddComponent<Image>();
            acImg.color = accentColor;
            acImg.sprite = GetDefaultSprite();
            acImg.type = Image.Type.Sliced;

            var titleText = CreateTMPText("Title", headerGo.transform, title, 24, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetFullStretch(titleText.rectTransform);
            titleText.enableAutoSizing = true;
            titleText.fontSizeMin = 16;
            titleText.fontSizeMax = 24;
            titleText.textWrappingMode = TextWrappingModes.NoWrap;

            return headerGo;
        }

        private static (GameObject panel, Button btnInit, Button btnLog, Button btnParams, Button btnUser) CreateFirebasePanel(Transform parent)
        {
            var panelGo = CreateUIObject("Panel_Firebase", parent);
            SetFullStretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ColorCardBg;
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            var headerGo = CreatePanelHeader("Header", panelGo.transform, "FIREBASE ANALYTICS & MEASUREMENT WORKSPACE", ColorFirebase);

            var subTitle = CreateTMPText("SubTitle", panelGo.transform, "Event Tracking, User Properties & Conversion Funnel Verification", 20, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            subTitle.color = new Color(0.65f, 0.72f, 0.85f);
            SetAnchorTop(subTitle.rectTransform, 75, 35);

            var gridGo = CreateUIObject("ButtonsGrid", panelGo.transform);
            var gridRt = gridGo.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.5f, 1);
            gridRt.anchorMax = new Vector2(0.5f, 1);
            gridRt.pivot = new Vector2(0.5f, 1);
            gridRt.anchoredPosition = new Vector2(0, -125);
            gridRt.sizeDelta = new Vector2(990, 220);

            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(485, 95);
            grid.spacing = new Vector2(18, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperCenter;

            var btnInit   = CreateButton("BtnInitFirebase", gridGo.transform, "Initialize Firebase", 24, ColorFirebase);
            var btnLog    = CreateButton("BtnLogEvent", gridGo.transform, "Log Simple Event", 24, ColorNeutralBtn);
            var btnParams = CreateButton("BtnLogParams", gridGo.transform, "Log Event w/ Params", 24, ColorNeutralBtn);
            var btnUser   = CreateButton("BtnSetUser", gridGo.transform, "Set User ID & Prop", 24, ColorNeutralBtn);

            var infoBox = CreateUIObject("InspectorBox", panelGo.transform);
            var ibRt = infoBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0.5f, 0);
            ibRt.anchorMax = new Vector2(0.5f, 1);
            ibRt.pivot = new Vector2(0.5f, 0.5f);
            ibRt.anchoredPosition = new Vector2(0, -60);
            ibRt.sizeDelta = new Vector2(990, 0);
            ibRt.offsetMin = new Vector2(ibRt.offsetMin.x, 25);
            ibRt.offsetMax = new Vector2(ibRt.offsetMax.x, -365);

            var ibImg = infoBox.AddComponent<Image>();
            ibImg.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
            ibImg.sprite = GetDefaultSprite();
            ibImg.type = Image.Type.Sliced;

            var ibTitle = CreateTMPText("Title", infoBox.transform, "[INSPECTOR] REALTIME PAYLOAD & DIAGNOSTICS", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            ibTitle.color = new Color(0.95f, 0.8f, 0.25f);
            ibTitle.rectTransform.anchorMin = new Vector2(0, 1);
            ibTitle.rectTransform.anchorMax = new Vector2(1, 1);
            ibTitle.rectTransform.pivot = new Vector2(0, 1);
            ibTitle.rectTransform.anchoredPosition = new Vector2(24, -14);
            ibTitle.rectTransform.sizeDelta = new Vector2(-48, 35);

            var ibBody = CreateTMPText("Body", infoBox.transform,
                "• Target Package: Firebase Core & Firebase Analytics (Unity SDK)\n" +
                "• App Instance ID: SIXTEEN-STUDIO-DEMO-2026\n" +
                "• Active User ID: tester_user_001 (User Property: 'FreeTier')\n\n" +
                "• Simple Event Payload: 'test_simple_event'\n" +
                "• Parameterized Payload: 'level_completed' -> { level: 1, difficulty: 'Normal', score: 999 }\n" +
                "• Cross-SDK Hook: Rewarded Ads auto-dispatch 'ad_reward_claimed' with amount & network.\n\n" +
                "• Note: Tap 'Log Event w/ Params' or 'Show Rewarded' to observe live events in console log below.",
                20, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            ibBody.color = new Color(0.75f, 0.82f, 0.92f);
            ibBody.textWrappingMode = TextWrappingModes.Normal;
            ibBody.rectTransform.anchorMin = new Vector2(0, 0);
            ibBody.rectTransform.anchorMax = new Vector2(1, 1);
            ibBody.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            ibBody.rectTransform.offsetMin = new Vector2(24, 20);
            ibBody.rectTransform.offsetMax = new Vector2(-24, -55);

            return (panelGo, btnInit, btnLog, btnParams, btnUser);
        }

        private static (GameObject panel, Button btnInit, Button btnCoins, Button btnAds, Button btnRestore, TextMeshProUGUI coinsTxt, TextMeshProUGUI adsTxt) CreateIAPPanel(Transform parent)
        {
            var panelGo = CreateUIObject("Panel_IAP", parent);
            SetFullStretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ColorCardBg;
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            var headerGo = CreatePanelHeader("Header", panelGo.transform, "IN-APP PURCHASE STORE (SANDBOX BILLING)", ColorIAP);

            var econBar = CreateUIObject("EconomyBar", panelGo.transform);
            var ebRt = econBar.GetComponent<RectTransform>();
            ebRt.anchorMin = new Vector2(0.5f, 1);
            ebRt.anchorMax = new Vector2(0.5f, 1);
            ebRt.pivot = new Vector2(0.5f, 1);
            ebRt.anchoredPosition = new Vector2(0, -75);
            ebRt.sizeDelta = new Vector2(990, 70);

            var ebImg = econBar.AddComponent<Image>();
            ebImg.color = new Color(0.14f, 0.18f, 0.26f);
            ebImg.sprite = GetDefaultSprite();
            ebImg.type = Image.Type.Sliced;

            var coinsTxt = CreateTMPText("CoinsText", econBar.transform, "BALANCE: 100 COINS", 26, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            coinsTxt.color = new Color(1f, 0.8f, 0.2f);
            SetFullStretch(coinsTxt.rectTransform, left: 24, bottom: 0, top: 0, right: 380);
            coinsTxt.enableAutoSizing = true;
            coinsTxt.fontSizeMin = 16;
            coinsTxt.fontSizeMax = 26;
            coinsTxt.textWrappingMode = TextWrappingModes.NoWrap;

            var adsTxt = CreateTMPText("AdsStatusText", econBar.transform, "ADS STATUS: ACTIVE", 24, FontStyles.Bold, HorizontalAlignmentOptions.Right, VerticalAlignmentOptions.Middle);
            adsTxt.color = new Color(0.2f, 0.85f, 0.5f);
            adsTxt.rectTransform.anchorMin = new Vector2(1, 0.5f);
            adsTxt.rectTransform.anchorMax = new Vector2(1, 0.5f);
            adsTxt.rectTransform.pivot = new Vector2(1, 0.5f);
            adsTxt.rectTransform.anchoredPosition = new Vector2(-24, 0);
            adsTxt.rectTransform.sizeDelta = new Vector2(360, 45);
            adsTxt.enableAutoSizing = true;
            adsTxt.fontSizeMin = 14;
            adsTxt.fontSizeMax = 24;
            adsTxt.textWrappingMode = TextWrappingModes.NoWrap;

            var btnInit = CreateButton("BtnInitIAP", panelGo.transform, "Initialize IAP Catalog & Store Services", 25, ColorIAP);
            var biRt = btnInit.GetComponent<RectTransform>();
            biRt.anchorMin = new Vector2(0.5f, 1);
            biRt.anchorMax = new Vector2(0.5f, 1);
            biRt.pivot = new Vector2(0.5f, 1);
            biRt.anchoredPosition = new Vector2(0, -160);
            biRt.sizeDelta = new Vector2(990, 85);

            var prodRow = CreateUIObject("ProductsRow", panelGo.transform);
            var prRt = prodRow.GetComponent<RectTransform>();
            prRt.anchorMin = new Vector2(0.5f, 1);
            prRt.anchorMax = new Vector2(0.5f, 1);
            prRt.pivot = new Vector2(0.5f, 1);
            prRt.anchoredPosition = new Vector2(0, -260);
            prRt.sizeDelta = new Vector2(990, 310);

            var hlg = prodRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 18;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;

            // Product 1: Coins
            var p1Go = CreateUIObject("ProductCard_Coins", prodRow.transform);
            var p1Img = p1Go.AddComponent<Image>();
            p1Img.color = new Color(0.14f, 0.17f, 0.25f);
            p1Img.sprite = GetDefaultSprite();
            p1Img.type = Image.Type.Sliced;

            var p1Title = CreateTMPText("Title", p1Go.transform, "100 GOLD COINS", 24, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetAnchorTop(p1Title.rectTransform, 25, 40);

            var p1Sub = CreateTMPText("Sub", p1Go.transform, "Consumable Package • Instant Credit", 18, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            p1Sub.color = new Color(0.6f, 0.7f, 0.85f);
            SetAnchorTop(p1Sub.rectTransform, 70, 30);

            var p1Price = CreateTMPText("Price", p1Go.transform, "$0.99 USD", 32, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            p1Price.color = new Color(0.2f, 0.85f, 0.5f);
            SetAnchorTop(p1Price.rectTransform, 115, 45);

            var btnCoins = CreateButton("BtnBuyCoins", p1Go.transform, "BUY 100 COINS ($0.99)", 22, ColorNeutralBtn);
            var bcRt = btnCoins.GetComponent<RectTransform>();
            bcRt.anchorMin = new Vector2(0.5f, 0);
            bcRt.anchorMax = new Vector2(0.5f, 0);
            bcRt.pivot = new Vector2(0.5f, 0);
            bcRt.anchoredPosition = new Vector2(0, 20);
            bcRt.sizeDelta = new Vector2(440, 75);

            // Product 2: Remove Ads
            var p2Go = CreateUIObject("ProductCard_RemoveAds", prodRow.transform);
            var p2Img = p2Go.AddComponent<Image>();
            p2Img.color = new Color(0.14f, 0.17f, 0.25f);
            p2Img.sprite = GetDefaultSprite();
            p2Img.type = Image.Type.Sliced;

            var p2Title = CreateTMPText("Title", p2Go.transform, "REMOVE ALL ADS", 24, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            p2Title.color = new Color(0.3f, 0.85f, 1f);
            SetAnchorTop(p2Title.rectTransform, 25, 40);

            var p2Sub = CreateTMPText("Sub", p2Go.transform, "Non-Consumable • Permanent Unlock", 18, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            p2Sub.color = new Color(0.6f, 0.7f, 0.85f);
            SetAnchorTop(p2Sub.rectTransform, 70, 30);

            var p2Price = CreateTMPText("Price", p2Go.transform, "$2.99 USD", 32, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            p2Price.color = new Color(0.2f, 0.85f, 0.5f);
            SetAnchorTop(p2Price.rectTransform, 115, 45);

            var btnAds = CreateButton("BtnBuyRemoveAds", p2Go.transform, "BUY REMOVE ADS ($2.99)", 22, ColorNeutralBtn);
            var baRt = btnAds.GetComponent<RectTransform>();
            baRt.anchorMin = new Vector2(0.5f, 0);
            baRt.anchorMax = new Vector2(0.5f, 0);
            baRt.pivot = new Vector2(0.5f, 0);
            baRt.anchoredPosition = new Vector2(0, 20);
            baRt.sizeDelta = new Vector2(440, 75);

            var btnRestore = CreateButton("BtnRestoreIAP", panelGo.transform, "Restore Non-Consumable Purchases", 24, ColorNeutralBtn);
            var brRt = btnRestore.GetComponent<RectTransform>();
            brRt.anchorMin = new Vector2(0.5f, 1);
            brRt.anchorMax = new Vector2(0.5f, 1);
            brRt.pivot = new Vector2(0.5f, 1);
            brRt.anchoredPosition = new Vector2(0, -590);
            brRt.sizeDelta = new Vector2(990, 85);

            var restoreSub = CreateTMPText("RestoreSub", panelGo.transform, "Queries store receipts to recover non-consumable licenses (Google Play / App Store).", 18, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            restoreSub.color = new Color(0.55f, 0.62f, 0.75f);
            restoreSub.textWrappingMode = TextWrappingModes.Normal;
            SetAnchorTop(restoreSub.rectTransform, 685, 30);

            return (panelGo, btnInit, btnCoins, btnAds, btnRestore, coinsTxt, adsTxt);
        }

        private static (GameObject panel, Button btnInit, Button btnBanner, Button btnHide, Button btnInter, Button btnRewarded) CreateAdMobPanel(Transform parent)
        {
            var panelGo = CreateUIObject("Panel_AdMob", parent);
            SetFullStretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ColorCardBg;
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            var headerGo = CreatePanelHeader("Header", panelGo.transform, "GOOGLE ADMOB ADS (TEST MODE)", ColorAdMob);

            var bannerBox = CreateUIObject("InPanelBannerArea", panelGo.transform);
            var bbRt = bannerBox.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 1);
            bbRt.anchorMax = new Vector2(0.5f, 1);
            bbRt.pivot = new Vector2(0.5f, 1);
            bbRt.anchoredPosition = new Vector2(0, -75);
            bbRt.sizeDelta = new Vector2(990, 140);

            var bbImg = bannerBox.AddComponent<Image>();
            bbImg.color = new Color(0.08f, 0.10f, 0.15f);
            bbImg.sprite = GetDefaultSprite();
            bbImg.type = Image.Type.Sliced;

            var accent = CreateUIObject("Accent", bannerBox.transform);
            var acRt = accent.GetComponent<RectTransform>();
            acRt.anchorMin = new Vector2(0, 0);
            acRt.anchorMax = new Vector2(0, 1);
            acRt.pivot = new Vector2(0, 0.5f);
            acRt.anchoredPosition = Vector2.zero;
            acRt.sizeDelta = new Vector2(10, 0);
            var acImg = accent.AddComponent<Image>();
            acImg.color = ColorAdMob;
            acImg.sprite = GetDefaultSprite();
            acImg.type = Image.Type.Sliced;

            var bannerBadge = CreateTMPText("Badge", bannerBox.transform, "[TEST AD • GOOGLE ADMOB 320x50]", 17, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            bannerBadge.color = new Color(0.95f, 0.75f, 0.25f);
            bannerBadge.rectTransform.anchorMin = new Vector2(0, 1);
            bannerBadge.rectTransform.anchorMax = new Vector2(1, 1);
            bannerBadge.rectTransform.pivot = new Vector2(0, 1);
            bannerBadge.rectTransform.anchoredPosition = new Vector2(24, -14);
            bannerBadge.rectTransform.sizeDelta = new Vector2(-220, 26);

            var bannerTitle = CreateTMPText("Title", bannerBox.transform, "[DEMO] Google AdMob Test Banner (Dedicated View)", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            bannerTitle.color = Color.white;
            bannerTitle.rectTransform.anchorMin = new Vector2(0, 0.5f);
            bannerTitle.rectTransform.anchorMax = new Vector2(1, 0.5f);
            bannerTitle.rectTransform.pivot = new Vector2(0, 0.5f);
            bannerTitle.rectTransform.anchoredPosition = new Vector2(24, 2);
            bannerTitle.rectTransform.sizeDelta = new Vector2(-220, 32);

            var bannerSub = CreateTMPText("Sub", bannerBox.transform, "AdUnit: ca-app-pub-3940256099942544/6300978111 • Tap 'Show Banner' to toggle", 17, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Bottom);
            bannerSub.color = new Color(0.6f, 0.65f, 0.75f);
            bannerSub.rectTransform.anchorMin = new Vector2(0, 0);
            bannerSub.rectTransform.anchorMax = new Vector2(1, 0);
            bannerSub.rectTransform.pivot = new Vector2(0, 0);
            bannerSub.rectTransform.anchoredPosition = new Vector2(24, 14);
            bannerSub.rectTransform.sizeDelta = new Vector2(-220, 26);

            var bannerBtn = CreateButton("BtnVisit", bannerBox.transform, "VISIT", 20, ColorFirebase);
            var bbRt2 = bannerBtn.GetComponent<RectTransform>();
            bbRt2.anchorMin = new Vector2(1, 0.5f);
            bbRt2.anchorMax = new Vector2(1, 0.5f);
            bbRt2.pivot = new Vector2(1, 0.5f);
            bbRt2.anchoredPosition = new Vector2(-16, 0);
            bbRt2.sizeDelta = new Vector2(130, 60);

            var gridGo = CreateUIObject("ButtonsGrid", panelGo.transform);
            var gridRt = gridGo.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.5f, 1);
            gridRt.anchorMax = new Vector2(0.5f, 1);
            gridRt.pivot = new Vector2(0.5f, 1);
            gridRt.anchoredPosition = new Vector2(0, -235);
            gridRt.sizeDelta = new Vector2(990, 320);

            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(485, 95);
            grid.spacing = new Vector2(18, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperCenter;

            var btnInit     = CreateButton("BtnInitAdMob", gridGo.transform, "Initialize AdMob", 24, ColorAdMob);
            var btnBanner   = CreateButton("BtnShowBanner", gridGo.transform, "Show Banner Ad", 24, ColorNeutralBtn);
            var btnHide     = CreateButton("BtnHideBanner", gridGo.transform, "Hide Banner Ad", 24, ColorNeutralBtn);
            var btnInter    = CreateButton("BtnShowInterstitial", gridGo.transform, "Show Interstitial Ad", 23, ColorNeutralBtn);
            var btnRewarded = CreateButton("BtnShowRewarded", gridGo.transform, "Show Rewarded Ad", 24, new Color(0.08f, 0.72f, 0.42f));

            var infoBox = CreateUIObject("InfoBox", panelGo.transform);
            var ibRt = infoBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0.5f, 0);
            ibRt.anchorMax = new Vector2(0.5f, 1);
            ibRt.pivot = new Vector2(0.5f, 0.5f);
            ibRt.anchoredPosition = new Vector2(0, -60);
            ibRt.sizeDelta = new Vector2(990, 0);
            ibRt.offsetMin = new Vector2(ibRt.offsetMin.x, 25);
            ibRt.offsetMax = new Vector2(ibRt.offsetMax.x, -580);

            var ibImg = infoBox.AddComponent<Image>();
            ibImg.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
            ibImg.sprite = GetDefaultSprite();
            ibImg.type = Image.Type.Sliced;

            var ibTitle = CreateTMPText("Title", infoBox.transform, "[GUIDE] ADMOB VERIFICATION GUIDE", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            ibTitle.color = new Color(0.95f, 0.75f, 0.25f);
            ibTitle.rectTransform.anchorMin = new Vector2(0, 1);
            ibTitle.rectTransform.anchorMax = new Vector2(1, 1);
            ibTitle.rectTransform.pivot = new Vector2(0, 1);
            ibTitle.rectTransform.anchoredPosition = new Vector2(24, -14);
            ibTitle.rectTransform.sizeDelta = new Vector2(-48, 35);

            var ibBody = CreateTMPText("Body", infoBox.transform,
                "• Official Test Unit IDs: Pre-configured for Banner, Interstitial and Rewarded Video.\n" +
                "• Banner Simulation: Anchored in dedicated view above to preserve screen layout.\n" +
                "• Interstitial Modal: Full-screen display with 5s countdown & non-skippable timer.\n" +
                "• Rewarded Modal: 5s simulated video with progress bar, early-exit warning & +50 Coins.\n" +
                "• Cross-SDK Synergy: Rewarded video automatically awards Coins & logs to Firebase!",
                20, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            ibBody.color = new Color(0.75f, 0.82f, 0.92f);
            ibBody.textWrappingMode = TextWrappingModes.Normal;
            ibBody.rectTransform.anchorMin = new Vector2(0, 0);
            ibBody.rectTransform.anchorMax = new Vector2(1, 1);
            ibBody.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            ibBody.rectTransform.offsetMin = new Vector2(24, 20);
            ibBody.rectTransform.offsetMax = new Vector2(-24, -55);

            return (panelGo, btnInit, btnBanner, btnHide, btnInter, btnRewarded);
        }

        private static (GameObject panel, Button btnInit, Button btnBanner, Button btnHide, Button btnInter, Button btnRewarded) CreateAppLovinPanel(Transform parent)
        {
            var panelGo = CreateUIObject("Panel_AppLovin", parent);
            SetFullStretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ColorCardBg;
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            var headerGo = CreatePanelHeader("Header", panelGo.transform, "APPLOVIN MAX MEDIATION WORKSPACE", ColorAppLovin);

            var bannerBox = CreateUIObject("InPanelBannerArea", panelGo.transform);
            var bbRt = bannerBox.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 1);
            bbRt.anchorMax = new Vector2(0.5f, 1);
            bbRt.pivot = new Vector2(0.5f, 1);
            bbRt.anchoredPosition = new Vector2(0, -75);
            bbRt.sizeDelta = new Vector2(990, 140);

            var bbImg = bannerBox.AddComponent<Image>();
            bbImg.color = new Color(0.08f, 0.10f, 0.15f);
            bbImg.sprite = GetDefaultSprite();
            bbImg.type = Image.Type.Sliced;

            var accent = CreateUIObject("Accent", bannerBox.transform);
            var acRt = accent.GetComponent<RectTransform>();
            acRt.anchorMin = new Vector2(0, 0);
            acRt.anchorMax = new Vector2(0, 1);
            acRt.pivot = new Vector2(0, 0.5f);
            acRt.anchoredPosition = Vector2.zero;
            acRt.sizeDelta = new Vector2(10, 0);
            var acImg = accent.AddComponent<Image>();
            acImg.color = ColorAppLovin;
            acImg.sprite = GetDefaultSprite();
            acImg.type = Image.Type.Sliced;

            var bannerBadge = CreateTMPText("Badge", bannerBox.transform, "[TEST AD • APPLOVIN MAX 320x50]", 17, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            bannerBadge.color = new Color(0.2f, 0.85f, 0.5f);
            bannerBadge.rectTransform.anchorMin = new Vector2(0, 1);
            bannerBadge.rectTransform.anchorMax = new Vector2(1, 1);
            bannerBadge.rectTransform.pivot = new Vector2(0, 1);
            bannerBadge.rectTransform.anchoredPosition = new Vector2(24, -14);
            bannerBadge.rectTransform.sizeDelta = new Vector2(-220, 26);

            var bannerTitle = CreateTMPText("Title", bannerBox.transform, "[DEMO] AppLovin MAX Mediation Banner (Live In-Panel View)", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            bannerTitle.color = Color.white;
            bannerTitle.rectTransform.anchorMin = new Vector2(0, 0.5f);
            bannerTitle.rectTransform.anchorMax = new Vector2(1, 0.5f);
            bannerTitle.rectTransform.pivot = new Vector2(0, 0.5f);
            bannerTitle.rectTransform.anchoredPosition = new Vector2(24, 2);
            bannerTitle.rectTransform.sizeDelta = new Vector2(-220, 32);

            var bannerSub = CreateTMPText("Sub", bannerBox.transform, "AdUnit: Test MAX Banner • In-App Bidding Waterfall", 17, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Bottom);
            bannerSub.color = new Color(0.6f, 0.65f, 0.75f);
            bannerSub.rectTransform.anchorMin = new Vector2(0, 0);
            bannerSub.rectTransform.anchorMax = new Vector2(1, 0);
            bannerSub.rectTransform.pivot = new Vector2(0, 0);
            bannerSub.rectTransform.anchoredPosition = new Vector2(24, 14);
            bannerSub.rectTransform.sizeDelta = new Vector2(-220, 26);

            var bannerBtn = CreateButton("BtnPlay", bannerBox.transform, "PLAY", 20, ColorAppLovin);
            var bbRt2 = bannerBtn.GetComponent<RectTransform>();
            bbRt2.anchorMin = new Vector2(1, 0.5f);
            bbRt2.anchorMax = new Vector2(1, 0.5f);
            bbRt2.pivot = new Vector2(1, 0.5f);
            bbRt2.anchoredPosition = new Vector2(-16, 0);
            bbRt2.sizeDelta = new Vector2(130, 60);

            var gridGo = CreateUIObject("ButtonsGrid", panelGo.transform);
            var gridRt = gridGo.GetComponent<RectTransform>();
            gridRt.anchorMin = new Vector2(0.5f, 1);
            gridRt.anchorMax = new Vector2(0.5f, 1);
            gridRt.pivot = new Vector2(0.5f, 1);
            gridRt.anchoredPosition = new Vector2(0, -235);
            gridRt.sizeDelta = new Vector2(990, 320);

            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(485, 95);
            grid.spacing = new Vector2(18, 14);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperCenter;

            var btnInit     = CreateButton("BtnInitAppLovin", gridGo.transform, "Initialize AppLovin", 24, ColorAppLovin);
            var btnBanner   = CreateButton("BtnShowBanner", gridGo.transform, "Show Banner Ad", 24, ColorNeutralBtn);
            var btnHide     = CreateButton("BtnHideBanner", gridGo.transform, "Hide Banner Ad", 24, ColorNeutralBtn);
            var btnInter    = CreateButton("BtnShowInterstitial", gridGo.transform, "Show Interstitial Ad", 23, ColorNeutralBtn);
            var btnRewarded = CreateButton("BtnShowRewarded", gridGo.transform, "Show Rewarded Ad", 24, ColorFirebase);

            var infoBox = CreateUIObject("InfoBox", panelGo.transform);
            var ibRt = infoBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0.5f, 0);
            ibRt.anchorMax = new Vector2(0.5f, 1);
            ibRt.pivot = new Vector2(0.5f, 0.5f);
            ibRt.anchoredPosition = new Vector2(0, -60);
            ibRt.sizeDelta = new Vector2(990, 0);
            ibRt.offsetMin = new Vector2(ibRt.offsetMin.x, 25);
            ibRt.offsetMax = new Vector2(ibRt.offsetMax.x, -580);

            var ibImg = infoBox.AddComponent<Image>();
            ibImg.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
            ibImg.sprite = GetDefaultSprite();
            ibImg.type = Image.Type.Sliced;

            var ibTitle = CreateTMPText("Title", infoBox.transform, "[GUIDE] APPLOVIN MAX MEDIATION GUIDE", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            ibTitle.color = new Color(0.2f, 0.85f, 0.5f);
            ibTitle.rectTransform.anchorMin = new Vector2(0, 1);
            ibTitle.rectTransform.anchorMax = new Vector2(1, 1);
            ibTitle.rectTransform.pivot = new Vector2(0, 1);
            ibTitle.rectTransform.anchoredPosition = new Vector2(24, -14);
            ibTitle.rectTransform.sizeDelta = new Vector2(-48, 35);

            var ibBody = CreateTMPText("Body", infoBox.transform,
                "• AppLovin MAX SDK Key: Configured in SDKConfig with Mediation Test Mode.\n" +
                "• Unified Mediation: Simulates auction bidding with AdMob, Meta, Unity Ads & Mintegral.\n" +
                "• Interstitial Modal: Full-screen display with 5s countdown timer.\n" +
                "• Rewarded Modal: 5s simulated video with early-exit warning & +20 Gems.\n" +
                "• Cross-SDK Synergy: Rewarded video automatically awards Gems & logs to Firebase!",
                20, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            ibBody.color = new Color(0.75f, 0.82f, 0.92f);
            ibBody.textWrappingMode = TextWrappingModes.Normal;
            ibBody.rectTransform.anchorMin = new Vector2(0, 0);
            ibBody.rectTransform.anchorMax = new Vector2(1, 1);
            ibBody.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            ibBody.rectTransform.offsetMin = new Vector2(24, 20);
            ibBody.rectTransform.offsetMax = new Vector2(-24, -55);

            return (panelGo, btnInit, btnBanner, btnHide, btnInter, btnRewarded);
        }

        private static void AssignTabNavFields(
            SDKTabNavigationUI nav,
            Button btnFb, Button btnIap, Button btnAdmob, Button btnApplovin,
            GameObject panelFb, GameObject panelIap, GameObject panelAdmob, GameObject panelApplovin,
            Image bgFb, Image bgIap, Image bgAdmob, Image bgApplovin)
        {
            var so = new SerializedObject(nav);
            so.FindProperty("tabBtnFirebase").objectReferenceValue = btnFb;
            so.FindProperty("tabBtnIAP").objectReferenceValue = btnIap;
            so.FindProperty("tabBtnAdMob").objectReferenceValue = btnAdmob;
            so.FindProperty("tabBtnAppLovin").objectReferenceValue = btnApplovin;

            so.FindProperty("panelFirebase").objectReferenceValue = panelFb;
            so.FindProperty("panelIAP").objectReferenceValue = panelIap;
            so.FindProperty("panelAdMob").objectReferenceValue = panelAdmob;
            so.FindProperty("panelAppLovin").objectReferenceValue = panelApplovin;

            so.FindProperty("tabBgFirebase").objectReferenceValue = bgFb;
            so.FindProperty("tabBgIAP").objectReferenceValue = bgIap;
            so.FindProperty("tabBgAdMob").objectReferenceValue = bgAdmob;
            so.FindProperty("tabBgAppLovin").objectReferenceValue = bgApplovin;

            so.ApplyModifiedProperties();
        }

        private static Button CreateButton(string name, Transform parent, string label, int fontSize, Color bgColor)
        {
            var btnGo = CreateUIObject(name, parent);
            var img = btnGo.AddComponent<Image>();
            img.color = bgColor;
            img.sprite = GetDefaultSprite();
            img.type = Image.Type.Sliced;

            var btn = btnGo.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = bgColor;
            colors.highlightedColor = bgColor * 1.15f;
            colors.pressedColor = bgColor * 0.85f;
            colors.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            btn.colors = colors;

            // Centered Label inside Button
            var textGo = CreateUIObject("Label", btnGo.transform);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.pivot = new Vector2(0.5f, 0.5f);
            textRt.anchoredPosition = Vector2.zero;
            textRt.sizeDelta = Vector2.zero;
            textRt.offsetMin = new Vector2(10, 6);
            textRt.offsetMax = new Vector2(-10, -6);

            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.horizontalAlignment = HorizontalAlignmentOptions.Center;
            tmp.verticalAlignment = VerticalAlignmentOptions.Middle;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 14;
            tmp.fontSizeMax = fontSize;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.margin = new Vector4(6, 4, 6, 4);

            return btn;
        }

        private static TextMeshProUGUI CreateTMPText(string name, Transform parent, string text, int fontSize, FontStyles style, HorizontalAlignmentOptions hAlign, VerticalAlignmentOptions vAlign)
        {
            var go = CreateUIObject(name, parent);
            var rt = go.GetComponent<RectTransform>();
            SetFullStretch(rt);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.horizontalAlignment = hAlign;
            tmp.verticalAlignment = vAlign;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            return go;
        }

        private static void SetFullStretch(RectTransform rt, float left = 0, float bottom = 0, float top = 0, float right = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void SetAnchorTop(RectTransform rt, float topOffset, float height)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -topOffset);
            rt.sizeDelta = new Vector2(0, height);
        }

        private static Sprite GetDefaultSprite()
        {
            return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        }

        private static Sprite GetDefaultBackgroundSprite()
        {
            return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        }

        private static Sprite GetDefaultKnobSprite()
        {
            return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        }

        private static void AssignConfig(MonoBehaviour manager, SDKConfig config)
        {
            var so = new SerializedObject(manager);
            var prop = so.FindProperty("config");
            if (prop != null)
            {
                prop.objectReferenceValue = config;
                so.ApplyModifiedProperties();
            }
        }

        private static void AssignStatusUIFields(
            SDKStatusUI statusUI,
            TextMeshProUGUI fbText, Image fbDot,
            TextMeshProUGUI iapText, Image iapDot,
            TextMeshProUGUI admobText, Image admobDot,
            TextMeshProUGUI applovinText, Image applovinDot)
        {
            var so = new SerializedObject(statusUI);
            so.FindProperty("firebaseStatusText").objectReferenceValue = fbText;
            so.FindProperty("firebaseStatusIndicator").objectReferenceValue = fbDot;
            so.FindProperty("iapStatusText").objectReferenceValue = iapText;
            so.FindProperty("iapStatusIndicator").objectReferenceValue = iapDot;
            so.FindProperty("adMobStatusText").objectReferenceValue = admobText;
            so.FindProperty("adMobStatusIndicator").objectReferenceValue = admobDot;
            so.FindProperty("appLovinStatusText").objectReferenceValue = applovinText;
            so.FindProperty("appLovinStatusIndicator").objectReferenceValue = applovinDot;
            so.ApplyModifiedProperties();
        }

        private static void AssignIntegrationUIFields(
            SDKIntegrationUI ui,
            FirebaseManager fbMgr, IAPManager iapMgr, AdMobManager admobMgr, AppLovinManager applovinMgr,
            SDKStatusUI statusUI,
            Button btnInitFb, Button btnFbLog, Button btnFbParams, Button btnFbUser,
            Button btnInitIap, Button btnBuyCoins, Button btnBuyAds, Button btnRestoreIap,
            Button btnInitAdmob, Button btnAdmobBanner, Button btnAdmobHideBanner, Button btnAdmobInter, Button btnAdmobRewarded,
            Button btnInitApplovin, Button btnApplovinBanner, Button btnApplovinHideBanner, Button btnApplovinInter, Button btnApplovinRewarded,
            TextMeshProUGUI coinsText, TextMeshProUGUI adsText,
            TextMeshProUGUI logText, ScrollRect logScroll, Button btnClearLog)
        {
            var so = new SerializedObject(ui);

            // Managers
            so.FindProperty("firebaseManager").objectReferenceValue = fbMgr;
            so.FindProperty("iapManager").objectReferenceValue = iapMgr;
            so.FindProperty("adMobManager").objectReferenceValue = admobMgr;
            so.FindProperty("appLovinManager").objectReferenceValue = applovinMgr;

            // Status UI
            so.FindProperty("statusUI").objectReferenceValue = statusUI;

            // Firebase Buttons
            so.FindProperty("btnInitFirebase").objectReferenceValue = btnInitFb;
            so.FindProperty("btnFirebaseLogEvent").objectReferenceValue = btnFbLog;
            so.FindProperty("btnFirebaseLogEventParams").objectReferenceValue = btnFbParams;
            so.FindProperty("btnFirebaseSetUser").objectReferenceValue = btnFbUser;

            // IAP Buttons & Economy
            so.FindProperty("btnInitIAP").objectReferenceValue = btnInitIap;
            so.FindProperty("btnIAPBuyConsumable").objectReferenceValue = btnBuyCoins;
            so.FindProperty("btnIAPBuyNonConsumable").objectReferenceValue = btnBuyAds;
            so.FindProperty("btnIAPRestore").objectReferenceValue = btnRestoreIap;
            so.FindProperty("playerCoinsText").objectReferenceValue = coinsText;
            so.FindProperty("adsStatusText").objectReferenceValue = adsText;

            // AdMob Buttons
            so.FindProperty("btnInitAdMob").objectReferenceValue = btnInitAdmob;
            so.FindProperty("btnAdMobShowBanner").objectReferenceValue = btnAdmobBanner;
            so.FindProperty("btnAdMobHideBanner").objectReferenceValue = btnAdmobHideBanner;
            so.FindProperty("btnAdMobShowInterstitial").objectReferenceValue = btnAdmobInter;
            so.FindProperty("btnAdMobShowRewarded").objectReferenceValue = btnAdmobRewarded;

            // AppLovin Buttons
            so.FindProperty("btnInitAppLovin").objectReferenceValue = btnInitApplovin;
            so.FindProperty("btnAppLovinShowBanner").objectReferenceValue = btnApplovinBanner;
            so.FindProperty("btnAppLovinHideBanner").objectReferenceValue = btnApplovinHideBanner;
            so.FindProperty("btnAppLovinShowInterstitial").objectReferenceValue = btnApplovinInter;
            so.FindProperty("btnAppLovinShowRewarded").objectReferenceValue = btnApplovinRewarded;

            // Log Console
            so.FindProperty("logDisplayText").objectReferenceValue = logText;
            so.FindProperty("logScrollRect").objectReferenceValue = logScroll;
            so.FindProperty("btnClearLogs").objectReferenceValue = btnClearLog;

            so.ApplyModifiedProperties();
        }

        private static void AddSceneToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes)
            {
                if (s.path == path) return;
            }

            var newScenes = new EditorBuildSettingsScene[scenes.Length + 1];
            Array.Copy(scenes, newScenes, scenes.Length);
            newScenes[newScenes.Length - 1] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = newScenes;
        }

        private static void CreateAdVisualOverlay(Transform canvasTransform)
        {
            var overlayGo = CreateUIObject("AdVisualOverlay", canvasTransform);
            SetFullStretch(overlayGo.GetComponent<RectTransform>());

            var overlayUI = overlayGo.AddComponent<AdVisualOverlayUI>();

            // 1. Floating Banner Ad Container
            var (bannerRoot, accentBar, netBadge, title, sub, actionBtn, closeBtn) = CreateVisualBanner(overlayGo.transform);

            // 2. Interstitial Ad Modal
            var (interRoot, interBadge, interTimer, interClose, interCloseTxt, interCta) = CreateVisualInterstitial(overlayGo.transform);

            // 3. Rewarded Video Modal
            var (rewRoot, rewBadge, rewTitle, rewTimer, rewProgress, rewClaimBtn, rewClaimTxt, rewEarlyClose, rewQuitDialog, rewQuitYes, rewQuitNo) = CreateVisualRewarded(overlayGo.transform);

            // 4. IAP Sandbox Modal
            var (iapRoot, iapTitle, iapPrice, iapDesc, iapStatus, iapConfirm, iapCancel) = CreateVisualPurchaseModal(overlayGo.transform);

            var so = new SerializedObject(overlayUI);

            // Banner Elements
            so.FindProperty("bannerRoot").objectReferenceValue = bannerRoot;
            so.FindProperty("bannerAccentBar").objectReferenceValue = accentBar;
            so.FindProperty("bannerNetworkBadge").objectReferenceValue = netBadge;
            so.FindProperty("bannerTitleText").objectReferenceValue = title;
            so.FindProperty("bannerSubtitleText").objectReferenceValue = sub;
            so.FindProperty("bannerActionButton").objectReferenceValue = actionBtn;
            so.FindProperty("bannerCloseButton").objectReferenceValue = closeBtn;

            // Interstitial Elements
            so.FindProperty("interstitialRoot").objectReferenceValue = interRoot;
            so.FindProperty("interstitialNetworkBadge").objectReferenceValue = interBadge;
            so.FindProperty("interstitialTimerText").objectReferenceValue = interTimer;
            so.FindProperty("interstitialCloseButton").objectReferenceValue = interClose;
            so.FindProperty("interstitialCloseButtonText").objectReferenceValue = interCloseTxt;
            so.FindProperty("interstitialCtaButton").objectReferenceValue = interCta;

            // Rewarded Elements
            so.FindProperty("rewardedRoot").objectReferenceValue = rewRoot;
            so.FindProperty("rewardedNetworkBadge").objectReferenceValue = rewBadge;
            so.FindProperty("rewardedRewardTitle").objectReferenceValue = rewTitle;
            so.FindProperty("rewardedTimerText").objectReferenceValue = rewTimer;
            so.FindProperty("rewardedProgressBarFill").objectReferenceValue = rewProgress;
            so.FindProperty("rewardedClaimButton").objectReferenceValue = rewClaimBtn;
            so.FindProperty("rewardedClaimButtonText").objectReferenceValue = rewClaimTxt;
            so.FindProperty("rewardedEarlyCloseButton").objectReferenceValue = rewEarlyClose;
            so.FindProperty("rewardedQuitConfirmDialog").objectReferenceValue = rewQuitDialog;
            so.FindProperty("rewardedQuitConfirmYes").objectReferenceValue = rewQuitYes;
            so.FindProperty("rewardedQuitConfirmNo").objectReferenceValue = rewQuitNo;

            // IAP Modal Elements
            so.FindProperty("purchaseRoot").objectReferenceValue = iapRoot;
            so.FindProperty("purchaseTitleText").objectReferenceValue = iapTitle;
            so.FindProperty("purchasePriceText").objectReferenceValue = iapPrice;
            so.FindProperty("purchaseDescText").objectReferenceValue = iapDesc;
            so.FindProperty("purchaseStatusText").objectReferenceValue = iapStatus;
            so.FindProperty("purchaseConfirmButton").objectReferenceValue = iapConfirm;
            so.FindProperty("purchaseCancelButton").objectReferenceValue = iapCancel;

            so.ApplyModifiedProperties();
        }

        private static (GameObject root, Image accentBar, TextMeshProUGUI netBadge, TextMeshProUGUI title, TextMeshProUGUI sub, Button actionBtn, Button closeBtn) CreateVisualBanner(Transform parent)
        {
            var bannerGo = CreateUIObject("BannerContainer", parent);
            bannerGo.SetActive(false);

            var rt = bannerGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -140);
            rt.sizeDelta = new Vector2(1030, 130);

            var bg = bannerGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.10f, 0.14f, 0.98f);
            bg.sprite = GetDefaultSprite();
            bg.type = Image.Type.Sliced;

            // Accent bar on left
            var accentGo = CreateUIObject("AccentBar", bannerGo.transform);
            var accentRt = accentGo.GetComponent<RectTransform>();
            accentRt.anchorMin = new Vector2(0, 0);
            accentRt.anchorMax = new Vector2(0, 1);
            accentRt.pivot = new Vector2(0, 0.5f);
            accentRt.anchoredPosition = Vector2.zero;
            accentRt.sizeDelta = new Vector2(10, 0);
            var accentImg = accentGo.AddComponent<Image>();
            accentImg.color = ColorAdMob;
            accentImg.sprite = GetDefaultSprite();
            accentImg.type = Image.Type.Sliced;
            accentImg.raycastTarget = false;

            // Text Info Container
            var infoGo = CreateUIObject("InfoArea", bannerGo.transform);
            var infoRt = infoGo.GetComponent<RectTransform>();
            infoRt.anchorMin = new Vector2(0, 0);
            infoRt.anchorMax = new Vector2(1, 1);
            infoRt.offsetMin = new Vector2(24, 10);
            infoRt.offsetMax = new Vector2(-220, -10);

            var badgeText = CreateTMPText("NetworkBadge", infoGo.transform, "[TEST AD • GOOGLE ADMOB]", 16, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            badgeText.color = new Color(0.95f, 0.75f, 0.25f, 1f);
            badgeText.rectTransform.anchorMin = new Vector2(0, 1);
            badgeText.rectTransform.anchorMax = new Vector2(1, 1);
            badgeText.rectTransform.pivot = new Vector2(0, 1);
            badgeText.rectTransform.anchoredPosition = new Vector2(0, 0);
            badgeText.rectTransform.sizeDelta = new Vector2(0, 24);

            var titleText = CreateTMPText("Title", infoGo.transform, "Special Promo (Banner 320x50)", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            titleText.color = Color.white;
            titleText.rectTransform.anchorMin = new Vector2(0, 0.5f);
            titleText.rectTransform.anchorMax = new Vector2(1, 0.5f);
            titleText.rectTransform.pivot = new Vector2(0, 0.5f);
            titleText.rectTransform.anchoredPosition = new Vector2(0, 2);
            titleText.rectTransform.sizeDelta = new Vector2(0, 32);

            var subText = CreateTMPText("Subtitle", infoGo.transform, "AdUnit: test-banner • Click to simulate conversion", 16, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Bottom);
            subText.color = new Color(0.6f, 0.65f, 0.75f, 1f);
            subText.rectTransform.anchorMin = new Vector2(0, 0);
            subText.rectTransform.anchorMax = new Vector2(1, 0);
            subText.rectTransform.pivot = new Vector2(0, 0);
            subText.rectTransform.anchoredPosition = new Vector2(0, 0);
            subText.rectTransform.sizeDelta = new Vector2(0, 24);

            // Action Button [VISIT]
            var actionBtn = CreateButton("BtnAction", bannerGo.transform, "VISIT", 20, new Color(0.12f, 0.48f, 0.95f));
            var actRt = actionBtn.GetComponent<RectTransform>();
            actRt.anchorMin = new Vector2(1, 0.5f);
            actRt.anchorMax = new Vector2(1, 0.5f);
            actRt.pivot = new Vector2(1, 0.5f);
            actRt.anchoredPosition = new Vector2(-70, 0);
            actRt.sizeDelta = new Vector2(130, 60);

            // Close Button [X]
            var closeBtn = CreateButton("BtnClose", bannerGo.transform, "X", 24, new Color(0.25f, 0.30f, 0.38f));
            var clsRt = closeBtn.GetComponent<RectTransform>();
            clsRt.anchorMin = new Vector2(1, 0.5f);
            clsRt.anchorMax = new Vector2(1, 0.5f);
            clsRt.pivot = new Vector2(1, 0.5f);
            clsRt.anchoredPosition = new Vector2(-12, 0);
            clsRt.sizeDelta = new Vector2(50, 50);

            return (bannerGo, accentImg, badgeText, titleText, subText, actionBtn, closeBtn);
        }

        private static (GameObject root, TextMeshProUGUI netBadge, TextMeshProUGUI timer, Button closeBtn, TextMeshProUGUI closeTxt, Button ctaBtn) CreateVisualInterstitial(Transform parent)
        {
            var modalGo = CreateUIObject("InterstitialModal", parent);
            modalGo.SetActive(false);
            SetFullStretch(modalGo.GetComponent<RectTransform>());

            var bg = modalGo.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.90f);
            bg.raycastTarget = true;

            // Center Card Container
            var cardGo = CreateUIObject("CardContainer", modalGo.transform);
            var cardRt = cardGo.GetComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.pivot = new Vector2(0.5f, 0.5f);
            cardRt.anchoredPosition = Vector2.zero;
            cardRt.sizeDelta = new Vector2(940, 1320);

            var cardImg = cardGo.AddComponent<Image>();
            cardImg.color = ColorCardBg;
            cardImg.sprite = GetDefaultSprite();
            cardImg.type = Image.Type.Sliced;

            // Top Bar
            var topBar = CreateUIObject("TopBar", cardGo.transform);
            var tbRt = topBar.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0, 1);
            tbRt.anchorMax = new Vector2(1, 1);
            tbRt.pivot = new Vector2(0.5f, 1);
            tbRt.sizeDelta = new Vector2(0, 85);

            var tbImg = topBar.AddComponent<Image>();
            tbImg.color = ColorCardHeader;
            tbImg.sprite = GetDefaultSprite();
            tbImg.type = Image.Type.Sliced;

            var badgeText = CreateTMPText("NetworkBadge", topBar.transform, "SPONSORED INTERSTITIAL • GOOGLE ADMOB", 20, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            badgeText.color = new Color(0.95f, 0.75f, 0.25f);
            SetFullStretch(badgeText.rectTransform, left: 20, bottom: 0, top: 0, right: 420);
            badgeText.enableAutoSizing = true;
            badgeText.fontSizeMin = 14;
            badgeText.fontSizeMax = 20;
            badgeText.textWrappingMode = TextWrappingModes.NoWrap;

            var timerText = CreateTMPText("TimerText", topBar.transform, "Skip in 5s...", 20, FontStyles.Bold, HorizontalAlignmentOptions.Right, VerticalAlignmentOptions.Middle);
            timerText.color = new Color(0.7f, 0.8f, 0.95f);
            timerText.rectTransform.anchorMin = new Vector2(1, 0.5f);
            timerText.rectTransform.anchorMax = new Vector2(1, 0.5f);
            timerText.rectTransform.pivot = new Vector2(1, 0.5f);
            timerText.rectTransform.anchoredPosition = new Vector2(-220, 0);
            timerText.rectTransform.sizeDelta = new Vector2(180, 40);

            var closeBtn = CreateButton("BtnClose", topBar.transform, "Skip in 5s", 20, new Color(0.35f, 0.15f, 0.18f));
            var cbRt = closeBtn.GetComponent<RectTransform>();
            cbRt.anchorMin = new Vector2(1, 0.5f);
            cbRt.anchorMax = new Vector2(1, 0.5f);
            cbRt.pivot = new Vector2(1, 0.5f);
            cbRt.anchoredPosition = new Vector2(-14, 0);
            cbRt.sizeDelta = new Vector2(190, 56);
            var closeTxt = closeBtn.GetComponentInChildren<TextMeshProUGUI>();

            // Hero Visual Card
            var heroGo = CreateUIObject("HeroCard", cardGo.transform);
            var heroRt = heroGo.GetComponent<RectTransform>();
            heroRt.anchorMin = new Vector2(0, 0);
            heroRt.anchorMax = new Vector2(1, 1);
            heroRt.offsetMin = new Vector2(24, 180);
            heroRt.offsetMax = new Vector2(-24, -95);

            var heroImg = heroGo.AddComponent<Image>();
            heroImg.color = new Color(0.14f, 0.17f, 0.24f);
            heroImg.sprite = GetDefaultSprite();
            heroImg.type = Image.Type.Sliced;

            var gameTitle = CreateTMPText("GameTitle", heroGo.transform, "REALM OF CHAMPIONS 3D", 36, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetAnchorTop(gameTitle.rectTransform, 40, 60);

            var gameSub = CreateTMPText("GameSub", heroGo.transform, "Top Rated Tactical RPG • 10M+ Global Downloads", 22, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            gameSub.color = new Color(0.7f, 0.8f, 0.9f);
            SetAnchorTop(gameSub.rectTransform, 110, 40);

            var stars = CreateTMPText("Rating", heroGo.transform, "[RATED 4.9 / 5.0] 125K REVIEWS", 26, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            stars.color = new Color(1f, 0.8f, 0.2f);
            SetAnchorTop(stars.rectTransform, 160, 45);

            // Large Art Placeholder Box
            var artBox = CreateUIObject("ArtBox", heroGo.transform);
            var artRt = artBox.GetComponent<RectTransform>();
            artRt.anchorMin = new Vector2(0.5f, 0.5f);
            artRt.anchorMax = new Vector2(0.5f, 0.5f);
            artRt.pivot = new Vector2(0.5f, 0.5f);
            artRt.anchoredPosition = new Vector2(0, -60);
            artRt.sizeDelta = new Vector2(800, 480);
            var artImg = artBox.AddComponent<Image>();
            artImg.color = new Color(0.08f, 0.10f, 0.15f);
            artImg.sprite = GetDefaultBackgroundSprite();
            artImg.type = Image.Type.Sliced;

            var artTxt = CreateTMPText("ArtText", artBox.transform, "HIGH OCTANE ACTION GAMEPLAY\n[ HD GRAPHICS • MULTIPLAYER RAIDS ]", 28, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetFullStretch(artTxt.rectTransform, 20, 20, 20, 20);

            var desc = CreateTMPText("Features", heroGo.transform, "• Command over 200 mythic champions\n• Intense 5v5 PvP Arena battles\n• Free 100x Summon Gift for all new players!", 22, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            desc.color = new Color(0.8f, 0.85f, 0.95f);
            desc.textWrappingMode = TextWrappingModes.Normal;
            desc.rectTransform.anchorMin = new Vector2(0, 0);
            desc.rectTransform.anchorMax = new Vector2(1, 0);
            desc.rectTransform.pivot = new Vector2(0.5f, 0);
            desc.rectTransform.anchoredPosition = new Vector2(40, 20);
            desc.rectTransform.sizeDelta = new Vector2(-80, 110);

            // Footer CTA Button & Disclaimer
            var ctaBtn = CreateButton("BtnCTA", cardGo.transform, "INSTALL NOW (SIMULATED)", 26, new Color(0.12f, 0.48f, 0.95f));
            var ctaRt = ctaBtn.GetComponent<RectTransform>();
            ctaRt.anchorMin = new Vector2(0.5f, 0);
            ctaRt.anchorMax = new Vector2(0.5f, 0);
            ctaRt.pivot = new Vector2(0.5f, 0);
            ctaRt.anchoredPosition = new Vector2(0, 75);
            ctaRt.sizeDelta = new Vector2(880, 85);

            var disclaimer = CreateTMPText("Disclaimer", cardGo.transform, "Simulated Interstitial Ad for SDK Integration Verification", 17, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            disclaimer.color = new Color(0.5f, 0.55f, 0.65f);
            disclaimer.rectTransform.anchorMin = new Vector2(0.5f, 0);
            disclaimer.rectTransform.anchorMax = new Vector2(0.5f, 0);
            disclaimer.rectTransform.pivot = new Vector2(0.5f, 0);
            disclaimer.rectTransform.anchoredPosition = new Vector2(0, 25);
            disclaimer.rectTransform.sizeDelta = new Vector2(880, 40);

            return (modalGo, badgeText, timerText, closeBtn, closeTxt, ctaBtn);
        }

        private static (GameObject root, TextMeshProUGUI netBadge, TextMeshProUGUI rewTitle, TextMeshProUGUI timer, Image progressFill, Button claimBtn, TextMeshProUGUI claimTxt, Button earlyClose, GameObject quitDialog, Button quitYes, Button quitNo) CreateVisualRewarded(Transform parent)
        {
            var modalGo = CreateUIObject("RewardedModal", parent);
            modalGo.SetActive(false);
            SetFullStretch(modalGo.GetComponent<RectTransform>());

            var bg = modalGo.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.94f);
            bg.raycastTarget = true;

            // Center Card Container
            var cardGo = CreateUIObject("CardContainer", modalGo.transform);
            var cardRt = cardGo.GetComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.pivot = new Vector2(0.5f, 0.5f);
            cardRt.anchoredPosition = Vector2.zero;
            cardRt.sizeDelta = new Vector2(940, 1350);

            var cardImg = cardGo.AddComponent<Image>();
            cardImg.color = ColorCardBg;
            cardImg.sprite = GetDefaultSprite();
            cardImg.type = Image.Type.Sliced;

            // Top Bar
            var topBar = CreateUIObject("TopBar", cardGo.transform);
            var tbRt = topBar.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0, 1);
            tbRt.anchorMax = new Vector2(1, 1);
            tbRt.pivot = new Vector2(0.5f, 1);
            tbRt.sizeDelta = new Vector2(0, 95);

            var tbImg = topBar.AddComponent<Image>();
            tbImg.color = ColorCardHeader;
            tbImg.sprite = GetDefaultSprite();
            tbImg.type = Image.Type.Sliced;

            var badgeText = CreateTMPText("NetworkBadge", topBar.transform, "REWARDED VIDEO AD • TEST MODE", 18, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            badgeText.color = new Color(0.95f, 0.75f, 0.25f);
            SetFullStretch(badgeText.rectTransform, left: 20, bottom: 48, top: 8, right: 160);
            badgeText.enableAutoSizing = true;
            badgeText.fontSizeMin = 12;
            badgeText.fontSizeMax = 18;
            badgeText.textWrappingMode = TextWrappingModes.NoWrap;

            var rewTitle = CreateTMPText("RewardTitle", topBar.transform, "WATCH FULL TO EARN: +50 COINS", 22, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle);
            rewTitle.color = new Color(0.2f, 0.9f, 0.5f);
            SetFullStretch(rewTitle.rectTransform, left: 20, bottom: 8, top: 48, right: 160);
            rewTitle.enableAutoSizing = true;
            rewTitle.fontSizeMin = 14;
            rewTitle.fontSizeMax = 22;
            rewTitle.textWrappingMode = TextWrappingModes.NoWrap;

            var earlyClose = CreateButton("BtnEarlyClose", topBar.transform, "X Quit", 18, new Color(0.35f, 0.18f, 0.22f));
            var ecRt = earlyClose.GetComponent<RectTransform>();
            ecRt.anchorMin = new Vector2(1, 0.5f);
            ecRt.anchorMax = new Vector2(1, 0.5f);
            ecRt.pivot = new Vector2(1, 0.5f);
            ecRt.anchoredPosition = new Vector2(-16, 0);
            ecRt.sizeDelta = new Vector2(120, 52);

            // Video Player Simulation Box
            var videoBox = CreateUIObject("VideoPlayerBox", cardGo.transform);
            var vbRt = videoBox.GetComponent<RectTransform>();
            vbRt.anchorMin = new Vector2(0.5f, 0.5f);
            vbRt.anchorMax = new Vector2(0.5f, 0.5f);
            vbRt.pivot = new Vector2(0.5f, 0.5f);
            vbRt.anchoredPosition = new Vector2(0, 40);
            vbRt.sizeDelta = new Vector2(880, 800);

            var vbImg = videoBox.AddComponent<Image>();
            vbImg.color = new Color(0.05f, 0.07f, 0.10f);
            vbImg.sprite = GetDefaultBackgroundSprite();
            vbImg.type = Image.Type.Sliced;

            var playSymbol = CreateTMPText("PlaySymbol", videoBox.transform, "[ > ]", 64, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            playSymbol.color = new Color(0.2f, 0.7f, 1f, 0.85f);
            SetAnchorTop(playSymbol.rectTransform, 140, 120);

            var videoMain = CreateTMPText("VideoMain", videoBox.transform, "SIMULATED VIDEO AD STREAMING...", 28, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            SetAnchorTop(videoMain.rectTransform, 280, 50);

            var videoSub = CreateTMPText("VideoSub", videoBox.transform, "Promoted Mobile Game Showcase • High Bitrate Stream", 20, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            videoSub.color = new Color(0.6f, 0.65f, 0.75f);
            SetAnchorTop(videoSub.rectTransform, 340, 40);

            var soundTag = CreateTMPText("SoundTag", videoBox.transform, "Audio Track: Active", 18, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            soundTag.color = new Color(0.4f, 0.8f, 0.6f);
            SetAnchorTop(soundTag.rectTransform, 390, 35);

            // Progress Bar Track & Fill
            var trackGo = CreateUIObject("ProgressBarTrack", videoBox.transform);
            var trkRt = trackGo.GetComponent<RectTransform>();
            trkRt.anchorMin = new Vector2(0.5f, 0);
            trkRt.anchorMax = new Vector2(0.5f, 0);
            trkRt.pivot = new Vector2(0.5f, 0);
            trkRt.anchoredPosition = new Vector2(0, 75);
            trkRt.sizeDelta = new Vector2(800, 24);

            var trkImg = trackGo.AddComponent<Image>();
            trkImg.color = new Color(0.18f, 0.22f, 0.30f);
            trkImg.sprite = GetDefaultSprite();
            trkImg.type = Image.Type.Sliced;

            var fillGo = CreateUIObject("Fill", trackGo.transform);
            SetFullStretch(fillGo.GetComponent<RectTransform>());
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.color = new Color(0.08f, 0.75f, 0.45f);
            fillImg.sprite = GetDefaultSprite();
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImg.fillAmount = 0f;

            var timerText = CreateTMPText("TimerText", videoBox.transform, "Reward in 5s...", 22, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            timerText.color = new Color(0.95f, 0.85f, 0.3f);
            timerText.rectTransform.anchorMin = new Vector2(0.5f, 0);
            timerText.rectTransform.anchorMax = new Vector2(0.5f, 0);
            timerText.rectTransform.pivot = new Vector2(0.5f, 0);
            timerText.rectTransform.anchoredPosition = new Vector2(0, 25);
            timerText.rectTransform.sizeDelta = new Vector2(400, 40);

            // Claim Reward Button (Initially hidden)
            var claimBtn = CreateButton("BtnClaim", cardGo.transform, "CLAIM +50 COINS & CLOSE", 26, new Color(0.08f, 0.72f, 0.42f));
            var clmRt = claimBtn.GetComponent<RectTransform>();
            clmRt.anchorMin = new Vector2(0.5f, 0);
            clmRt.anchorMax = new Vector2(0.5f, 0);
            clmRt.pivot = new Vector2(0.5f, 0);
            clmRt.anchoredPosition = new Vector2(0, 50);
            clmRt.sizeDelta = new Vector2(880, 95);
            claimBtn.gameObject.SetActive(false);
            var claimTxt = claimBtn.GetComponentInChildren<TextMeshProUGUI>();

            // Quit Confirmation Modal
            var quitGo = CreateUIObject("QuitConfirmDialog", modalGo.transform);
            quitGo.SetActive(false);
            SetFullStretch(quitGo.GetComponent<RectTransform>());

            var qBg = quitGo.AddComponent<Image>();
            qBg.color = new Color(0, 0, 0, 0.75f);

            var qBox = CreateUIObject("Box", quitGo.transform);
            var qbRt = qBox.GetComponent<RectTransform>();
            qbRt.anchorMin = new Vector2(0.5f, 0.5f);
            qbRt.anchorMax = new Vector2(0.5f, 0.5f);
            qbRt.pivot = new Vector2(0.5f, 0.5f);
            qbRt.anchoredPosition = Vector2.zero;
            qbRt.sizeDelta = new Vector2(760, 380);

            var qbImg = qBox.AddComponent<Image>();
            qbImg.color = ColorCardBg;
            qbImg.sprite = GetDefaultSprite();
            qbImg.type = Image.Type.Sliced;

            var qTitle = CreateTMPText("Title", qBox.transform, "[WARNING] FORFEIT REWARD?", 30, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            qTitle.color = new Color(0.95f, 0.4f, 0.35f);
            SetAnchorTop(qTitle.rectTransform, 30, 50);

            var qMsg = CreateTMPText("Message", qBox.transform, "If you close now before the video finishes, your reward (+50 Coins) will NOT be granted.\n\nAre you sure you want to quit?", 21, FontStyles.Normal, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            qMsg.color = new Color(0.8f, 0.85f, 0.95f);
            qMsg.textWrappingMode = TextWrappingModes.Normal;
            SetAnchorTop(qMsg.rectTransform, 90, 110);

            var btnKeep = CreateButton("BtnKeepWatching", qBox.transform, "Keep Watching", 22, new Color(0.08f, 0.72f, 0.42f));
            var bkRt = btnKeep.GetComponent<RectTransform>();
            bkRt.anchorMin = new Vector2(0, 0);
            bkRt.anchorMax = new Vector2(0, 0);
            bkRt.pivot = new Vector2(0, 0);
            bkRt.anchoredPosition = new Vector2(40, 35);
            bkRt.sizeDelta = new Vector2(320, 75);

            var btnQuit = CreateButton("BtnQuitAnyway", qBox.transform, "Quit (Forfeit)", 22, new Color(0.45f, 0.18f, 0.22f));
            var bqRt = btnQuit.GetComponent<RectTransform>();
            bqRt.anchorMin = new Vector2(1, 0);
            bqRt.anchorMax = new Vector2(1, 0);
            bqRt.pivot = new Vector2(1, 0);
            bqRt.anchoredPosition = new Vector2(-40, 35);
            bqRt.sizeDelta = new Vector2(320, 75);

            return (modalGo, badgeText, rewTitle, timerText, fillImg, claimBtn, claimTxt, earlyClose, quitGo, btnQuit, btnKeep);
        }

        private static (GameObject root, TextMeshProUGUI title, TextMeshProUGUI price, TextMeshProUGUI desc, TextMeshProUGUI status, Button confirmBtn, Button cancelBtn) CreateVisualPurchaseModal(Transform parent)
        {
            var modalGo = CreateUIObject("PurchaseSandboxModal", parent);
            modalGo.SetActive(false);
            SetFullStretch(modalGo.GetComponent<RectTransform>());

            var bg = modalGo.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.75f);
            bg.raycastTarget = true;

            // Bottom Sheet Box
            var sheetGo = CreateUIObject("BottomSheet", modalGo.transform);
            var sheetRt = sheetGo.GetComponent<RectTransform>();
            sheetRt.anchorMin = new Vector2(0, 0);
            sheetRt.anchorMax = new Vector2(1, 0);
            sheetRt.pivot = new Vector2(0.5f, 0);
            sheetRt.anchoredPosition = Vector2.zero;
            sheetRt.sizeDelta = new Vector2(0, 660);

            var sImg = sheetGo.AddComponent<Image>();
            sImg.color = ColorCardBg;
            sImg.sprite = GetDefaultSprite();
            sImg.type = Image.Type.Sliced;

            // Sheet Header
            var headerGo = CreateUIObject("Header", sheetGo.transform);
            var hrRt = headerGo.GetComponent<RectTransform>();
            hrRt.anchorMin = new Vector2(0, 1);
            hrRt.anchorMax = new Vector2(1, 1);
            hrRt.pivot = new Vector2(0.5f, 1);
            hrRt.sizeDelta = new Vector2(0, 70);

            var hrImg = headerGo.AddComponent<Image>();
            hrImg.color = ColorCardHeader;
            hrImg.sprite = GetDefaultSprite();
            hrImg.type = Image.Type.Sliced;

            var hText = CreateTMPText("Title", headerGo.transform, "Google Play Store • In-App Billing (Sandbox)", 22, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle);
            hText.color = new Color(0.2f, 0.85f, 0.55f);
            SetFullStretch(hText.rectTransform);

            // Product Details Box
            var infoBox = CreateUIObject("InfoBox", sheetGo.transform);
            var ibRt = infoBox.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0, 0);
            ibRt.anchorMax = new Vector2(1, 1);
            ibRt.offsetMin = new Vector2(30, 125);
            ibRt.offsetMax = new Vector2(-30, -85);

            var pTitle = CreateTMPText("ProductTitle", infoBox.transform, "100 Gold Coins", 34, FontStyles.Bold, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            pTitle.rectTransform.anchorMin = new Vector2(0, 1);
            pTitle.rectTransform.anchorMax = new Vector2(1, 1);
            pTitle.rectTransform.pivot = new Vector2(0, 1);
            pTitle.rectTransform.anchoredPosition = new Vector2(10, -10);
            pTitle.rectTransform.sizeDelta = new Vector2(-250, 45);

            var pPrice = CreateTMPText("ProductPrice", infoBox.transform, "$0.99", 36, FontStyles.Bold, HorizontalAlignmentOptions.Right, VerticalAlignmentOptions.Top);
            pPrice.color = new Color(0.12f, 0.85f, 0.5f);
            pPrice.rectTransform.anchorMin = new Vector2(1, 1);
            pPrice.rectTransform.anchorMax = new Vector2(1, 1);
            pPrice.rectTransform.pivot = new Vector2(1, 1);
            pPrice.rectTransform.anchoredPosition = new Vector2(-10, -10);
            pPrice.rectTransform.sizeDelta = new Vector2(220, 45);

            var pDesc = CreateTMPText("ProductDesc", infoBox.transform, "Consumable currency package for store upgrades.\nProduct ID: com.sixteenstudio.demo.coins100", 21, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            pDesc.color = new Color(0.7f, 0.75f, 0.85f);
            pDesc.textWrappingMode = TextWrappingModes.Normal;
            pDesc.rectTransform.anchorMin = new Vector2(0, 1);
            pDesc.rectTransform.anchorMax = new Vector2(1, 1);
            pDesc.rectTransform.pivot = new Vector2(0, 1);
            pDesc.rectTransform.anchoredPosition = new Vector2(10, -70);
            pDesc.rectTransform.sizeDelta = new Vector2(-20, 65);

            var accountText = CreateTMPText("Account", infoBox.transform, "Test Account: sandbox-tester@sixteenstudio.demo (Licensed Testing)", 18, FontStyles.Normal, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Top);
            accountText.color = new Color(0.5f, 0.6f, 0.75f);
            accountText.textWrappingMode = TextWrappingModes.Normal;
            accountText.rectTransform.anchorMin = new Vector2(0, 1);
            accountText.rectTransform.anchorMax = new Vector2(1, 1);
            accountText.rectTransform.pivot = new Vector2(0, 1);
            accountText.rectTransform.anchoredPosition = new Vector2(10, -150);
            accountText.rectTransform.sizeDelta = new Vector2(-20, 30);

            var pStatus = CreateTMPText("Status", infoBox.transform, "Ready to test purchase with Google Play Sandbox.", 20, FontStyles.Bold, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Bottom);
            pStatus.color = new Color(0.95f, 0.8f, 0.25f);
            pStatus.rectTransform.anchorMin = new Vector2(0, 0);
            pStatus.rectTransform.anchorMax = new Vector2(1, 0);
            pStatus.rectTransform.pivot = new Vector2(0.5f, 0);
            pStatus.rectTransform.anchoredPosition = new Vector2(0, 10);
            pStatus.rectTransform.sizeDelta = new Vector2(0, 40);

            // Bottom Buttons
            var btnCancel = CreateButton("BtnCancel", sheetGo.transform, "CANCEL", 22, ColorNeutralBtn);
            var bcRt = btnCancel.GetComponent<RectTransform>();
            bcRt.anchorMin = new Vector2(0, 0);
            bcRt.anchorMax = new Vector2(0, 0);
            bcRt.pivot = new Vector2(0, 0);
            bcRt.anchoredPosition = new Vector2(30, 25);
            bcRt.sizeDelta = new Vector2(300, 85);

            var btnConfirm = CreateButton("BtnConfirm", sheetGo.transform, "1-TAP BUY (TEST SANDBOX)", 24, new Color(0.08f, 0.72f, 0.42f));
            var bfRt = btnConfirm.GetComponent<RectTransform>();
            bfRt.anchorMin = new Vector2(1, 0);
            bfRt.anchorMax = new Vector2(1, 0);
            bfRt.pivot = new Vector2(1, 0);
            bfRt.anchoredPosition = new Vector2(-30, 25);
            bfRt.sizeDelta = new Vector2(680, 85);

            return (modalGo, pTitle, pPrice, pDesc, pStatus, btnConfirm, btnCancel);
        }

        private static void EnsureTMPResources()
        {
            if (Directory.Exists("Assets/TextMesh Pro")) return;

            string pkgPath = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
            if (File.Exists(pkgPath))
            {
                AssetDatabase.ImportPackage(pkgPath, false);
            }
        }
    }
}
