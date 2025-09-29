import { useState, useEffect, useRef } from "react";
import { Container, Card, Button, Spinner, Alert } from "react-bootstrap";
import { useParams } from "react-router-dom";
import Question from "../../../../Models/Question";
import QuizResult from "../QuizResult/QuizResult";
import axiosInstance from "../../../../axios";

function SolveQuiz() {
  const { id } = useParams();
  const [quiz, setQuiz] = useState(null);
  const [questions, setQuestions] = useState([]);
  const [quizStarted, setQuizStarted] = useState(false);
  const [quizSolved, setQuizSolved] = useState(false);
  const [quizResult, setQuizResult] = useState(null);
  const [loadingQuiz, setLoadingQuiz] = useState(true);
  const [loadingQuestions, setLoadingQuestions] = useState(false);
  const [errors, setErrors] = useState([]);
  const [timeLeft, setTimeLeft] = useState(null);

  const errorRef = useRef(null);
  const timerRef = useRef(null);

  useEffect(() => {

    const fetchQuiz = async () => {
      setLoadingQuiz(true);
      try {
        const res = await axiosInstance.get(`quizzes/${id}`);
        setQuiz(res.data);
      } catch (err) {
        console.error("Failed to fetch quiz details", err);
      } finally {
        setLoadingQuiz(false);
      }
    };

    fetchQuiz();
  }, [id]);

  useEffect(() => {

    if (quizStarted && timeLeft !== null) {
      if (timeLeft <= 0) {
        sendSolutions();
        clearInterval(timerRef.current);
      } else {
        timerRef.current = setInterval(() => {
          setTimeLeft((prev) => prev - 1);
        }, 1000);
        return () => clearInterval(timerRef.current);
      }
    }

  }, [quizStarted, timeLeft]);

  const formatTime = (seconds) => {
    const h = Math.floor(seconds / 3600);
    const m = Math.floor((seconds % 3600) / 60);
    const s = seconds % 60;

    return `${h > 0 ? h + "h " : ""}${m}m ${s}s`;
  };

  const handleStartQuiz = async () => {

    setLoadingQuestions(true);

    try {
      const res = await axiosInstance.get(`quizzes/${id}/questions`);
      setQuestions(Question.fromJsonArray(res.data));
      setQuizStarted(true);

      const { timeLimit } = quiz;
      const totalSeconds = (timeLimit.days || 0) * 24 * 3600 + (timeLimit.hours || 0) * 3600 +(timeLimit.minutes || 0) * 60 + (timeLimit.seconds || 0);
     
      setTimeLeft(totalSeconds)
    } catch (err) {
      console.error("Failed to fetch questions", err);
    } finally {
      setLoadingQuestions(false);
    }
  };

  const handleFinishQuiz = () => {
    const validationErrors = [];

    questions.forEach((q, index) => {

      if (q.type === "SingleChoice" && !q.userAnswer) {
        validationErrors.push(`Question ${index + 1}: Please select one answer.`);
      }

      if (q.type === "MultipleChoice") {

        if (!q.userAnswers || q.userAnswers.length < 2) {
          validationErrors.push(
            `Question ${index + 1}: Please select at least 2 answers.`
          );
        }

      }

      if (q.type === "TrueFalse" && !q.userAnswer) {
        validationErrors.push(`Question ${index + 1}: Please select True or False.`);
      }

      if (q.type === "FillIn") {

        if (!q.userAnswer || q.userAnswer.trim().length < 3) {
          validationErrors.push(
            `Question ${index + 1}: Please enter at least 3 characters.`
          );
        }

      }

    });

    if (validationErrors.length > 0) {

      setErrors(validationErrors);

      if (errorRef.current) {
        errorRef.current.scrollIntoView({ behavior: "smooth", block: "end" });
      }

      return;
    }

    setErrors([]);
    sendSolutions();
  };

  const sendSolutions = async () => {
    try {
      const totalSeconds =(quiz.timeLimit?.days || 0) * 86400 +(quiz.timeLimit?.hours || 0) * 3600 +(quiz.timeLimit?.minutes || 0) * 60 +(quiz.timeLimit?.seconds || 0);
     
      const remainingSeconds = Math.max(totalSeconds - timeLeft, 0);

      const duration = {
        hours: Math.floor(remainingSeconds / 3600),
        minutes: Math.floor((remainingSeconds % 3600) / 60),
        seconds: remainingSeconds % 60,
      };

      const solvedQuestions = questions.map((q) => q.toSubmissionJSON());

      const payload = {
        Duration: duration,
        SolvesQuestions: solvedQuestions,
      };

      const res = await axiosInstance.post(`quizzes/${id}/solution`, payload);

      setQuizResult(res.data);
      setQuizSolved(true);

    } catch (err) {
      console.error("Failed to submit quiz", err);
    }
  };

  if (loadingQuiz) {
    return (
      <Container className="my-4 d-flex justify-content-center">
        <Spinner animation="border" />
      </Container>
    );
  }

  return (
    <Container className="my-4 d-flex justify-content-center">
      <Card style={{ maxWidth: "600px", width: "100%" }}>
        <Card.Body className="text-center">
          {quizSolved && quizResult ? (
            <QuizResult attempt={quizResult} /> 
          ) : (<div>
            {quizStarted && timeLeft !== null && (
              <h5 className="text-danger">Time Left: {formatTime(timeLeft)}</h5>
            )}
            <Card.Title className="mb-3">{quiz.title}</Card.Title>
            <p><strong>Description:</strong> {quiz.description}</p>
            <p><strong>Difficulty:</strong> {quiz.difficultyLevel}</p>
            <p>
              <strong>Time Limit:</strong>{" "}
              {quiz.timeLimit?.days > 0 && `${quiz.timeLimit.days}d `}
              {quiz.timeLimit?.hours}h {quiz.timeLimit?.minutes}m {quiz.timeLimit?.seconds}s
            </p>
            <p><strong>Number of questions:</strong> {quiz.questionsID?.length}</p>
            <p><strong>Created:</strong> {new Date(quiz.creationDate).toLocaleDateString()}</p>

            {!quizStarted ? (
              <Button
                variant="success"
                onClick={handleStartQuiz}
                disabled={!quiz.available || loadingQuestions}
              >
                {loadingQuestions ? <Spinner animation="border" size="sm" /> : "Start Quiz"}
              </Button>
            ) : (
              <div>

                {errors.length > 0 && (
                  <div ref={errorRef} className="mb-3 text-start">
                    {errors.map((err, i) => (
                      <Alert key={i} variant="danger" className="py-1">
                        {err}
                      </Alert>
                    ))}
                  </div>
                )}
                
                <div className="mt-4">
                  <h5>Questions</h5>
                  {questions.map((q, index) => (
                    <Card key={q.questionID} className="my-3">
                      <Card.Header>
                        <strong>Question {index + 1}</strong> - {q.questionCategory}
                      </Card.Header>
                      <Card.Body>
                        <p><b>Text : </b>{q.text}</p>
                        <p><b>Type : </b>{q.type}</p>
                        <div className="card border border-secondary p-1 mb-1">

                          {q.type === "SingleChoice" && q.answers.length > 0 && (
                            <div>
                              {q.answers.map((ans) => (
                                <div key={ans.answerID} className="form-check">
                                  <input
                                    className="form-check-input border-primary"
                                    type="radio"
                                    name={`question-${q.questionID}`}
                                    value={ans.answerText}
                                    checked={q.userAnswer === ans.answerText}
                                    onChange={() => {
                                      const newQuestions = [...questions];
                                      const qToUpdate = newQuestions.find(qq => qq.questionID === q.questionID);
                                      if (qToUpdate) {
                                        qToUpdate.userAnswer = ans.answerText;
                                      }
                                      setQuestions(newQuestions);
                                    }}
                                  />
                                  <label className="form-check-label">{ans.answerText}</label>
                                </div>
                              ))}
                            </div>
                          )}

                          {q.type === "MultipleChoice" && q.answers.length > 0 && (
                            <div>
                              {q.answers.map((ans) => (
                                <div key={ans.answerID} className="form-check">
                                  <input
                                    className="form-check-input border-primary"
                                    type="checkbox"
                                    value={ans.answerText}
                                    checked={q.userAnswers?.includes(ans.answerText) || false}
                                    onChange={() => {
                                      const newQuestions = [...questions];
                                      const qToUpdate = newQuestions.find(qq => qq.questionID === q.questionID);

                                      if (qToUpdate) {
                                        if (!qToUpdate.userAnswers) qToUpdate.userAnswers = [];

                                        if (qToUpdate.userAnswers.includes(ans.answerText)) {
                                          qToUpdate.userAnswers = qToUpdate.userAnswers.filter(text => text !== ans.answerText);
                                        } else {
                                          qToUpdate.userAnswers.push(ans.answerText);
                                        }
                                      }

                                      setQuestions(newQuestions);
                                    }}
                                  />
                                  <label className="form-check-label">{ans.answerText}</label>
                                </div>
                              ))}
                            </div>
                          )}

                          {q.type === "TrueFalse" && (
                            <div>
                              {["True", "False"].map((val) => (
                                <div key={val} className="form-check">
                                  <input
                                    className="form-check-input border-primary"
                                    type="radio"
                                    name={`question-${q.questionID}`}
                                    value={val}
                                    checked={q.userAnswer === val}
                                    onChange={() => {
                                      const newQuestions = [...questions];
                                      const qToUpdate = newQuestions.find(qq => qq.questionID === q.questionID);
                                      if (qToUpdate) {
                                        qToUpdate.userAnswer = val;
                                      }
                                      setQuestions(newQuestions);
                                    }}
                                  />
                                  <label className="form-check-label">{val}</label>
                                </div>
                              ))}
                            </div>
                          )}

                          {q.type === "FillIn" && (
                            <input
                              type="text"
                              className="form-control "
                              value={q.userAnswer}
                              onChange={(e) => {
                                const newQuestions = [...questions];
                                const qToUpdate = newQuestions.find(qq => qq.questionID === q.questionID);
                                if (qToUpdate) {
                                  qToUpdate.userAnswer = e.target.value;
                                }
                                setQuestions(newQuestions);
                              }}
                              placeholder="Write your answer here"
                            />
                          )}
                        </div>
                      </Card.Body>
                    </Card>
                  ))}
                </div>
                <div className="d-flex justify-content-center mt-3">
                  <Button
                    variant="success"
                    onClick={handleFinishQuiz}
                  >
                    Finish Quiz
                  </Button>
                </div>
              </div>
            )} </div>)}
        </Card.Body>
      </Card>
    </Container>
  );
}

export default SolveQuiz;