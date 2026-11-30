using System;
using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.UI
{
    [DisallowMultipleComponent]
    public class SDKTabNavigationUI : MonoBehaviour
    {
        public enum TabType
        {
            Firebase = 0,
            IAP = 1,
            AdMob = 2,
            AppLovin = 3
        }

        [Header("Tab Buttons")]
        [SerializeField] private Button tabBtnFirebase;
        [SerializeField] private Button tabBtnIAP;
        [SerializeField] private Button tabBtnAdMob;
        [SerializeField] private Button tabBtnAppLovin;

        [Header("Tab Panels")]
        [SerializeField] private GameObject panelFirebase;
        [SerializeField] private GameObject panelIAP;
        [SerializeField] private GameObject panelAdMob;
        [SerializeField] private GameObject panelAppLovin;

        [Header("Tab Background Highlights")]
        [SerializeField] private Image tabBgFirebase;
        [SerializeField] private Image tabBgIAP;
        [SerializeField] private Image tabBgAdMob;
        [SerializeField] private Image tabBgAppLovin;

        [Header("Visual Colors")]
        [SerializeField] private Color colorActiveTab = new Color(0.20f, 0.25f, 0.35f, 1f);
        [SerializeField] private Color colorInactiveTab = new Color(0.10f, 0.12f, 0.16f, 0.85f);

        public TabType CurrentTab { get; private set; } = TabType.Firebase;

        private void Awake()
        {
            if (tabBtnFirebase != null) tabBtnFirebase.onClick.AddListener(() => SwitchTab(TabType.Firebase));
            if (tabBtnIAP != null) tabBtnIAP.onClick.AddListener(() => SwitchTab(TabType.IAP));
            if (tabBtnAdMob != null) tabBtnAdMob.onClick.AddListener(() => SwitchTab(TabType.AdMob));
            if (tabBtnAppLovin != null) tabBtnAppLovin.onClick.AddListener(() => SwitchTab(TabType.AppLovin));

            SwitchTab(TabType.Firebase);
        }

        private void OnDestroy()
        {
            if (tabBtnFirebase != null) tabBtnFirebase.onClick.RemoveAllListeners();
            if (tabBtnIAP != null) tabBtnIAP.onClick.RemoveAllListeners();
            if (tabBtnAdMob != null) tabBtnAdMob.onClick.RemoveAllListeners();
            if (tabBtnAppLovin != null) tabBtnAppLovin.onClick.RemoveAllListeners();
        }

        public void SwitchTab(TabType tab)
        {
            CurrentTab = tab;

            if (panelFirebase != null) panelFirebase.SetActive(tab == TabType.Firebase);
            if (panelIAP != null) panelIAP.SetActive(tab == TabType.IAP);
            if (panelAdMob != null) panelAdMob.SetActive(tab == TabType.AdMob);
            if (panelAppLovin != null) panelAppLovin.SetActive(tab == TabType.AppLovin);

            UpdateTabVisuals(tabBgFirebase, tab == TabType.Firebase);
            UpdateTabVisuals(tabBgIAP, tab == TabType.IAP);
            UpdateTabVisuals(tabBgAdMob, tab == TabType.AdMob);
            UpdateTabVisuals(tabBgAppLovin, tab == TabType.AppLovin);
        }

        private void UpdateTabVisuals(Image bg, bool isActive)
        {
            if (bg != null)
            {
                bg.color = isActive ? colorActiveTab : colorInactiveTab;
            }
        }
    }
}
