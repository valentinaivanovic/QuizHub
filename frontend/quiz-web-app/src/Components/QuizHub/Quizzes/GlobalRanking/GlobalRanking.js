import React, { useEffect, useState } from "react";
import { Container, Card, Table, Spinner } from "react-bootstrap";
import axiosInstance from "../../../../axios";

const GlobalRanking = () => {
  const [ranking, setRanking] = useState(null);
  const [loading, setLoading] = useState(true);

  const fetchGlobalRanking = async () => {
    try {
      setLoading(true);
      const res = await axiosInstance.get("/quizzes/ranglist");
      setRanking(res.data || {});
    } catch (err) {
      console.error("Failed to fetch global ranking", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchGlobalRanking();
  }, []);

  if (loading) {
    return (
      <Container className="my-4 d-flex justify-content-center">
        <Spinner animation="border" />
      </Container>
    );
  }

  const CurrentPosition = ranking?.currentPosition;
  const TopList = ranking?.topList || [];

  return (
    <Container className="my-4">
      <Card className="mb-4 border-secondary">
        <Card.Body>
          <h2 className="text-center">Global Ranking</h2>
          {CurrentPosition !== undefined && (
            <h5 className="text-center">
              {CurrentPosition === 0
                ? "You don’t have any solution attempts."
                : `Your Position: ${CurrentPosition}`}
            </h5>
          )}
        </Card.Body>
      </Card>

      {TopList.length > 0 ? (
        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th>Position</th>
              <th>User</th>
              <th>Points</th>
            </tr>
          </thead>
          <tbody>
            {TopList.map((user, index) => (
              <tr key={index}>
                <td>{user.position || index + 1}</td>
                <td>{user.userName}</td>
                <td>{user.points}</td>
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

export default GlobalRanking;