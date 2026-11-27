
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RAIDQuizController : MonoBehaviour
{
    [Header("Quiz Panel")]
    public GameObject quizPanel;

    [Header("Quiz Text References")]
    public TMP_Text titleText;
    public TMP_Text progressText;
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public TMP_Text resultText;

    [Header("Answer Buttons - A, B, C, D")]
    public Button[] answerButtons = new Button[4];

    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button closeButton;

    private TMP_Text[] answerLabels;
    private TMP_Text nextButtonLabel;

    private int currentQuestion;
    private int selectedAnswer = -1;
    private int score;

    private bool isPostQuiz;
    private bool quizActive;

    private Question[] activeQuestions;

    private const string PreScoreKey = "RAID_PreQuizScore";
    private const string PostScoreKey = "RAID_PostQuizScore";

    private class Question
    {
        public string text;
        public string[] options;
        public int correctAnswer;

        public Question(
            string text,
            string a,
            string b,
            string c,
            string d,
            int correctAnswer)
        {
            this.text = text;
            options = new string[] { a, b, c, d };
            this.correctAnswer = correctAnswer;
        }
    }

    // ==========================
    // PRE-QUIZ: 10 QUESTIONS
    // ==========================

    private readonly Question[] preQuestions =
    {
        new Question(
            "What does RAID stand for?",
            "Random Access Internal Disk",
            "Redundant Array of Independent Disks",
            "Rapid Automatic Internet Drive",
            "Remote Array of Integrated Data",
            1),

        new Question(
            "Which RAID level uses striping without redundancy?",
            "RAID 1",
            "RAID 5",
            "RAID 0",
            "RAID 6",
            2),

        new Question(
            "Which RAID level stores identical copies on two disks?",
            "RAID 1",
            "RAID 0",
            "RAID 5",
            "RAID 6",
            0),

        new Question(
            "What is the minimum number of disks required for RAID 5?",
            "One",
            "Two",
            "Four",
            "Three",
            3),

        new Question(
            "What is the usable capacity of RAID 0 with two 1 TB disks?",
            "1 TB",
            "2 TB",
            "500 GB",
            "3 TB",
            1),

        new Question(
            "What is the usable capacity of RAID 1 with two 2 TB disks?",
            "4 TB",
            "1 TB",
            "2 TB",
            "3 TB",
            2),

        new Question(
            "What is the usable capacity of RAID 5 with three 1 TB disks?",
            "2 TB",
            "3 TB",
            "1 TB",
            "500 GB",
            0),

        new Question(
            "What happens when one disk fails in RAID 0?",
            "Data is automatically mirrored",
            "Parity reconstructs the data",
            "The array continues normally",
            "The array fails without built-in recovery",
            3),

        new Question(
            "Which operation is commonly used to calculate RAID 5 parity?",
            "AND",
            "XOR",
            "NOT",
            "OR",
            1),

        new Question(
            "A small office has two disks and requires protection against one disk failure. Which RAID is suitable?",
            "RAID 0",
            "RAID 5",
            "RAID 1",
            "RAID 6",
            2)
    };

    // ==========================
    // POST-QUIZ: 10 QUESTIONS
    // ==========================

    private readonly Question[] postQuestions =
    {
        new Question(
            "What is the main purpose of RAID technology?",
            "Combine disks to improve performance or reliability",
            "Increase monitor resolution",
            "Compress every stored file",
            "Increase processor clock speed",
            0),

        new Question(
            "Which technique distributes successive data blocks across disks in RAID 0?",
            "Mirroring",
            "Encryption",
            "Replication",
            "Striping",
            3),

        new Question(
            "How does RAID 1 provide redundancy?",
            "By distributing parity",
            "By storing identical data on both disks",
            "By compressing data blocks",
            "By storing each block on only one disk",
            1),

        new Question(
            "Which configuration meets the minimum disk requirement for RAID 5?",
            "One disk",
            "Two disks",
            "Three disks",
            "No physical disks",
            2),

        new Question(
            "What is the usable capacity of RAID 0 with two 4 TB disks?",
            "8 TB",
            "4 TB",
            "2 TB",
            "6 TB",
            0),

        new Question(
            "What is the usable capacity of RAID 1 with two 1 TB disks?",
            "2 TB",
            "500 GB",
            "3 TB",
            "1 TB",
            3),

        new Question(
            "What is the usable capacity of RAID 5 with three 2 TB disks?",
            "6 TB",
            "4 TB",
            "2 TB",
            "3 TB",
            1),

        new Question(
            "Why cannot RAID 0 reconstruct missing data after a disk failure?",
            "It has too much parity",
            "It stores three identical copies",
            "It has no redundancy",
            "It uses distributed parity",
            2),

        new Question(
            "Using XOR, what is the parity of binary values 1010 and 1100?",
            "0110",
            "1110",
            "1000",
            "0010",
            0),

        new Question(
            "A server has three disks and requires efficient capacity with protection against one disk failure. Which RAID is suitable?",
            "RAID 0",
            "RAID 6",
            "No RAID",
            "RAID 5",
            3)
    };

    private void Start()
    {
        answerLabels = new TMP_Text[4];

        for (int i = 0; i < 4; i++)
        {
            answerLabels[i] =
                answerButtons[i]
                .GetComponentInChildren<TMP_Text>(true);
        }

        nextButtonLabel =
            nextButton.GetComponentInChildren<TMP_Text>(true);

        quizPanel.SetActive(false);
    }

    public void StartPreQuiz()
    {
        StartQuiz(false);
    }

    public void StartPostQuiz()
    {
        if (!PlayerPrefs.HasKey(PreScoreKey))
        {
            ShowPreQuizRequired();
            return;
        }

        StartQuiz(true);
    }

    private void StartQuiz(bool postQuiz)
    {
        isPostQuiz = postQuiz;

        activeQuestions =
            postQuiz ? postQuestions : preQuestions;

        currentQuestion = 0;
        selectedAnswer = -1;
        score = 0;
        quizActive = true;

        quizPanel.SetActive(true);

        titleText.text =
            postQuiz ? "Post-Quiz" : "Pre-Quiz";

        resultText.gameObject.SetActive(false);

        progressText.gameObject.SetActive(true);
        questionText.gameObject.SetActive(true);
        feedbackText.gameObject.SetActive(true);

        nextButton.gameObject.SetActive(true);
        closeButton.gameObject.SetActive(true);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
        }

        ShowQuestion();
    }

    private void ShowQuestion()
    {
        selectedAnswer = -1;

        Question question =
            activeQuestions[currentQuestion];

        progressText.text =
            "Question " + (currentQuestion + 1) +
            " of " + activeQuestions.Length;

        questionText.text = question.text;

        for (int i = 0; i < 4; i++)
        {
            answerLabels[i].text =
                ((char)('A' + i)) + ". " +
                question.options[i];

            answerButtons[i].image.color =
                new Color32(51, 65, 85, 255);

            answerButtons[i].interactable = true;
        }

        feedbackText.text = "Select an answer.";
        feedbackText.color = Color.white;

        nextButton.interactable = false;

        nextButtonLabel.text =
            currentQuestion == activeQuestions.Length - 1
            ? "Finish Quiz"
            : "Next Question";
    }

    public void SelectAnswerA()
    {
        SelectAnswer(0);
    }

    public void SelectAnswerB()
    {
        SelectAnswer(1);
    }

    public void SelectAnswerC()
    {
        SelectAnswer(2);
    }

    public void SelectAnswerD()
    {
        SelectAnswer(3);
    }

    private void SelectAnswer(int answer)
    {
        if (!quizActive)
            return;

        selectedAnswer = answer;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].image.color =
                i == answer
                ? new Color32(37, 99, 235, 255)
                : new Color32(51, 65, 85, 255);
        }

        feedbackText.text =
            "Answer selected. Press Next to continue.";

        nextButton.interactable = true;
    }

    public void NextQuestion()
    {
        if (!quizActive || selectedAnswer < 0)
            return;

        if (selectedAnswer ==
            activeQuestions[currentQuestion].correctAnswer)
        {
            score++;
        }

        currentQuestion++;

        if (currentQuestion >= activeQuestions.Length)
        {
            FinishQuiz();
        }
        else
        {
            ShowQuestion();
        }
    }

    private void FinishQuiz()
    {
        quizActive = false;

        int percentage =
            Mathf.RoundToInt(
                score * 100f / activeQuestions.Length);

        if (isPostQuiz)
        {
            PlayerPrefs.SetInt(PostScoreKey, score);
        }
        else
        {
            PlayerPrefs.SetInt(PreScoreKey, score);

            // Remove the previous post-quiz result
            // when beginning a new assessment cycle.
            PlayerPrefs.DeleteKey(PostScoreKey);
        }

        PlayerPrefs.Save();

        HideQuestionControls();

        titleText.text = "Assessment Results";

        resultText.gameObject.SetActive(true);

        if (!isPostQuiz)
        {
            resultText.text =
                "<b>Pre-Quiz Completed!</b>\n\n" +
                "Score: " + score + " / 10\n" +
                "Percentage: " + percentage + "%\n\n" +
                "Explore the five RAID learning modules " +
                "before completing the Post-Quiz.";
        }
        else
        {
            int preScore =
                PlayerPrefs.GetInt(PreScoreKey, 0);

            int prePercentage = preScore * 10;
            int postPercentage = score * 10;

            int pointGain =
                postPercentage - prePercentage;

            string relativeGain;

            if (preScore > 0)
            {
                float gain =
                    (score - preScore) * 100f / preScore;

                relativeGain =
                    gain.ToString("+0.0;-0.0;0.0") + "%";
            }
            else
            {
                relativeGain =
                    "N/A (baseline score is zero)";
            }

            resultText.text =
                "<b>Post-Quiz Completed!</b>\n\n" +
                "Pre-Quiz: " + preScore + " / 10\n" +
                "Post-Quiz: " + score + " / 10\n\n" +
                "Pre-Quiz percentage: " +
                prePercentage + "%\n" +
                "Post-Quiz percentage: " +
                postPercentage + "%\n\n" +
                "Percentage point gain: " +
                pointGain.ToString("+0;-0;0") + "\n" +
                "Relative improvement: " +
                relativeGain + "\n\n" +
                "Results saved locally.";
        }

        Debug.Log(
            (isPostQuiz ? "Post-Quiz" : "Pre-Quiz") +
            " completed. Score: " + score + "/10");
    }

    private void HideQuestionControls()
    {
        progressText.gameObject.SetActive(false);
        questionText.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(false);

        nextButton.gameObject.SetActive(false);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }
    }

    private void ShowPreQuizRequired()
    {
        quizActive = false;

        quizPanel.SetActive(true);

        HideQuestionControls();

        titleText.text = "Pre-Quiz Required";

        resultText.gameObject.SetActive(true);

        resultText.text =
            "Please complete the Pre-Quiz before " +
            "attempting the Post-Quiz.";

        closeButton.gameObject.SetActive(true);
    }

    public void CloseQuiz()
    {
        quizActive = false;
        quizPanel.SetActive(false);
    }
}
