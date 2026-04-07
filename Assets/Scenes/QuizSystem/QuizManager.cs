// QuizManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI scoreText;
    public GameObject quizPanel;
    public GameObject layerSelectionPanel;
    public Button backToLayerButton;
    public Button mainMenuButton;


    [Header("Quiz Settings")]
    public string selectedLayer;
    public QuestionData[] allQuestions;

    private List<QuestionData> questionsForLayer = new List<QuestionData>();
    private QuestionData currentQuestion;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        // Show layer selection UI first
        quizPanel.SetActive(false);
        layerSelectionPanel.SetActive(true);
    }

    // Called when a layer button is clicked (e.g., from UI)
    public void SelectLayer(string layer)
    {
        selectedLayer = layer;

        questionsForLayer = allQuestions
            .Where(q => q.layerName.Equals(selectedLayer, System.StringComparison.OrdinalIgnoreCase))
            .OrderBy(q => Random.value)
            .ToList();

        if (questionsForLayer.Count == 0)
        {
            questionText.text = "No questions found for layer: " + selectedLayer;
            return;
        }

        layerSelectionPanel.SetActive(false);
        quizPanel.SetActive(true);

        currentQuestionIndex = 0;
        score = 0;

        // Make sure answer buttons are visible again
        foreach (Button btn in answerButtons)
        {
            btn.gameObject.SetActive(true);
        }

        // Hide back button initially
        backToLayerButton.gameObject.SetActive(false);

        LoadQuestion();
    }


    void LoadQuestion()
    {
        if (currentQuestionIndex >= questionsForLayer.Count)
        {
            EndQuiz();
            return;
        }

        currentQuestion = questionsForLayer[currentQuestionIndex];

        questionText.text = currentQuestion.question;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = currentQuestion.options[i];
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(index));
        }

        UpdateScoreUI();
    }

    void CheckAnswer(int selectedIndex)
    {
        if (selectedIndex == currentQuestion.correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;
        LoadQuestion();
    }

    void UpdateScoreUI()
    {
        scoreText.text = $"Score: {score} / {questionsForLayer.Count}";
    }

    void EndQuiz()
    {
        questionText.text = $"Quiz Complete!\nFinal Score: {score} / {questionsForLayer.Count}";

        // Disable all answer buttons
        foreach (Button btn in answerButtons)
        {
            btn.gameObject.SetActive(false);
        }

        // Show back to layer selection button
        backToLayerButton.gameObject.SetActive(true);
    }


    public void RetryQuiz()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToLayerSelection()
    {
        quizPanel.SetActive(false);
        layerSelectionPanel.SetActive(true);

        // Reset all answer buttons
        foreach (Button btn in answerButtons)
        {
            btn.gameObject.SetActive(true);
        }

        // Reset score UI
        scoreText.text = "";

        // Hide back button again
        backToLayerButton.gameObject.SetActive(false);
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainManu");
    }


}
