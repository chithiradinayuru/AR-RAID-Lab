
using UnityEngine;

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

    private RAID0Controller raid0;
    private RAID1Controller raid1;
    private RAID5Controller raid5;

    public bool SwitchMode(RAIDMode newMode)
    {
        raid0 = FindAnyObjectByType<RAID0Controller>();
        raid1 = FindAnyObjectByType<RAID1Controller>();
        raid5 = FindAnyObjectByType<RAID5Controller>();

        if (raid0 == null ||
            raid1 == null ||
            raid5 == null ||
            raid5.disk3 == null)
        {
            Debug.LogWarning(
                "Place the RAID system on a surface first " +
                "and check controller references."
            );

            return false;
        }

        if (currentMode == newMode)
            return true;

        currentMode = newMode;

        // Stop and clear previous simulations.
        if (newMode != RAIDMode.RAID0)
            raid0.ResetRAID0();

        if (newMode != RAIDMode.RAID1)
            raid1.ResetRAID1();

        if (newMode != RAIDMode.RAID5)
            raid5.ResetRAID5();

        // Show the third disk only in RAID 5.
        raid5.disk3.gameObject.SetActive(
            newMode == RAIDMode.RAID5
        );

        // Adjust the platform for the selected RAID mode.
        Transform basePlatform =
            raid5.transform.Find("BasePlatform");

        if (basePlatform != null)
        {
            Vector3 position = basePlatform.localPosition;
            Vector3 scale = basePlatform.localScale;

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

        Debug.Log("Active RAID Mode: " + currentMode);

        return true;
    }
}
