
using UnityEngine;

public class RAIDModeManager : MonoBehaviour
{
    public enum RAIDMode
    {
        None,
        RAID0,
        RAID1
    }

    public RAIDMode currentMode = RAIDMode.None;

    private RAID0Controller raid0;
    private RAID1Controller raid1;

    public bool SwitchMode(RAIDMode newMode)
    {
        raid0 = FindAnyObjectByType<RAID0Controller>();
        raid1 = FindAnyObjectByType<RAID1Controller>();

        if (raid0 == null || raid1 == null)
        {
            Debug.LogWarning(
                "Place the RAID system on a surface first."
            );

            return false;
        }

        if (currentMode == newMode)
            return true;

        if (newMode == RAIDMode.RAID0)
        {
            raid1.ResetRAID1();
        }
        else if (newMode == RAIDMode.RAID1)
        {
            raid0.ResetRAID0();
        }

        currentMode = newMode;

        Debug.Log("Active RAID Mode: " + currentMode);

        return true;
    }
}
