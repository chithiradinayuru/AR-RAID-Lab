using UnityEngine;
using System.Collections.Generic;

public class RAIDVisualIndicators : MonoBehaviour
{
    [Header("RAID References")]
    public Transform raidController;
    public DiskFailureController diskFailureController;

    [Header("Visual Indicators")]
    public GameObject dataTransferArrow;
    public GameObject failureIndicator;
    public GameObject recoveryIndicator;

    [Header("Animation Settings")]
    public float transferDuration = 0.22f;
    public float recoveryDuration = 2.5f;
    public float controllerLift = 0.12f;
    public float blockLift = 0.07f;

    private HashSet<Transform> knownBlocks =
        new HashSet<Transform>();

    private HashSet<Transform> observedBlocks =
        new HashSet<Transform>();

    private Queue<Transform> transferQueue =
        new Queue<Transform>();

    private Transform currentTarget;

    private float transferElapsed;
    private float recoveryRemaining;

    private void Start()
    {
        if (diskFailureController == null)
        {
            diskFailureController =
                GetComponent<DiskFailureController>();
        }

        SetVisible(dataTransferArrow, false);
        SetVisible(failureIndicator, false);
        SetVisible(recoveryIndicator, false);

        if (diskFailureController != null)
        {
            diskFailureController.OnExplanationChanged
                += OnFailureExplanation;
        }
    }

    private void OnDestroy()
    {
        if (diskFailureController != null)
        {
            diskFailureController.OnExplanationChanged
                -= OnFailureExplanation;
        }
    }

    private void LateUpdate()
    {
        if (diskFailureController == null ||
            raidController == null)
        {
            return;
        }

        bool failed = diskFailureController.IsFailed;

        SetVisible(failureIndicator, failed);

        ObserveNewBlocks(failed);

        if (failed)
        {
            recoveryRemaining = 0f;
            CancelTransfers();
        }
        else
        {
            UpdateTransfer();
        }

        if (!failed && recoveryRemaining > 0f)
        {
            SetVisible(recoveryIndicator, true);

            recoveryRemaining -= Time.deltaTime;
        }
        else
        {
            SetVisible(recoveryIndicator, false);
        }
    }

    private bool IsSimulationBlock(Transform child)
    {
        return child.name.StartsWith("DataBlock_A") ||
               child.name.StartsWith("RAID1_") ||
               child.name.StartsWith("RAID5_");
    }

    private void ObserveNewBlocks(bool failed)
    {
        observedBlocks.Clear();

        foreach (Transform child in transform)
        {
            if (!IsSimulationBlock(child))
            {
                continue;
            }

            observedBlocks.Add(child);

            if (!failed &&
                child.gameObject.activeInHierarchy &&
                !knownBlocks.Contains(child))
            {
                transferQueue.Enqueue(child);

                recoveryRemaining = 0f;
            }
        }

        knownBlocks.Clear();
        knownBlocks.UnionWith(observedBlocks);

        if (observedBlocks.Count == 0)
        {
            CancelTransfers();
        }
    }

    private void UpdateTransfer()
    {
        if (dataTransferArrow == null)
        {
            return;
        }

        if (currentTarget != null &&
            !currentTarget.gameObject.activeInHierarchy)
        {
            currentTarget = null;
        }

        if (currentTarget == null)
        {
            while (transferQueue.Count > 0)
            {
                Transform candidate =
                    transferQueue.Dequeue();

                if (candidate != null &&
                    candidate.gameObject.activeInHierarchy)
                {
                    currentTarget = candidate;
                    transferElapsed = 0f;

                    break;
                }
            }
        }

        if (currentTarget == null)
        {
            SetVisible(dataTransferArrow, false);
            return;
        }

        Vector3 start =
            raidController.localPosition +
            Vector3.up * controllerLift;

        Vector3 end =
            currentTarget.localPosition +
            Vector3.up * blockLift;

        Vector3 direction = end - start;

        direction.y = 0f;

        // Corrected arrow direction
        if (direction.sqrMagnitude > 0.0001f)
        {
            dataTransferArrow.transform.localRotation =
                Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up
                ) * Quaternion.Euler(0f, 90f, 0f);
        }

        float duration =
            Mathf.Max(0.05f, transferDuration);

        float progress =
            Mathf.Clamp01(transferElapsed / duration);

        dataTransferArrow.transform.localPosition =
            Vector3.Lerp(start, end, progress);

        SetVisible(dataTransferArrow, true);

        transferElapsed += Time.deltaTime;

        if (transferElapsed >= duration)
        {
            currentTarget = null;

            SetVisible(dataTransferArrow, false);
        }
    }

    private void CancelTransfers()
    {
        transferQueue.Clear();

        currentTarget = null;
        transferElapsed = 0f;

        SetVisible(dataTransferArrow, false);
    }

    private void OnFailureExplanation(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        if (message.StartsWith("RAID 1 recovery successful!") ||
            message.StartsWith("RAID 5 recovery successful!"))
        {
            recoveryRemaining = recoveryDuration;
        }

        if (message.StartsWith("Failure demonstration reset."))
        {
            recoveryRemaining = 0f;

            SetVisible(recoveryIndicator, false);
        }
    }

    private void SetVisible(GameObject target, bool visible)
    {
        if (target != null &&
            target.activeSelf != visible)
        {
            target.SetActive(visible);
        }
    }
}