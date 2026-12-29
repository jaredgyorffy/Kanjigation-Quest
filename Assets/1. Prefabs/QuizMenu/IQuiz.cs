
using System;

public interface IQuiz
{
    public void InitializeQuiz(QuizConfiguration config, QuizMenu menu);
    public void SetQuestionType(QuestionType type);
    public void SetInformationText(string text);
    public (bool, bool, string) OnPressSubmit(string answer);
    public bool CheckAnswer(string userAnswer);
    public void SetNextQuestion(Question quesiton);
    public void PrepareNextQuestion(QuestionDifficulty questionDifficulty = QuestionDifficulty.Medium);
    public void ToggleHint(bool hintVisible);
    public bool Perfect {get;}
}
