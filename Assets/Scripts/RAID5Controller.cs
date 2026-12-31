
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RAID5Controller : MonoBehaviour
{
    [Header("RAID 5 References")]
    public GameObject dataBlockPrefab;
    public GameObject parityBlockPrefab;

    public Transform disk1;
    public Transform disk2;
    public Transform disk3;

    [Header("Simulation Settings")]
    public float delayBetweenSteps = 1.5f;
    public float blockHeight = 0.19f;
    public float blockSpacing = 0.08f;

    public event Action<string> OnExplanationChanged;

    private readonly List<GameObject> spawnedBlocks =
        new List<GameObject>();

    private Coroutine simulation;
    private int currentStep = 0;

    private const int TotalSteps = 3;

    public void StartRAID5()
    {
        if (!ReferencesValid())
            return;

        ResetRAID5();

        disk3.gameObject.SetActive(true);

        simulation = StartCoroutine(AutoSimulation());
    }

    private IEnumerator AutoSimulation()
    {
        while (currentStep < TotalSteps)
        {
            CreateNextStripe();

            yield return new WaitForSeconds(
                delayBetweenSteps
            );
        }

        simulation = null;
    }

    public void NextStep()
    {
        if (!ReferencesValid())
            return;

        disk3.gameObject.SetActive(true);

        if (simulation != null)
        {
            StopCoroutine(simulation);
            simulation = null;
        }

        if (currentStep < TotalSteps)
        {
            CreateNextStripe();
        }
        else
        {
            UpdateExplanation(
                "RAID 5 complete! Data and parity are " +
                "distributed across all three disks. " +
                "The system can tolerate one disk failure."
            );
        }
    }

    private void CreateNextStripe()
    {
        switch (currentStep)
        {
            case 0:

                CreateBlock(disk1, false, "A1");
                CreateBlock(disk2, false, "A2");
                CreateBlock(disk3, true, "Parity_A");

                UpdateExplanation(
                    "Step 1: A1 and A2 are stored on " +
                    "Disk 1 and Disk 2. Parity is stored " +
                    "on Disk 3.\n" +
                    "Example: 1010 XOR 1100 = 0110."
                );

                break;

            case 1:

                CreateBlock(disk1, false, "B1");
                CreateBlock(disk2, true, "Parity_B");
                CreateBlock(disk3, false, "B2");

                UpdateExplanation(
                    "Step 2: Parity rotates to Disk 2. " +
                    "Data is stored on Disk 1 and Disk 3.\n" +
                    "Example: 1001 XOR 0011 = 1010."
                );

                break;

            case 2:

                CreateBlock(disk1, true, "Parity_C");
                CreateBlock(disk2, false, "C1");
                CreateBlock(disk3, false, "C2");

                UpdateExplanation(
                    "Step 3: Parity rotates to Disk 1. " +
                    "Data is stored on Disk 2 and Disk 3.\n" +
                    "Example: 1110 XOR 0101 = 1011.\n" +
                    "RAID 5 distribution is complete!"
                );

                break;
        }

        currentStep++;
    }

    private void CreateBlock(
        Transform disk,
        bool isParity,
        string blockName)
    {
        GameObject selectedPrefab = isParity
            ? parityBlockPrefab
            : dataBlockPrefab;

        GameObject block = Instantiate(
            selectedPrefab,
            transform
        );

        float zOffset =
            (currentStep - 1f) * blockSpacing;

        block.transform.localPosition = new Vector3(
            disk.localPosition.x,
            blockHeight,
            disk.localPosition.z + zOffset
        );

        block.transform.localRotation =
            Quaternion.identity;

        block.transform.localScale = new Vector3(
            0.08f,
            0.025f,
            0.06f
        );

        var layers = FindAnyObjectByType<RAIDLayerVisibility>();
        if (layers) layers.RegisterBlock(block, isParity);

        block.name = "RAID5_" +
                     disk.name + "_" + blockName;

        spawnedBlocks.Add(block);
    }

    public void ResetRAID5()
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
            "RAID 5 distributes data and parity across " +
            "three or more disks. Press Start or " +
            "Next Step to begin."
        );
    }

    private bool ReferencesValid()
    {
        if (dataBlockPrefab == null ||
            parityBlockPrefab == null ||
            disk1 == null ||
            disk2 == null ||
            disk3 == null)
        {
            Debug.LogError(
                "RAID 5 references are missing!"
            );

            return false;
        }

        return true;
    }

    private void UpdateExplanation(string message)
    {
        Debug.Log("[RAID 5] " + message);

        OnExplanationChanged?.Invoke(message);
    }
}
