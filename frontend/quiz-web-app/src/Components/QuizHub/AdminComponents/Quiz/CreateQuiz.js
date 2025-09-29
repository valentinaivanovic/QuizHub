import { useState, useEffect } from "react";
import { useNavigate } from 'react-router-dom';
import { Form, Button, Table } from "react-bootstrap";
import axiosInstance from "../../../../axios";

function QuizCreator() {
  const [categories, setCategories] = useState([]);
  const [categoryError, setCategoryError] = useState(false);
  const [answerError, setAnswerError] = useState(false);
  const [uniqueAnswerError, setUniqueAnswerError] = useState(false);
  const [submitError, setSubmitError] = useState("");
  const navigate = useNavigate();

  const [quiz, setQuiz] = useState({
    title: "",
    description: "",
    difficultyLevel: "Easy",
    timeLimit: "00:05:00",
    questions: [],
  });

  const [newQuestion, setNewQuestion] = useState({
    type: "SingleChoice",
    text: "",
    questionCategoryID: "",
    answers: Array(4).fill(null).map(() => ({ answerText: "", isCorrect: false })),
    fillInAnswer: "",
    trueFalseAnswer: null,
  });

  useEffect(() => {
    axiosInstance.get("/categories").then((res) => setCategories(res.data));
  }, []);


  const handleCreateQuiz = async () => {
    try {

      if (quiz.title.trim().length < 3 || quiz.description.trim().length < 3) {
        setSubmitError("Quiz title and description must be at least 3 characters.");
        return;
      }

      if (quiz.questions.length === 0) {
        setSubmitError("Quiz must contain at least one question.");
        return;
      }

      const [hours, minutes, seconds] = quiz.timeLimit.split(":").map(Number);
      if (hours === 0 && minutes < 1) {
        return;
      }

      const payload = {
        ...quiz,
        timeLimit: { Hours: hours, Minutes: minutes, Seconds: seconds },
        questions: quiz.questions.map((q) => {
          if (q.type === "FillIn" || q.type === "TrueFalse") {
            const { answers, ...rest } = q;
            return rest;
          }
          return q;
        }),
      };

     await axiosInstance.post("/quizzes", payload);

      navigate("/quizzes");
    } catch (err) {
      setSubmitError("Failed to create quiz. Please try again.");
    }
  };


  const handleAddQuestion = () => {

    if (!newQuestion.questionCategoryID) {
      setCategoryError(true);
      return;
    }
    setCategoryError(false);

    if (newQuestion.text.trim().length < 3) {
      return;
    }

    if (newQuestion.type === "SingleChoice" || newQuestion.type === "MultipleChoice") {
      const normalizedAnswers = newQuestion.answers.map(a => a.answerText.trim().toLowerCase());
      const uniqueAnswers = new Set(normalizedAnswers);
      if (uniqueAnswers.size !== normalizedAnswers.length) {
        setUniqueAnswerError(true);
        return;
      }
    }


    if (newQuestion.type === "SingleChoice") {
      const correctCount = newQuestion.answers.filter((a) => a.isCorrect).length;

      if (correctCount !== 1) {
        setAnswerError(true);
        return;
      }
    }

    if (newQuestion.type === "MultipleChoice") {
      const correctCount = newQuestion.answers.filter((a) => a.isCorrect).length;

      if (correctCount < 2) {
        setAnswerError(true);
        return;
      }
    }

    setAnswerError(false);
    setUniqueAnswerError(false);


    setQuiz((prev) => ({
      ...prev,
      questions: [
        ...prev.questions,
        {
          ...newQuestion,
          answers: newQuestion.answers.map((a) => ({ ...a })),
        },
      ],
    }));

    setNewQuestion({
      type: "SingleChoice",
      text: "",
      questionCategoryID: "",
      answers: Array(4).fill(null).map(() => ({ answerText: "", isCorrect: false })),
      fillInAnswer: "",
      trueFalseAnswer: null,
    });
  };

  const handleDeleteQuestion = (index) => {
    setQuiz((prev) => ({
      ...prev,
      questions: prev.questions.filter((_, i) => i !== index),
    }));
  };

  const timeInvalid = (() => {
    if (!quiz.timeLimit) return false; // empty input is not invalid
    const regex = /^([0-1][0-9]|2[0-3]):([0-5][0-9]):([0-5][0-9])$/;
    if (!regex.test(quiz.timeLimit)) return true;
    const [h, m, s] = quiz.timeLimit.split(":").map(Number);
    const totalSeconds = h * 3600 + m * 60 + s;
    return totalSeconds < 60;
  })();

  return (
    <div className="p-3">
      <h3 className="text-center">Create Quiz</h3>
      <Form>

        <div className="card p-2 border border-secondary">

          <Form.Group className="mb-3">
            <Form.Label>Title</Form.Label>
            <Form.Control
              type="text"
              value={quiz.title}
              onChange={(e) =>
                setQuiz({ ...quiz, title: e.target.value })
              }
              isInvalid={quiz.title.trim().length > 0 && quiz.title.trim().length < 3}
            />
          </Form.Group>

          <Form.Group className="mb-3">
            <Form.Label>Description</Form.Label>
            <Form.Control
              type="text"
              value={quiz.description}
              onChange={(e) =>
                setQuiz({ ...quiz, description: e.target.value })
              }
              isInvalid={quiz.description.trim().length > 0 && quiz.description.trim().length < 3}
            />
          </Form.Group>

          <Form.Group className="mb-3">
            <Form.Label>Difficulty Level</Form.Label>
            <Form.Select
              value={quiz.difficultyLevel}
              onChange={(e) => setQuiz({ ...quiz, difficultyLevel: e.target.value })}
            >
              <option value="Easy">Easy</option>
              <option value="Medium">Medium</option>
              <option value="Hard">Hard</option>
            </Form.Select>
          </Form.Group>

          <Form.Group className="mb-3">
            <Form.Label>Time Limit (HH:MM:SS)</Form.Label>
            <Form.Control
              type="text"
              placeholder="00:05:00"
              value={quiz.timeLimit}
              onChange={(e) => setQuiz({ ...quiz, timeLimit: e.target.value })}
              pattern="^([0-1][0-9]|2[0-3]):([0-5][0-9]):([0-5][0-9])$"
              isInvalid={timeInvalid}
            />
            <Form.Control.Feedback type="invalid">
              Time limit must be at least 1 minute.
            </Form.Control.Feedback>
          </Form.Group>

        </div>

        <h4 className="mt-3 text-center">Add Question</h4>

        <div className="card p-2 border border-secondary">

          <Form.Group className="mb-2">
            <Form.Label>Question Text</Form.Label>
            <Form.Control
              type="text"
              value={newQuestion.text}
              onChange={(e) =>
                setNewQuestion({ ...newQuestion, text: e.target.value })
              }
              isInvalid={newQuestion.text.trim().length > 0 && newQuestion.text.trim().length < 3}
            />
          </Form.Group>

          <Form.Group className="mb-2">
            <Form.Label>Category</Form.Label>
            <Form.Select
              value={newQuestion.questionCategoryID}
              isInvalid={categoryError}
              onChange={(e) =>
                setNewQuestion({
                  ...newQuestion,
                  questionCategoryID: parseInt(e.target.value),
                })
              }
            >
              <option value="">Select Category</option>
              {categories.map((c) => (
                <option key={c.categoryID} value={c.categoryID}>
                  {c.name}
                </option>
              ))}
            </Form.Select>
          </Form.Group>

          <Form.Group className="mb-2">
            <Form.Label>Type</Form.Label>
            <Form.Select
              value={newQuestion.type}
              onChange={(e) =>
                setNewQuestion({ ...newQuestion, type: e.target.value })
              }
            >
              <option value="SingleChoice">SingleChoice</option>
              <option value="MultipleChoice">MultipleChoice</option>
              <option value="TrueFalse">True/False</option>
              <option value="FillIn">Fill In</option>
            </Form.Select>
          </Form.Group>

          {newQuestion.type === "SingleChoice" || newQuestion.type === "MultipleChoice" ? (
            <div>
              <h6>Answers:</h6>
              {newQuestion.answers.map((a, ai) => (
                <div key={ai} className="d-flex align-items-center mb-2">
                  <Form.Control
                    type="text"
                    placeholder={`Answer ${ai + 1}`}
                    value={a.answerText}
                    onChange={(e) => {
                      const updated = { ...newQuestion };
                      updated.answers[ai].answerText = e.target.value;
                      setNewQuestion(updated);
                      setUniqueAnswerError(false);
                    }}
                    className="me-2"
                    isInvalid={(a.answerText.trim().length > 0 && a.answerText.trim().length < 3) || uniqueAnswerError}
                  />

                  {newQuestion.type === "SingleChoice" ? (
                    <Form.Check
                      type="radio"
                      name="correctAnswer"
                      isInvalid={answerError}
                      checked={a.isCorrect}
                      onChange={() => {
                        const updated = { ...newQuestion };
                        updated.answers = updated.answers.map((ans, idx) => ({
                          ...ans,
                          isCorrect: idx === ai,
                        }));
                        setAnswerError(false);
                        setNewQuestion(updated);
                      }}
                      label="Correct"
                    />
                  ) : (
                    <Form.Check
                      type="checkbox"
                      isInvalid={answerError}
                      checked={a.isCorrect}
                      onChange={(e) => {
                        const updated = { ...newQuestion };
                        updated.answers[ai].isCorrect = e.target.checked;
                        setNewQuestion(updated);
                        setAnswerError(false);
                      }}
                      label="Correct"
                    />
                  )}
                </div>
              ))}
            </div>
          ) : null}

          {newQuestion.type === "TrueFalse" && (
            <Form.Group className="mb-2">
              <Form.Check
                type="radio"
                label="True"
                checked={newQuestion.trueFalseAnswer === true}
                onChange={() =>
                  setNewQuestion({ ...newQuestion, trueFalseAnswer: true })
                }
              />
              <Form.Check
                type="radio"
                label="False"
                checked={newQuestion.trueFalseAnswer === false}
                onChange={() =>
                  setNewQuestion({ ...newQuestion, trueFalseAnswer: false })
                }
              />
            </Form.Group>
          )}

          {newQuestion.type === "FillIn" && (
            <Form.Group className="mb-2">
              <Form.Label>Correct Answer</Form.Label>
              <Form.Control
                type="text"
                value={newQuestion.fillInAnswer}
                onChange={(e) =>
                  setNewQuestion({ ...newQuestion, fillInAnswer: e.target.value })
                }
                isInvalid={
                  newQuestion.fillInAnswer.trim().length > 0 &&
                  newQuestion.fillInAnswer.trim().length < 3
                }
              />

            </Form.Group>
          )}

        </div>
        <div className="text-center mt-3">
          <Button className="mt-2 justify-content-center" variant="success" onClick={handleAddQuestion}>
            Add Question
          </Button>
        </div>
      </Form>

      <h4 className="text-center mt-4">Added Questions</h4>

      <div className="card p-2 border border-secondary">

        {quiz.questions.length === 0 ? (
          <p className="mt-3 text-center">No questions added yet</p>
        ) : (
          <Table className="mt-3" striped bordered>
            <thead>
              <tr className="text-center">
                <th>Text</th>
                <th>Type</th>
                <th>Category</th>
                <th>Answers</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              {quiz.questions.map((q, idx) => (
                <tr className="align-middle text-center" key={idx}>
                  <td>{q.text}</td>
                  <td>{q.type}</td>
                  <td>
                    {categories.find((c) => c.categoryID === q.questionCategoryID)?.name}
                  </td>
                  <td>
                    {q.type === "SingleChoice" || q.type === "MultipleChoice"
                      ? q.answers.map((a, i) => (
                        <div key={i}>
                          {a.answerText} {a.isCorrect && "(correct)"}
                        </div>
                      ))
                      : q.type === "TrueFalse"
                        ? q.trueFalseAnswer?.toString()
                        : q.fillInAnswer}
                  </td>
                  <td>
                    <Button
                      variant="danger"
                      size="sm"
                      onClick={() => handleDeleteQuestion(idx)}
                    >
                      Delete
                    </Button>
                  </td>
                </tr>
              ))}
            </tbody>
          </Table>
        )}

      </div>

      <div className="text-center mt-4">
        {submitError && <div className="text-danger mb-2">{submitError}</div>}


        <Button variant="primary" onClick={handleCreateQuiz}>
          Create Quiz
        </Button>
      </div>

    </div>
  );
}

export default QuizCreator;