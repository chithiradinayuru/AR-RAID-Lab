
using UnityEngine;
using TMPro;

public class DiskFailureUIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text explanationText;

    [Header("Mode Manager")]
    public RAIDModeManager modeManager;

    private DiskFailureController failureController;

    private void OnDisable()
    {
        if (failureController != null)
        {
            failureController.OnExplanationChanged
                -= UpdateExplanation;
        }

        failureController = null;
    }

    private bool FindController()
    {
        DiskFailureController found =
            FindAnyObjectByType<DiskFailureController>();

        if (found == null)
        {
            UpdateExplanation(
                "Place the RAID system on a surface first."
            );

            return false;
        }

        if (modeManager == null)
            modeManager = GetComponent<RAIDModeManager>();

        if (modeManager == null)
        {
            Debug.LogError(
                "RAID Mode Manager is missing!"
            );

            return false;
        }

        if (failureController != found)
        {
            if (failureController != null)
            {
                failureController.OnExplanationChanged
                    -= UpdateExplanation;
            }

            failureController = found;

            failureController.OnExplanationChanged
                += UpdateExplanation;
        }

        return true;
    }

    public void SimulateFailure()
    {
        if (!FindController())
            return;

        if (modeManager.currentMode ==
            RAIDModeManager.RAIDMode.None)
        {
            UpdateExplanation(
                "Select and complete a RAID simulation first."
            );

            return;
        }

        failureController.SimulateFailure(
            modeManager.currentMode
        );

        if (failureController.IsFailed)
        {
            if (titleText != null)
            {
                titleText.text =
                    GetModeName() + " - Disk Failure";
            }
        }
    }

    public void RebuildDisk()
    {
        if (!FindController())
            return;

        bool wasFailed = failureController.IsFailed;

        failureController.RebuildDisk();

        if (wasFailed && !failureController.IsFailed)
        {
            if (titleText != null)
            {
                titleText.text =
                    GetModeName() + " - Data Recovery";
            }
        }
    }

    public void ResetFailure()
    {
        if (!FindController())
            return;

        failureController.ResetFailure();

        if (titleText != null)
        {
            titleText.text =
                GetModeName() + " - Failure Demonstration";
        }
    }

    private string GetModeName()
    {
        switch (modeManager.currentMode)
        {
            case RAIDModeManager.RAIDMode.RAID0:
                return "RAID 0";

            case RAIDModeManager.RAIDMode.RAID1:
                return "RAID 1";

            case RAIDModeManager.RAIDMode.RAID5:
                return "RAID 5";

            default:
                return "RAID Lab";
        }
    }

    private void UpdateExplanation(string message)
    {
        if (explanationText != null)
            explanationText.text = message;
    }
}
