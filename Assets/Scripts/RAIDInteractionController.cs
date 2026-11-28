
using UnityEngine;
using TMPro;

public class RAIDInteractionController : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float rotationStep = 30f;
    public float scaleStep = 0.15f;
    public float minimumScale = 0.5f;
    public float maximumScale = 2f;

    [Header("UI Reference")]
    public TMP_Text explanationText;

    private Transform raidModel;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private float currentScale = 1f;

    private bool FindModel()
    {
        RAID0Controller controller =
            FindAnyObjectByType<RAID0Controller>();

        if (controller == null)
        {
            ShowMessage(
                "Place the RAID system on a surface first.");

            return false;
        }

        Transform foundModel = controller.transform;

        if (raidModel != foundModel)
        {
            raidModel = foundModel;

            originalRotation = raidModel.rotation;
            originalScale = raidModel.localScale;

            currentScale = 1f;
        }

        return true;
    }

    public void RotateLeft()
    {
        if (!FindModel())
            return;

        raidModel.Rotate(
            Vector3.up,
            -rotationStep,
            Space.World);
    }

    public void RotateRight()
    {
        if (!FindModel())
            return;

        raidModel.Rotate(
            Vector3.up,
            rotationStep,
            Space.World);
    }

    public void IncreaseScale()
    {
        if (!FindModel())
            return;

        currentScale = Mathf.Clamp(
            currentScale + scaleStep,
            minimumScale,
            maximumScale);

        ApplyScale();
    }

    public void DecreaseScale()
    {
        if (!FindModel())
            return;

        currentScale = Mathf.Clamp(
            currentScale - scaleStep,
            minimumScale,
            maximumScale);

        ApplyScale();
    }

    private void ApplyScale()
    {
        raidModel.localScale =
            originalScale * currentScale;
    }

    public void ResetTransform()
    {
        if (!FindModel())
            return;

        raidModel.rotation = originalRotation;
        raidModel.localScale = originalScale;

        currentScale = 1f;
    }

    private void ShowMessage(string message)
    {
        if (explanationText != null)
        {
            explanationText.text = message;
        }

        Debug.Log(message);
    }
}
