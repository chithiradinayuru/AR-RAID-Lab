
using System;
using System.Collections.Generic;
using UnityEngine;

public class RAID1Controller : MonoBehaviour
{
    [Header("RAID 1 References")]
    public GameObject dataBlockPrefab;
    public Transform disk1;
    public Transform disk2;

    [Header("Block Settings")]
    public float blockSpacing = 0.35f;
    public float blockHeight = 0.2f;

    private readonly List<GameObject> spawnedBlocks = new List<GameObject>();
    private int currentStep = 0;
    private const int TotalSteps = 4;

    public event Action<string> OnExplanationChanged;

    private void Start()
    {
        UpdateExplanation(
            "RAID 1 - Mirroring: The same data is stored on both disks."
        );
    }

    public void StartRAID1()
    {
        ResetRAID1();

        for (int i = 0; i < TotalSteps; i++)
        {
            NextStep();
        }
    }

    public void NextStep()
    {
        if (!ReferencesReady())
            return;

        if (currentStep >= TotalSteps)
        {
            UpdateExplanation(
                "RAID 1 complete! Both disks contain identical data. " +
                "If one disk fails, the other retains a copy."
            );
            return;
        }

        string blockName = "A" + (currentStep + 1);

        CreateBlock(disk1, blockName);
        CreateBlock(disk2, blockName);

        currentStep++;

        UpdateExplanation(
            "Step " + currentStep + ": Block " + blockName +
            " is written to Disk 1 and mirrored to Disk 2."
        );
    }

    public void ResetRAID1()
    {
        foreach (GameObject block in spawnedBlocks)
        {
            if (block != null)
                Destroy(block);
        }

        spawnedBlocks.Clear();
        currentStep = 0;

        UpdateExplanation(
            "RAID 1 reset. Both disks are empty. " +
            "Press Next Step to mirror the first data block."
        );
    }

    private void CreateBlock(Transform disk, string blockName)
    {
        GameObject block = Instantiate(
            dataBlockPrefab,
            disk
        );

        block.transform.localPosition = new Vector3(
            0f,
            blockHeight + currentStep * blockSpacing,
            0f
        );

        block.transform.localRotation = Quaternion.identity;

        block.name = "RAID1_" + blockName;

        spawnedBlocks.Add(block);
    }

    private bool ReferencesReady()
    {
        if (dataBlockPrefab != null && disk1 != null && disk2 != null)
            return true;

        UpdateExplanation(
            "RAID 1 setup incomplete. Assign the DataBlock prefab and both disks."
        );

        Debug.LogWarning("RAID1Controller: Missing references.");
        return false;
    }

    private void UpdateExplanation(string message)
    {
        Debug.Log("[RAID 1] " + message);
        OnExplanationChanged?.Invoke(message);
    }
}
