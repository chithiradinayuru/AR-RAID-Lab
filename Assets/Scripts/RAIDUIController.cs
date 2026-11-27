
using UnityEngine;
using TMPro;

public class RAIDUIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text explanationText;

    [Header("Mode Manager")]
    public RAIDModeManager modeManager;

    private RAID0Controller raid0;

    private void OnDisable()
    {
        if (raid0 != null)
            raid0.OnExplanationChanged -= UpdateExplanation;

        raid0 = null;
    }

    private bool FindController()
    {
        RAID0Controller found =
            FindAnyObjectByType<RAID0Controller>();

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
            RAIDModeManager.RAIDMode.RAID0))
        {
            return false;
        }

        if (raid0 != found)
        {
            if (raid0 != null)
                raid0.OnExplanationChanged -= UpdateExplanation;

            raid0 = found;
            raid0.OnExplanationChanged += UpdateExplanation;
        }

        if (titleText != null)
            titleText.text = "RAID 0 - Data Striping";

        return true;
    }

    public void StartRAID0()
    {
        if (FindController())
            raid0.StartRAID0();
    }

    public void NextStep()
    {
        if (FindController())
            raid0.NextStep();
    }

    public void ResetRAID0()
    {
        if (FindController())
            raid0.ResetRAID0();
    }

    private void UpdateExplanation(string message)
    {
        if (modeManager != null &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.RAID0 &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.None)
        {
            return;
        }

        if (explanationText != null)
            explanationText.text = message;
    }
}
