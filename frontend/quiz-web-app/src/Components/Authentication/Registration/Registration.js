import { useState } from "react";
import {useNavigate } from 'react-router-dom';
import { Form, Button, Card, Container, Row, Col, Alert } from "react-bootstrap";
import axiosInstance from "../../../axios";

function Registration() {
  const [username, setUsername] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [image, setImage] = useState(null);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const navigate = useNavigate();
  
  const validateUsername = (username) => {
    const pattern = /^[^@]*$/;
    return username.length >= 3 && username.length <= 100 && pattern.test(username);
  };

  const validateEmail = (email) => {
    const pattern = /\S+@\S+\.\S+/;
    return email.length >= 3 && email.length <= 100 && pattern.test(email);
  };

  const validatePassword = (password) => {
    return password.length >= 8 && password.length <= 100;
  };

 const submitHandler = async (e) => {
  e.preventDefault();

  if (!validateUsername(username)) {
    setError("Username must be 3-100 characters and cannot contain @.");
    return;
  }

  if (!validateEmail(email)) {
    setError("Please enter a valid email (3-100 characters).");
    return;
  }

  if (!validatePassword(password)) {
    setError("Password must be 8-100 characters.");
    return;
  }

  if (!image) {
    setError("Please upload an image.");
    return;
  }

  setError("");
  setSuccess("");

  try {
    const formData = new FormData();
    formData.append("UserName", username);
    formData.append("Email", email);
    formData.append("Password", password);
    formData.append("Image", image);

    const response = await axiosInstance.post("users/registration", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });

    if (response.status === 200 || response.status === 201) {
      setSuccess("Registration successful! You can now login.");
      setUsername("");
      setEmail("");
      setPassword("");
      setImage(null);
      navigate("/login");
    } else {
      setError("Registration failed. Try again.");
    }
  } catch (err) {
    console.error(err);
    setError(err.response.data.message);
  }
};

  return (
    <Container className="d-flex mt-5">
      <Row className="justify-content-center align-self-center w-100">
        <Col xs={12} sm={8} md={6} lg={4}>
          <Card>
            <Card.Body>
              <Card.Title className="text-center mb-4">Register</Card.Title>
              {error && <Alert variant="danger">{error}</Alert>}
              {success && <Alert variant="success">{success}</Alert>}
              <Form onSubmit={submitHandler}>
                <Form.Group className="mb-3" controlId="formUsername">
                  <Form.Label>Username</Form.Label>
                  <Form.Control
                    type="text"
                    placeholder="Enter username"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                    required
                  />
                </Form.Group>

                <Form.Group className="mb-3" controlId="formEmail">
                  <Form.Label>Email</Form.Label>
                  <Form.Control
                    type="email"
                    placeholder="Enter email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                  />
                </Form.Group>

                <Form.Group className="mb-3" controlId="formPassword">
                  <Form.Label>Password</Form.Label>
                  <Form.Control
                    type="password"
                    placeholder="Enter password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                  />
                </Form.Group>

                <Form.Group className="mb-4" controlId="formImage">
                  <Form.Label>Profile Image</Form.Label>
                  <Form.Control
                    type="file"
                    accept="image/*"
                    onChange={(e) => setImage(e.target.files[0])}
                    required
                  />
                </Form.Group>

                <Button variant="primary" type="submit" className="w-100">
                  Register
                </Button>
              </Form>
            </Card.Body>
          </Card>
        </Col>
      </Row>
    </Container>
  );
}

export default Registration;