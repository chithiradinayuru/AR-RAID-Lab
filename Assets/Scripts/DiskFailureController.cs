
using System;
using System.Collections.Generic;
using UnityEngine;

public class DiskFailureController : MonoBehaviour
{
    [Header("Disk Failure References")]
    public Transform disk1;
    public Material failedDiskMaterial;

    public event Action<string> OnExplanationChanged;

    private Renderer diskRenderer;
    private Material originalMaterial;

    private bool isFailed = false;

    private RAIDModeManager.RAIDMode failedMode =
        RAIDModeManager.RAIDMode.None;

    private readonly List<GameObject> hiddenBlocks =
        new List<GameObject>();

    public bool IsFailed => isFailed;

    private void Awake()
    {
        if (disk1 != null)
        {
            diskRenderer = disk1.GetComponent<Renderer>();

            if (diskRenderer != null)
                originalMaterial = diskRenderer.sharedMaterial;
        }
    }

    public void SimulateFailure(
        RAIDModeManager.RAIDMode mode)
    {
        if (disk1 == null ||
            diskRenderer == null ||
            failedDiskMaterial == null)
        {
            Debug.LogError(
                "Disk failure references are missing!"
            );

            return;
        }

        if (isFailed)
        {
            UpdateExplanation(
                "Disk 1 has already failed. " +
                "Rebuild or reset the failure first."
            );

            return;
        }

        if (mode == RAIDModeManager.RAIDMode.None)
        {
            UpdateExplanation(
                "Select and complete a RAID simulation first."
            );

            return;
        }

        int expectedBlocks = 0;

        switch (mode)
        {
            case RAIDModeManager.RAIDMode.RAID0:
                expectedBlocks = 4;
                break;

            case RAIDModeManager.RAIDMode.RAID1:
                expectedBlocks = 8;
                break;

            case RAIDModeManager.RAIDMode.RAID5:
                expectedBlocks = 9;
                break;
        }

        List<GameObject> allBlocks =
            GetSimulationBlocks(mode);

        if (allBlocks.Count != expectedBlocks)
        {
            UpdateExplanation(
                "Complete the selected RAID simulation " +
                "before simulating a disk failure."
            );

            return;
        }

        hiddenBlocks.Clear();

        foreach (GameObject block in allBlocks)
        {
            float distance = Mathf.Abs(
                block.transform.localPosition.x -
                disk1.localPosition.x
            );

            if (distance < 0.01f)
            {
                hiddenBlocks.Add(block);
                block.SetActive(false);
            }
        }

        diskRenderer.sharedMaterial = failedDiskMaterial;

        isFailed = true;
        failedMode = mode;

        switch (mode)
        {
            case RAIDModeManager.RAIDMode.RAID0:

                UpdateExplanation(
                    "RAID 0: Disk 1 has failed!\n" +
                    "The array is no longer operational. " +
                    "RAID 0 has no redundancy, so the " +
                    "missing data cannot be reconstructed."
                );

                break;

            case RAIDModeManager.RAIDMode.RAID1:

                UpdateExplanation(
                    "RAID 1: Disk 1 has failed!\n" +
                    "Disk 2 still contains an identical " +
                    "copy of the data. The array remains " +
                    "available in degraded mode.\n" +
                    "Press Rebuild Disk to recover."
                );

                break;

            case RAIDModeManager.RAIDMode.RAID5:

                UpdateExplanation(
                    "RAID 5: Disk 1 has failed!\n" +
                    "The array remains available in " +
                    "degraded mode. Missing blocks can " +
                    "be reconstructed using surviving " +
                    "data and distributed parity.\n" +
                    "Press Rebuild Disk to recover."
                );

                break;
        }
    }

    private List<GameObject> GetSimulationBlocks(
        RAIDModeManager.RAIDMode mode)
    {
        List<GameObject> blocks =
            new List<GameObject>();

        string prefix = "";

        switch (mode)
        {
            case RAIDModeManager.RAIDMode.RAID0:
                prefix = "DataBlock_A";
                break;

            case RAIDModeManager.RAIDMode.RAID1:
                prefix = "RAID1_";
                break;

            case RAIDModeManager.RAIDMode.RAID5:
                prefix = "RAID5_";
                break;

            default:
                return blocks;
        }

        foreach (Transform child in transform)
        {
            if (child.name.StartsWith(prefix) &&
                child.gameObject.activeSelf)
            {
                blocks.Add(child.gameObject);
            }
        }

        return blocks;
    }

    public void RebuildDisk()
    {
        if (!isFailed)
        {
            UpdateExplanation(
                "Simulate a disk failure first."
            );

            return;
        }

        if (failedMode ==
            RAIDModeManager.RAIDMode.RAID0)
        {
            UpdateExplanation(
                "Recovery is not possible!\n" +
                "RAID 0 does not contain mirrored data " +
                "or parity information. An external " +
                "backup is required."
            );

            return;
        }

        string recoveryMessage = "";

        if (failedMode ==
            RAIDModeManager.RAIDMode.RAID1)
        {
            recoveryMessage =
                "RAID 1 recovery successful!\n" +
                "Data is copied from Disk 2 to the " +
                "replacement disk. Mirroring is restored.";
        }

        if (failedMode ==
            RAIDModeManager.RAIDMode.RAID5)
        {
            // Stripe A: recover missing A1.
            int a2 = 12;
            int parityA = 6;
            int recoveredA1 = a2 ^ parityA;

            // Stripe B: recover missing B1.
            int b2 = 3;
            int parityB = 10;
            int recoveredB1 = b2 ^ parityB;

            // Stripe C: reconstruct missing parity.
            int c1 = 14;
            int c2 = 5;
            int recoveredParityC = c1 ^ c2;

            recoveryMessage =
                "RAID 5 recovery successful!\n" +
                "A1: " + Binary(a2) + " XOR " +
                Binary(parityA) + " = " +
                Binary(recoveredA1) + "\n" +

                "B1: " + Binary(b2) + " XOR " +
                Binary(parityB) + " = " +
                Binary(recoveredB1) + "\n" +

                "Parity C: " + Binary(c1) + " XOR " +
                Binary(c2) + " = " +
                Binary(recoveredParityC) + "\n" +

                "All missing blocks reconstructed.";
        }

        RestoreDisk();

        UpdateExplanation(recoveryMessage);
    }

    private string Binary(int value)
    {
        return Convert.ToString(value, 2)
            .PadLeft(4, '0');
    }

    private void RestoreDisk()
    {
        foreach (GameObject block in hiddenBlocks)
        {
            if (block != null)
                block.SetActive(true);
        }

        hiddenBlocks.Clear();

        if (diskRenderer != null &&
            originalMaterial != null)
        {
            diskRenderer.sharedMaterial =
                originalMaterial;
        }

        isFailed = false;

        failedMode = RAIDModeManager.RAIDMode.None;
    }

    public void ClearFailure()
    {
        RestoreDisk();
    }

    public void ResetFailure()
    {
        RestoreDisk();

        UpdateExplanation(
            "Failure demonstration reset. " +
            "Disk 1 has returned to its original state."
        );
    }

    private void UpdateExplanation(string message)
    {
        Debug.Log("[Disk Failure] " + message);

        OnExplanationChanged?.Invoke(message);
    }
}
