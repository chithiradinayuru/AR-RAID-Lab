using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RAIDLayerVisibility : MonoBehaviour
{
    [SerializeField] private Button buttonTemplate;

    private class Layer
    {
        public readonly string name;
        public bool visible = true;
        public TMP_Text label;
        private readonly List<Renderer> visuals = new();

        public Layer(string name) => this.name = name;

        public void Add(Transform part)
        {
            if (!part || !part.TryGetComponent(out Renderer visual)) return;
            visuals.RemoveAll(item => !item);
            visuals.Add(visual);
            visual.enabled = visible;
        }

        public void SetVisible(bool value)
        {
            visible = value;
            foreach (Renderer visual in visuals)
                if (visual) visual.enabled = value;
            if (label) label.text = (visible ? "Hide " : "Show ") + name;
        }
    }

    private readonly Layer data = new("Data Blocks");
    private readonly Layer parity = new("Parity Blocks");
    private readonly Layer disks = new("Storage Disks");
    private readonly Layer hardware = new("Controller + Base");

    public void RegisterModel(Transform model)
    {
        // Only the hardware meshes. Indicators also live under this hierarchy.
        disks.Add(model.Find("Disk1"));
        disks.Add(model.Find("Disk1/ConnectorPlate"));
        disks.Add(model.Find("Disk2"));
        disks.Add(model.Find("Disk3"));
        hardware.Add(model.Find("RAIDController"));
        hardware.Add(model.Find("BasePlatform"));
    }

    public void RegisterBlock(GameObject block, bool isParity)
    {
        (isParity ? parity : data).Add(block.transform);
    }

    public void ShowAll()
    {
        data.SetVisible(true);
        parity.SetVisible(true);
        disks.SetVisible(true);
        hardware.SetVisible(true);
    }

    private void Start()
    {
        // Keep the menu behind the quiz and comparison overlays.
        Button open = CreateButton(transform, "Layers", -166, -380, 130, 30);
        open.transform.SetSiblingIndex(buttonTemplate.transform.GetSiblingIndex());

        var menu = new GameObject("Panel_Layers", typeof(RectTransform), typeof(Image));
        menu.layer = gameObject.layer;
        var rect = (RectTransform)menu.transform;
        rect.SetParent(transform, false);
        rect.SetSiblingIndex(open.transform.GetSiblingIndex() + 1);
        rect.anchoredPosition = new Vector2(0, -175);
        rect.sizeDelta = new Vector2(740, 232);
        menu.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.13f, 0.96f);

        AddToggle(rect, data, -180, 72);
        AddToggle(rect, parity, 180, 72);
        AddToggle(rect, disks, -180, 0);
        AddToggle(rect, hardware, 180, 0);
        CreateButton(rect, "Show All", -180, -72).onClick.AddListener(ShowAll);
        CreateButton(rect, "Close", 180, -72).onClick.AddListener(() => menu.SetActive(false));
        open.onClick.AddListener(() => menu.SetActive(!menu.activeSelf));
        menu.SetActive(false);
    }

    private void AddToggle(Transform parent, Layer layer, float x, float y)
    {
        Button button = CreateButton(parent, layer.name, x, y);
        layer.label = button.GetComponentInChildren<TMP_Text>();
        layer.SetVisible(layer.visible);
        button.onClick.AddListener(() => layer.SetVisible(!layer.visible));
    }

    private Button CreateButton(Transform parent, string title, float x, float y,
                                float width = 344, float height = 60)
    {
        Button button = Instantiate(buttonTemplate, parent, false);
        button.name = "Btn_" + title.Replace(" ", "");
        button.onClick = new Button.ButtonClickedEvent();
        var rect = (RectTransform)button.transform;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(6, 0);
        text.rectTransform.offsetMax = new Vector2(-6, 0);
        text.enableAutoSizing = true;
        text.fontSizeMin = 14;
        text.fontSizeMax = 26;
        text.text = title;
        return button;
    }
}
