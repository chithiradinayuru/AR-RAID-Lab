
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class RAIDTapIdentify : MonoBehaviour
{
    [Header("Camera Reference")]
    public Camera arCamera;

    [Header("UI References")]
    public TMP_Text titleText;
    public TMP_Text explanationText;

    [Header("Overlay Panels")]
    public GameObject comparisonPanel;
    public GameObject quizPanel;

    private void Update()
    {
        // Do not identify objects behind open UI panels.
        if (comparisonPanel != null &&
            comparisonPanel.activeInHierarchy)
            return;

        if (quizPanel != null &&
            quizPanel.activeInHierarchy)
            return;

        // Android touch input
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase != TouchPhase.Began)
                return;

            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(
                    touch.fingerId))
                return;

            IdentifyComponent(touch.position);
        }

        // Mouse input for XR Simulation
        else if (Input.touchCount == 0 &&
                 Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            IdentifyComponent(Input.mousePosition);
        }
    }

    private void IdentifyComponent(Vector2 screenPosition)
    {
        if (arCamera == null)
            return;

        Ray ray =
            arCamera.ScreenPointToRay(screenPosition);

        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit, 100f))
            return;

        RAID0Controller raidSystem =
            hit.collider.GetComponentInParent<RAID0Controller>();

        // Ignore objects outside the RAID system.
        if (raidSystem == null)
            return;

        string objectName = hit.collider.gameObject.name;

        if (objectName.Contains("Parity"))
        {
            ShowInformation(
                "Parity Block",
                "Parity contains calculated redundancy " +
                "information. RAID 5 uses XOR parity " +
                "to reconstruct missing data after " +
                "a single disk failure.");
        }
        else if (
            objectName.StartsWith("DataBlock") ||
            objectName.StartsWith("RAID1_") ||
            objectName.StartsWith("RAID5_"))
        {
            ShowInformation(
                "Data Block",
                "A data block represents a portion " +
                "of stored information. RAID distributes " +
                "or mirrors these blocks depending " +
                "on the selected RAID level.");
        }
        else if (objectName == "Disk1")
        {
            ShowInformation(
                "Disk 1",
                "The first physical storage disk. " +
                "Its stored information depends on " +
                "the selected RAID configuration.");
        }
        else if (objectName == "Disk2")
        {
            ShowInformation(
                "Disk 2",
                "The second physical storage disk. " +
                "It works together with Disk 1 " +
                "to distribute or mirror data.");
        }
        else if (objectName == "Disk3")
        {
            ShowInformation(
                "Disk 3",
                "The additional storage disk used " +
                "in the RAID 5 simulation. It stores " +
                "both data and distributed parity.");
        }
        else if (objectName == "RAIDController")
        {
            ShowInformation(
                "RAID Controller",
                "The RAID controller manages data " +
                "distribution, mirroring, parity " +
                "calculation and recovery operations.");
        }
        else if (objectName == "BasePlatform")
        {
            ShowInformation(
                "RAID Storage System",
                "This platform represents the storage " +
                "system containing multiple disks " +
                "working together as a RAID array.");
        }
    }

    private void ShowInformation(
        string componentTitle,
        string description)
    {
        if (titleText != null)
            titleText.text = componentTitle;

        if (explanationText != null)
            explanationText.text = description;

        Debug.Log("Component identified: " + componentTitle);
    }
}