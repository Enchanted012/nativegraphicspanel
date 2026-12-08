using BoneLib;
using BoneLib.BoneMenu;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Il2CppInterop.Runtime;

namespace PrismGraphics;

/// <summary>Adds a small Prism selector directly to BONELAB's native Graphics grid.</summary>
internal static class NativeGraphicsPanel
{
    private static bool _hooksInstalled;
    private static float _nextScan;
    private static Transform _graphicsGrid;
    private static Button _toggleButton;
    private static TextMeshProUGUI _toggleLabel;

    public static void InstallHooks()
    {
        if (_hooksInstalled) return;
        _hooksInstalled = true;
        Hooking.OnUIRigCreated += () => _nextScan = 0f;
        Hooking.OnLevelLoaded += _ => _nextScan = 0f;
        _nextScan = 0f;
    }

    public static void Update()
    {
        if (Time.unscaledTime < _nextScan) return;
        _nextScan = Time.unscaledTime + 2f;
        try
        {
            if (_graphicsGrid == null)
            {
                foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>(true))
                {
                    if (obj != null && obj.name == "grid_Graphics")
                    {
                        _graphicsGrid = obj.transform;
                        break;
                    }
                }
            }
            if (_graphicsGrid == null) return;
            if (_toggleButton == null || _toggleButton.gameObject == null)
                _toggleButton = CreateButton("Prism Graphics Switch", _graphicsGrid, "PRISM GRAPHICS: OFF", PrismGraphicsMod.ToggleFromNative, out _toggleLabel);
            else if (_toggleLabel != null)
                _toggleLabel.text = PrismGraphicsMod.IsEnabled ? "PRISM GRAPHICS: ON" : "PRISM GRAPHICS: OFF";
            // Keep the help action immediately after its matching native setting.
            if (!_graphicsGrid.Find("Prism Graphics Switch Help"))
                CreateButton("Prism Graphics Switch Help", _graphicsGrid, "? SWITCH", () => PrismGraphicsMod.ShowHelp("Prism Graphics Switch"), out _);
            if (!_graphicsGrid.Find("Prism Graphics Configure"))
                CreateButton("Prism Graphics Configure", _graphicsGrid, "CONFIGURE PRISM", PrismGraphicsMod.OpenMenuFromNative, out _);
            if (!_graphicsGrid.Find("Prism Graphics Help"))
                CreateButton("Prism Graphics Help", _graphicsGrid, "? CONFIGURE", () => PrismGraphicsMod.ShowHelp("CONFIGURE PRISM"), out _);
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"[Prism Graphics] Native Graphics page integration will retry: {ex.GetBaseException().Message}");
        }
    }

    private static Button CreateButton(string objectName, Transform parent, string label, System.Action action, out TextMeshProUGUI labelText)
    {
        var go = new GameObject(objectName, Il2CppType.Of<RectTransform>(), Il2CppType.Of<CanvasRenderer>(), Il2CppType.Of<Image>(), Il2CppType.Of<Button>());
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(240f, 54f);
        var image = go.GetComponent<Image>();
        image.color = new Color(0.06f, 0.19f, 0.25f, 0.94f);
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(new UnityAction(() => action()));

        var labelGo = new GameObject("Label", Il2CppType.Of<RectTransform>(), Il2CppType.Of<CanvasRenderer>(), Il2CppType.Of<TextMeshProUGUI>());
        labelGo.transform.SetParent(go.transform, false);
        var textRect = labelGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(6f, 2f);
        textRect.offsetMax = new Vector2(-6f, -2f);
        labelText = labelGo.GetComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 20f;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.color = Color.white;
        if (TMP_Settings.defaultFontAsset != null)
            labelText.font = TMP_Settings.defaultFontAsset;
        labelText.raycastTarget = false;
        return button;
    }
}
