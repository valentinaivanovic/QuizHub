import React, { useEffect, useState } from "react";
import axiosInstance from "../../../../axios";
import Question from "../../../../Models/Question";
import Answer from "../../../../Models/Answer";
const QuizResult = ({ attempt }) => {
  const [questions, setQuestions] = useState([]); 
  const [loading, setLoading] = useState(true);

  const quizId = attempt.information.quizID;

  useEffect(() => {
    const fetchData = async () => {


    try {
        const solutionPromises = attempt.quizSolutionAttempt.questionSolutions.map(id =>
                    axiosInstance.get(`questions/${id}/solution`)
                );

      const rawSolutions = (await Promise.all(solutionPromises)).map(r => r.data);

      const hydratedQuestions = rawSolutions.map(sol => {
        const q = new Question({
          questionID: sol.questionID,
          text: sol.questionText,
          type: sol.questionType,
          category: sol.categoryName,
          answer: sol.answers[0],
          answers: Answer.fromJsonArray(sol.answers)
        });

        if (q.type==="MultipleChoice" || q.type==="SingleChoice") {
          q.userAnswers = sol.userAnswers;
        }
        else{
          q.userAnswer = new Answer({
            answerText: sol.userAnswers[0],
          });
        }

        console.log(q);

        return q;
      });

      setQuestions(hydratedQuestions);
      } catch (err) {
        console.error("Failed to fetch quiz result details", err);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [attempt, quizId]);

  if (loading) return <p>Loading quiz results...</p>;

  return (
    <div className="container mt-4">
      <div className="card mb-4">
        <div className="card-body">
          <h2>{attempt.information.quizTitle}</h2>
          <p>{attempt.information.quizDescription}</p>
          <p><strong>Difficulty:</strong> {attempt.information.difficultyLevel}</p>
          <p><strong>Number of questions:</strong> {questions?.length}</p>
        </div>
      </div>

      <div className="card mb-4">
        <div className="card-body">
          <p><strong>Score:</strong> {attempt.quizSolutionAttempt.scorePoints} points ({attempt.quizSolutionAttempt.scorePercentage}%)</p>
          <p><strong>Correct:</strong> {attempt.quizSolutionAttempt.numberOfCorrectAnswers} / {attempt.quizSolutionAttempt.numberOfAllAnswers}</p>
          <p><strong>Wrong:</strong> {attempt.quizSolutionAttempt.numberOfBadAnswers}</p>
          <p><strong>Duration:</strong>{" "}{attempt.quizSolutionAttempt.duration ? `${attempt.quizSolutionAttempt.duration.hours || 0}h ${attempt.quizSolutionAttempt.duration.minutes || 0}m ${attempt.quizSolutionAttempt.duration.seconds || 0}s` : "N/A"}</p>
          <p><strong>Attempt Date:</strong> {new Date(attempt.quizSolutionAttempt.attemptDate).toLocaleString()}</p>
        </div>
      </div>

      {questions.map((q) => (
        <div key={q.questionID} className="card mb-3">
          <div className="card-body">
            <div className="card mb-3 border border-secondary">
                <h5 className="mt-1">{q.text}</h5>
            </div>
            <div className="card mb-3 border border-secondary">
                <h6 className="mt-1">Question Type : {q.type}</h6>
            </div>
            <p className="mb-3"><b>Answers:</b></p>
            
            {(q.type === "MultipleChoice"|| q.type==="SingleChoice") ? (
                <div>
                    
                {q.answers.map(a => (
                    <p  key={a.answerID} className={a.isCorrect ? "card text-success border border-secondary": "card border border-secondary "}>
                    <b>{a.answerText}</b>
                    </p>
                ))}
                </div>
            ):
             (<div>
                <p  key={q.answer.answerID} className={q.answer.isCorrect ? "card text-success border border-secondary": "card border border-secondary "}>
                    <b>{q.answer.answerText}</b>
                </p>
              </div>)
            }

            <p><strong>Your Answer(s):</strong></p>
            {(q.type === "MultipleChoice" || q.type==="SingleChoice") ? (
              q.userAnswers.length > 0 ? (
                <div >
                  {q.userAnswers.map((ua, i) => (
                    <p
                      key={i}
                      className={
                        q.answers.find(a => a.answerText === ua && a.isCorrect)
                          ? "text-success card mb-3 border border-secondary"
                          : "text-danger card mb-3 border border-secondary"
                      }
                    >
                      <b>{ua}</b>
                    </p>
                  ))}
                </div>
              ) : (
                <p className="card mb-3 border border-secondary text-muted">No answer submitted</p>
              )
            ) : q.userAnswer ? (
              <p
                className={
                    (q.answer.answerText === q.userAnswer.answerText)
                    ? "text-success card mb-3 border border-secondary"
                    : "text-danger card mb-3 border border-secondary"
                }
              >
                <b>{q.userAnswer.answerText}</b>
              </p>
            ) : (
              <p className="text-muted card mb-3 border border-secondary">No answer submitted</p>
            )}
          </div>
        </div>
      ))}
    </div>
  );
};

export default QuizResult;