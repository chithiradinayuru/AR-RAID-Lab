
using UnityEngine;
using TMPro;

public class RAIDModeManager : MonoBehaviour
{
    public enum RAIDMode
    {
        None,
        RAID0,
        RAID1,
        RAID5
    }

    public RAIDMode currentMode = RAIDMode.None;

    [Header("UI References")]
    public TMP_Text explanationText;

    private RAID0Controller raid0;
    private RAID1Controller raid1;
    private RAID5Controller raid5;

    private DiskFailureController failureController;

    public bool SwitchMode(RAIDMode newMode)
    {
        raid0 = FindAnyObjectByType<RAID0Controller>();
        raid1 = FindAnyObjectByType<RAID1Controller>();
        raid5 = FindAnyObjectByType<RAID5Controller>();

        failureController =
            FindAnyObjectByType<DiskFailureController>();

        if (raid0 == null ||
            raid1 == null ||
            raid5 == null ||
            raid5.disk3 == null ||
            failureController == null)
        {
            ShowWarning(
                "Place the RAID system on a surface first " +
                "and check controller references."
            );

            return false;
        }

        // Protect the active failure demonstration.
        if (failureController.IsFailed)
        {
            if (currentMode == newMode)
            {
                ShowWarning(
                    "Disk 1 has failed! " +
                    "Rebuild Disk or Reset Failure " +
                    "before continuing this simulation."
                );

                return false;
            }

            // Clear the failure before switching modes.
            failureController.ClearFailure();
        }

        if (currentMode == newMode)
            return true;

        currentMode = newMode;

        // Stop and clear inactive simulations.
        if (newMode != RAIDMode.RAID0)
            raid0.ResetRAID0();

        if (newMode != RAIDMode.RAID1)
            raid1.ResetRAID1();

        if (newMode != RAIDMode.RAID5)
            raid5.ResetRAID5();

        // Show Disk 3 only for RAID 5.
        raid5.disk3.gameObject.SetActive(
            newMode == RAIDMode.RAID5
        );

        // Resize the platform.
        Transform basePlatform =
            raid5.transform.Find("BasePlatform");

        if (basePlatform != null)
        {
            Vector3 position =
                basePlatform.localPosition;

            Vector3 scale =
                basePlatform.localScale;

            if (newMode == RAIDMode.RAID5)
            {
                position.x = 0.15f;
                scale.x = 1.0f;
            }
            else
            {
                position.x = 0f;
                scale.x = 0.7f;
            }

            basePlatform.localPosition = position;
            basePlatform.localScale = scale;
        }

        Debug.Log(
            "Active RAID Mode: " + currentMode
        );

        return true;
    }

    private void ShowWarning(string message)
    {
        Debug.LogWarning(message);

        if (explanationText != null)
            explanationText.text = message;
    }
}
