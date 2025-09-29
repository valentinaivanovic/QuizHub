import { useState, useEffect } from "react";
import { Container, Form, Spinner } from "react-bootstrap";
import axiosInstance from "../../../../axios";
import UserQuizSolutions from "../../UserQuizSolutions/UserQuizSolution"

function AllUserResults() {
  const [users, setUsers] = useState([]);
  const [selectedUsername, setSelectedUsername] = useState("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchUsers = async () => {
      try {
        const response = await axiosInstance.get("users"); 
        setUsers(response.data || []);
      } catch (err) {
        console.error("Failed to fetch users", err);
      } finally {
        setLoading(false);
      }
    };

    fetchUsers();
  }, []);

  return (
    <Container className="my-4">
      {loading ? (
        <div className="d-flex justify-content-center my-5">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading...</span>
          </Spinner>
        </div>
      ) : (
        <>
          <Form.Group className="mb-3" controlId="userSelect">
            <Form.Label>Select a User</Form.Label>
            <Form.Select
              value={selectedUsername}
              onChange={(e) => setSelectedUsername(e.target.value)}
            >
              <option value="">Choose a user</option>
              {users.map((username) => (
                <option key={username} value={username}>
                  {username}
                </option>
              ))}
            </Form.Select>
          </Form.Group>

          {selectedUsername && (
            <UserQuizSolutions username={selectedUsername} />
          )}
        </>
      )}
    </Container>
  );
}

export default AllUserResults;