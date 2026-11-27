
using UnityEngine;
using TMPro;

public class RAID1UIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text explanationText;

    [Header("Mode Manager")]
    public RAIDModeManager modeManager;

    private RAID1Controller raid1;

    private void OnDisable()
    {
        if (raid1 != null)
            raid1.OnExplanationChanged -= UpdateExplanation;

        raid1 = null;
    }

    private bool FindController()
    {
        RAID1Controller found =
            FindAnyObjectByType<RAID1Controller>();

        if (found == null)
        {
            if (explanationText != null)
                explanationText.text =
                    "Place the RAID system on a surface first.";

            return false;
        }

        if (modeManager == null)
            modeManager = GetComponent<RAIDModeManager>();

        if (modeManager == null)
        {
            Debug.LogError("RAID Mode Manager is missing!");
            return false;
        }

        if (!modeManager.SwitchMode(
            RAIDModeManager.RAIDMode.RAID1))
        {
            return false;
        }

        if (raid1 != found)
        {
            if (raid1 != null)
                raid1.OnExplanationChanged -= UpdateExplanation;

            raid1 = found;
            raid1.OnExplanationChanged += UpdateExplanation;
        }

        if (titleText != null)
            titleText.text = "RAID 1 - Disk Mirroring";

        return true;
    }

    public void StartRAID1()
    {
        if (FindController())
            raid1.StartRAID1();
    }

    public void NextStepRAID1()
    {
        if (FindController())
            raid1.NextStep();
    }

    public void ResetRAID1()
    {
        if (FindController())
            raid1.ResetRAID1();
    }

    private void UpdateExplanation(string message)
    {
        if (modeManager != null &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.RAID1 &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.None)
        {
            return;
        }

        if (explanationText != null)
            explanationText.text = message;
    }
}
