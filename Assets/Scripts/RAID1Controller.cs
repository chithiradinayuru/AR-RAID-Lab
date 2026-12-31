
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RAID1Controller : MonoBehaviour
{
    [Header("RAID 1 References")]
    public GameObject dataBlockPrefab;
    public Transform disk1;
    public Transform disk2;

    [Header("Simulation Settings")]
    public float delayBetweenBlocks = 0.8f;
    public float blockHeight = 0.19f;
    public float blockSpacing = 0.065f;

    public event Action<string> OnExplanationChanged;

    private readonly List<GameObject> spawnedBlocks =
        new List<GameObject>();

    private Coroutine simulation;
    private int currentStep = 0;

    private const int TotalSteps = 4;

    public void StartRAID1()
    {
        if (!ReferencesValid())
            return;

        ResetRAID1();

        simulation = StartCoroutine(AutoSimulation());
    }

    private IEnumerator AutoSimulation()
    {
        while (currentStep < TotalSteps)
        {
            CreateNextPair();

            yield return new WaitForSeconds(
                delayBetweenBlocks
            );
        }

        simulation = null;
    }

    public void NextStep()
    {
        if (!ReferencesValid())
            return;

        if (simulation != null)
        {
            StopCoroutine(simulation);
            simulation = null;
        }

        if (currentStep < TotalSteps)
        {
            CreateNextPair();
        }
        else
        {
            UpdateExplanation(
                "RAID 1 complete! Both disks contain " +
                "identical data. If one disk fails, " +
                "the other retains a copy."
            );
        }
    }

    private void CreateNextPair()
    {
        string blockName = "A" + (currentStep + 1);

        CreateBlock(disk1, blockName);
        CreateBlock(disk2, blockName);

        currentStep++;

        UpdateExplanation(
            "Step " + currentStep + ": Block " +
            blockName + " is written to Disk 1 " +
            "and mirrored to Disk 2."
        );
    }

    private void CreateBlock(
        Transform disk, string blockName)
    {
        GameObject block = Instantiate(
            dataBlockPrefab, transform
        );

        float zOffset =
            (currentStep - 1.5f) * blockSpacing;

        block.transform.localPosition = new Vector3(
            disk.localPosition.x,
            blockHeight,
            disk.localPosition.z + zOffset
        );

        block.transform.localRotation =
            Quaternion.identity;

        block.transform.localScale = new Vector3(
            0.08f, 0.025f, 0.05f
        );

        var layers = FindAnyObjectByType<RAIDLayerVisibility>();
        if (layers) layers.RegisterBlock(block, false);

        block.name =
            "RAID1_" + disk.name + "_" + blockName;

        spawnedBlocks.Add(block);
    }

    public void ResetRAID1()
    {
        if (simulation != null)
        {
            StopCoroutine(simulation);
            simulation = null;
        }

        foreach (GameObject block in spawnedBlocks)
        {
            if (block != null)
                Destroy(block);
        }

        spawnedBlocks.Clear();

        currentStep = 0;

        UpdateExplanation(
            "RAID 1 mirrors identical data across " +
            "both disks. Press Start or Next Step " +
            "to begin."
        );
    }

    private bool ReferencesValid()
    {
        if (dataBlockPrefab == null ||
            disk1 == null ||
            disk2 == null)
        {
            Debug.LogError(
                "RAID 1 references are missing!"
            );

            return false;
        }

        return true;
    }

    private void UpdateExplanation(string message)
    {
        Debug.Log("[RAID 1] " + message);

        OnExplanationChanged?.Invoke(message);
    }
}
