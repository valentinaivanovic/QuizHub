import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { Container, Card, Table, Spinner, Form, Button } from "react-bootstrap";
import axiosInstance from "../../../../axios";

const QuizRanking = () => {
  const { id } = useParams();
  const [quiz, setQuiz] = useState(null);
  const [ranking, setRanking] = useState(null);
  const [loading, setLoading] = useState(true);
  const [startDate, setStartDate] = useState("");

  const fetchData = async (date) => {
    try {
      setLoading(true);
      const quizRes = await axiosInstance.get(`/quizzes/${id}`);
      setQuiz(quizRes.data);

      const rankingRes = await axiosInstance.get(`/quizzes/${id}/top-solutions`, {
        params: {
          startTime: date ? new Date(date).toISOString() : null,
        },
      });

      setRanking(rankingRes.data || {});
    } catch (err) {
      console.error("Failed to fetch quiz or ranking data", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData(startDate);
  }, [id, startDate]);

  if (loading) {
    return (
      <Container className="my-4 d-flex justify-content-center">
        <Spinner animation="border" />
      </Container>
    );
  }

  if (!quiz) return <p>No quiz data available.</p>;

  const CurrentPosition = ranking?.currentPosition;
  const TopList = ranking?.topList || [];

  return (
    <Container className="my-4">
      <Card className="mb-4 border-secondary">
        <Card.Body>
          <h2 className="text-center">Quiz informations</h2>
          <p><strong>Title:</strong> {quiz.title}</p>
          <p><strong>Description:</strong> {quiz.description}</p>
          <p><strong>Difficulty:</strong> {quiz.difficultyLevel}</p>
          <p><strong>Created:</strong> {new Date(quiz.creationDate).toLocaleDateString()}</p>
        </Card.Body>
      </Card>

      <Card className="mb-4 border-secondary">
        <Card.Body>
          <Form className="text-center">
            <Form.Group controlId="startDate">
              <Form.Label className="text-center"><h4>Select Start Date:</h4></Form.Label>
              <Form.Control
                type="date"
                value={startDate}
                onChange={(e) => setStartDate(e.target.value)}
              />
            </Form.Group>
            <Button
              className="mt-3"
              variant="secondary"
              onClick={() => setStartDate("")}
            >
              Reset
            </Button>
          </Form>
        </Card.Body>
      </Card>

      {CurrentPosition !== undefined && (
        <Card className="mb-4 border-secondary">
          <Card.Body>
            <h5 className="text-center">
              {CurrentPosition === 0
                ? "You don’t have any solution attempts."
                : `Your Position: ${typeof CurrentPosition === "number" ? CurrentPosition : CurrentPosition.position}`}
            </h5>
          </Card.Body>
        </Card>
      )}

      {TopList.length > 0 ? (
        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th>Position</th>
              <th>User</th>
              <th>Points</th>
              <th>Solution Time</th>
            </tr>
          </thead>
          <tbody>
            {TopList.map((user, index) => (
              <tr key={index}>
                <td>{user.position || index + 1}</td>
                <td>{user.userName}</td>
                <td>{user.points}</td>
                <td>{new Date(user.solutionTime).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </Table>
      ) : (
        <p className="text-center">No users in ranking yet.</p>
      )}
    </Container>
  );
};

export default QuizRanking;