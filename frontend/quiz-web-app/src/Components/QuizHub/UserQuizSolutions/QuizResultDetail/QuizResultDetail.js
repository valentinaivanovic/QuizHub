import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { Container, Card, Spinner, ListGroup } from "react-bootstrap";
import axiosInstance from "../../../../axios";

const QuizResultlDetail = () => {
  const { id } = useParams();
  const [solution, setSolution] = useState(null);
  const [questions, setQuestions] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchSolution = async () => {
      try {
        setLoading(true);

        const res = await axiosInstance.get(`/quizzes/${id}/solution`);
        setSolution(res.data);

        const questionPromises = res.data.quizSolutionAttempt.questionSolutions.map(
          (qId) => axiosInstance.get(`/questions/${qId}/solution`).then(r => r.data)
        );

        const fetchedQuestions = await Promise.all(questionPromises);
        setQuestions(fetchedQuestions);

      } catch (err) {
        console.error("Failed to fetch quiz solution", err);
      } finally {
        setLoading(false);
      }
    };

    fetchSolution();
  }, [id]);

  if (loading) {
    return (
      <Container className="my-4 d-flex justify-content-center">
        <Spinner animation="border" />
      </Container>
    );
  }

  if (!solution) {
    return <Container className="my-4">No quiz solution found.</Container>;
  }

  const { information, quizSolutionAttempt } = solution;

  return (
    <Container className="my-4">
      <Card className="mb-4">
        <Card.Body>
          <h3 className="text-center">{information.quizTitle}</h3>
          <p><strong>Description: </strong>{information.quizDescription}</p>
          <p><strong>Difficulty:</strong> {information.difficultyLevel}</p>
          <p><strong>Score:</strong> {quizSolutionAttempt.scorePoints} points ({quizSolutionAttempt.scorePercentage}%)</p>
          <p><strong>Correct:</strong> {quizSolutionAttempt.numberOfCorrectAnswers} / {quizSolutionAttempt.numberOfAllAnswers}</p>
          <p><strong>Wrong:</strong> {quizSolutionAttempt.numberOfBadAnswers}</p>
          <p><strong>Attempt Date:</strong> {new Date(quizSolutionAttempt.attemptDate).toLocaleString()}</p>
          <p><strong>Duration:</strong> {quizSolutionAttempt.duration}</p>
        </Card.Body>
      </Card>

      {questions.map((q) => (
        <Card key={q.questionSolutionID} className="mb-3">
          <Card.Body>
            <h5 className="text-center">{q.questionText}</h5>
            <p><strong>Category:</strong> {q.categoryName}</p>
            <p><strong>Type:</strong> {q.questionType}</p>

            {(q.questionType === "SingleChoice" || q.questionType === "MultipleChoice") && (
              <div>
                <p className="text-center"><strong>Possible Answers:</strong></p>
                <ListGroup className="mb-2">
                  {q.answers.map((a) => (
                    <ListGroup.Item className="text-center" key={a.answerID}>{a.answerText}</ListGroup.Item>
                  ))}
                </ListGroup>
              </div>
            )}

            <p className="text-center"><strong >User's Answer(s):</strong></p>
            
            {q.userAnswers && q.userAnswers.length > 0 ? (
              <ListGroup>
                {q.userAnswers.map((ua, idx) => (
                  <ListGroup.Item className="text-center" key={idx}>{ua}</ListGroup.Item>
                ))}
              </ListGroup>
            ) : (
              <p className="text-muted">No answer submitted</p>
            )}
            
          </Card.Body>
        </Card>
      ))}
    </Container>
  );
};

export default QuizResultlDetail;