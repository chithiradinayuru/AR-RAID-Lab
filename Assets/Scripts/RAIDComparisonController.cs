
using UnityEngine;
using TMPro;

public class RAIDComparisonController : MonoBehaviour
{
    [Header("Comparison Panel")]
    public GameObject comparisonPanel;

    [Header("Capacity UI")]
    public TMP_Text diskCapacityText;
    public TMP_Text raid0Text;
    public TMP_Text raid1Text;
    public TMP_Text raid5Text;

    [Header("Challenge UI")]
    public TMP_Text scenarioText;
    public TMP_Text feedbackText;

    private int diskCapacityGB = 1000;
    private int currentScenario = 0;

    private readonly string[] scenarios =
    {
        "A video editor needs fast storage for " +
        "temporary files. Original files are " +
        "backed up elsewhere. Which RAID level " +
        "is suitable?",

        "A small office has two disks and needs " +
        "its documents to remain available if " +
        "one disk fails. Which RAID level " +
        "is suitable?",

        "A file server has three disks and needs " +
        "a balance between storage capacity " +
        "and single-disk fault tolerance. " +
        "Which RAID level is suitable?"
    };

    private readonly int[] correctAnswers =
    {
        0, 1, 5
    };

    private readonly string[] explanations =
    {
        "RAID 0 provides striping and full " +
        "usable capacity, but no redundancy.",

        "RAID 1 stores identical copies on " +
        "both disks, allowing one disk to fail.",

        "RAID 5 distributes parity and data " +
        "across disks and tolerates one disk failure."
    };

    private void Start()
    {
        UpdateComparison();
        ShowScenario();

        if (comparisonPanel != null)
            comparisonPanel.SetActive(false);
    }

    public void OpenComparison()
    {
        if (comparisonPanel == null)
        {
            Debug.LogError(
                "Comparison panel is missing!"
            );

            return;
        }

        comparisonPanel.SetActive(true);

        UpdateComparison();
        ShowScenario();
    }

    public void CloseComparison()
    {
        if (comparisonPanel != null)
            comparisonPanel.SetActive(false);
    }

    public void SetCapacity500GB()
    {
        SetCapacity(500);
    }

    public void SetCapacity1TB()
    {
        SetCapacity(1000);
    }

    public void SetCapacity2TB()
    {
        SetCapacity(2000);
    }

    public void SetCapacity4TB()
    {
        SetCapacity(4000);
    }

    private void SetCapacity(int capacity)
    {
        diskCapacityGB = capacity;
        UpdateComparison();
    }

    private string FormatCapacity(int capacityGB)
    {
        if (capacityGB >= 1000)
        {
            return (capacityGB / 1000f)
                .ToString("0.##") + " TB";
        }

        return capacityGB + " GB";
    }

    private void UpdateComparison()
    {
        // RAID 0: two disks, full usable capacity.
        int raid0Capacity = 2 * diskCapacityGB;

        // RAID 1: two mirrored disks.
        int raid1Capacity = diskCapacityGB;

        // RAID 5: three disks, one disk's
        // equivalent capacity used for parity.
        int raid5Capacity = (3 - 1) * diskCapacityGB;

        if (diskCapacityText != null)
        {
            diskCapacityText.text =
                "Capacity of each disk: " +
                FormatCapacity(diskCapacityGB);
        }

        if (raid0Text != null)
        {
            raid0Text.text =
                "<b><color=#60A5FA>RAID 0 - Striping</color></b>\n" +
                "2 disks | Usable: " +
                FormatCapacity(raid0Capacity) + "\n" +
                "Efficiency: 100% | Fault tolerance: 0\n" +
                "High performance, no redundancy.";
        }

        if (raid1Text != null)
        {
            raid1Text.text =
                "<b><color=#4ADE80>RAID 1 - Mirroring</color></b>\n" +
                "2 disks | Usable: " +
                FormatCapacity(raid1Capacity) + "\n" +
                "Efficiency: 50% | Fault tolerance: 1\n" +
                "Redundancy through identical copies.";
        }

        if (raid5Text != null)
        {
            raid5Text.text =
                "<b><color=#C084FC>RAID 5 - Distributed Parity</color></b>\n" +
                "3 disks | Usable: " +
                FormatCapacity(raid5Capacity) + "\n" +
                "Efficiency: 66.7% | Fault tolerance: 1\n" +
                "Balanced capacity and redundancy.";
        }
    }

    private void ShowScenario()
    {
        if (scenarioText != null)
        {
            scenarioText.text =
                "<b>Scenario " +
                (currentScenario + 1) +
                " of " + scenarios.Length +
                "</b>\n" +
                scenarios[currentScenario];
        }

        if (feedbackText != null)
        {
            feedbackText.text =
                "Select the most suitable RAID level.";

            feedbackText.color = Color.white;
        }
    }

    public void SelectRAID0()
    {
        CheckAnswer(0);
    }

    public void SelectRAID1()
    {
        CheckAnswer(1);
    }

    public void SelectRAID5()
    {
        CheckAnswer(5);
    }

    private void CheckAnswer(int selectedRAID)
    {
        if (feedbackText == null)
            return;

        if (selectedRAID ==
            correctAnswers[currentScenario])
        {
            feedbackText.text =
                "Correct! " +
                explanations[currentScenario];

            feedbackText.color =
                new Color32(74, 222, 128, 255);
        }
        else
        {
            feedbackText.text =
                "Incorrect. Consider the capacity, " +
                "number of disks and fault tolerance. " +
                "Try again.";

            feedbackText.color =
                new Color32(248, 113, 113, 255);
        }
    }

    public void NextScenario()
    {
        currentScenario =
            (currentScenario + 1) % scenarios.Length;

        ShowScenario();
    }
}
