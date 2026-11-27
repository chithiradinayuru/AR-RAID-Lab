
using UnityEngine;
using TMPro;

public class RAID5UIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text explanationText;

    [Header("Mode Manager")]
    public RAIDModeManager modeManager;

    private RAID5Controller raid5;

    private void OnDisable()
    {
        if (raid5 != null)
            raid5.OnExplanationChanged -= UpdateExplanation;

        raid5 = null;
    }

    private bool FindController()
    {
        RAID5Controller found =
            FindAnyObjectByType<RAID5Controller>();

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
            RAIDModeManager.RAIDMode.RAID5))
        {
            return false;
        }

        if (raid5 != found)
        {
            if (raid5 != null)
                raid5.OnExplanationChanged -= UpdateExplanation;

            raid5 = found;
            raid5.OnExplanationChanged += UpdateExplanation;
        }

        if (titleText != null)
            titleText.text =
                "RAID 5 - Distributed Parity";

        return true;
    }

    public void StartRAID5()
    {
        if (FindController())
            raid5.StartRAID5();
    }

    public void NextStepRAID5()
    {
        if (FindController())
            raid5.NextStep();
    }

    public void ResetRAID5()
    {
        if (FindController())
            raid5.ResetRAID5();
    }

    private void UpdateExplanation(string message)
    {
        if (modeManager != null &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.RAID5 &&
            modeManager.currentMode !=
                RAIDModeManager.RAIDMode.None)
        {
            return;
        }

        if (explanationText != null)
            explanationText.text = message;
    }
}
