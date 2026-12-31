using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

public static class LayerSmoke
{
    static void Check(bool ok, string issue)
    {
        if (!ok) throw new System.Exception(issue);
    }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/RAIDLab_AR.unity");
        var ui = Object.FindAnyObjectByType<RAIDLayerVisibility>();
        ui.SendMessage("Start");
        void Click(string name) => ui.transform.Find(name).GetComponent<Button>().onClick.Invoke();
        Click("Btn_Layers");
        void Toggle(string name) => Click("Panel_Layers/Btn_" + name);
        Toggle("DataBlocks");
        Toggle("StorageDisks");
        var root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/RAIDSystem.prefab")).transform;
        var v = root.GetComponent<RAIDVisualIndicators>();
        var indicators = new[] { v.dataTransferArrow, v.failureIndicator, v.recoveryIndicator }
            .SelectMany(x => x.GetComponentsInChildren<Renderer>(true)).ToDictionary(x => x, x => x.enabled);
        var colliders = root.GetComponentsInChildren<Collider>(true).ToDictionary(x => x, x => x.enabled);
        ui.RegisterModel(root);
        foreach (string n in new[] { "Disk1", "Disk2", "Disk3", "Disk1/ConnectorPlate" })
            Check(!root.Find(n).GetComponent<Renderer>().enabled, n);
        Toggle("Controller+Base");
        foreach (string n in new[] { "BasePlatform", "RAIDController" })
            Check(!root.Find(n).GetComponent<Renderer>().enabled, n);
        int start = root.childCount;
        root.GetComponent<RAID0Controller>().NextStep();
        root.GetComponent<RAID1Controller>().NextStep();
        root.GetComponent<RAID5Controller>().NextStep();
        Check(root.childCount == start + 6, "spawn count");
        Renderer Block(int i) => root.GetChild(start + i).GetComponent<Renderer>();
        for (int i = 0; i < 6; i++) Check(Block(i).enabled == (i == 5), "block " + i);
        Toggle("ParityBlocks");
        Toggle("DataBlocks");
        for (int i = 0; i < 6; i++) Check(Block(i).enabled == (i != 5), "toggle " + i);
        Check(indicators.All(p => p.Key.enabled == p.Value), "indicators");
        Check(colliders.All(p => p.Key.enabled == p.Value), "colliders");
        Toggle("ShowAll");
        Check(root.GetComponentsInChildren<Renderer>(true).All(x => indicators.ContainsKey(x) ? x.enabled == indicators[x] : x.enabled), "restore");
        Toggle("Close");
        Debug.Log("LAYER SMOKE PASS");
    }
}
