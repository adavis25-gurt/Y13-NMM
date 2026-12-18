using System.Collections.Generic;
using UnityEngine;

public class Quiz : MonoBehaviour
{
    List<QuizQuestion> quiz_set_1 = new List<QuizQuestion>();
    Dictionary<int, string> funfact = new Dictionary<int, string>();
    private int qNum = 0;

    Dictionary<int, string> funFacts = new Dictionary<int, string>
    {
        [0] = "default"
    };

    private void OnEnable()
    {
        SceneSwitcher.Instance.sceneLoaded.AddListener(onSceneSwitched);
    }

    void Start()
    {
        addQuestion(quiz_set_1, "GENERIC QUESTION", "ANSWER", "WRONG (1)", "WRONG (2)", "WRONG (3)", "HINT");
    }

    void addQuestion(List<QuizQuestion> quiz, string questionString, string rightAnswer, string wrongAnswer1,  string wrongAnswer2, string wrongAnswer3, string hint)
    {
        QuizQuestion question = new QuizQuestion();
        question.question = questionString;
        question.answer = rightAnswer;
        question.wrongA = wrongAnswer1;
        question.wrongB = wrongAnswer2;
        question.wrongC = wrongAnswer3;
        question.hint = hint;
        question.id = qNum;

        quiz.Add(question);
        qNum++;
    }

    string GetFunFact(int id_)
    {
        foreach (KeyValuePair<int, string>kvp in funfact)
        {
            if (kvp.Key == id_) { return funfact[kvp.Key]; }
        }
        return "";
    }

    void onSceneSwitched(string argv)
    {
        print(argv); //MAKE DIALOGUE TEXT BE ARGV TO TEST ON PHONE
        Dialogue.scr_text(argv);
    }

    struct QuizQuestion
    {
        public string question, answer, wrongA, wrongB, wrongC, hint;
        public int id;
    }
}
