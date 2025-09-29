import { useState, useEffect } from "react";
import { Card, Button, Container, Row, Col, Pagination, Spinner, Form } from "react-bootstrap";
import axiosInstance from "../../../axios";
import SimplifiedQuiz from "../../../Models/SimplifiedQuiz";
import { useNavigate } from "react-router-dom";
import Category from "../../../Models/Category";

function QuizzesList({ user }) {
  const [offset, setOffset] = useState(0);
  const [quizzes, setQuizzes] = useState([]);
  const [loading, setLoading] = useState(false);
  const [totalCount, setTotalCount] = useState(0);
  const [categories, setCategories] = useState([]);

  const [keyword, setKeyword] = useState("");
  const [filterType, setFilterType] = useState(null);
  const [difficulty, setDifficulty] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [appliedFilters, setAppliedFilters] = useState({});

  const navigate = useNavigate();
  const limit = 5;

  const fetchCategories = async () => {
    try {
      const res = await axiosInstance.get("categories");
      setCategories(Category.fromJsonArray(res.data));
    } catch (err) {
      console.error("Failed to fetch categories", err);
    }
  };

  const fetchQuizzes = async () => {

    setLoading(true);
    try {
      let url = `quizzes?offset=${offset}&limit=${limit}`;

      if (appliedFilters.keyword) url += `&keyword=${encodeURIComponent(appliedFilters.keyword)}`;
      if (appliedFilters.difficulty) url += `&DifficultyLevel=${encodeURIComponent(appliedFilters.difficulty)}`;
      if (appliedFilters.categoryId) url += `&categoryId=${appliedFilters.categoryId}`;

      const response = await axiosInstance.get(url);
      const simplified = SimplifiedQuiz.fromJsonArray(response.data.quizzes);

      setQuizzes(simplified);
      setTotalCount(response.data.numberOfQuizzes || 0);

    } catch (err) {
      console.error("Failed to fetch quizzes", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCategories();
  }, []);

  useEffect(() => {
    fetchQuizzes();
  }, [offset, appliedFilters]);

  const handleApplyFilters = () => {

    const newFilters = { ...appliedFilters };

    if (filterType === "keyword") {
      if (keyword.trim()) {
        newFilters.keyword = keyword.trim();
      } else {
        delete newFilters.keyword;
      }
    }

    if (filterType === "difficulty") {
      if (difficulty) {
        newFilters.difficulty = difficulty;
      } else {
        delete newFilters.difficulty;
      }
    }

    if (filterType === "category") {
      if (categoryId) {
        newFilters.categoryId = categoryId;
      } else {
        delete newFilters.categoryId;
      }
    }

    setOffset(0);
    setAppliedFilters(newFilters);
  };

  const handleResetFilters = () => {
    setKeyword("");
    setDifficulty("");
    setCategoryId("");
    setFilterType(null);
    setAppliedFilters({});
    setOffset(0);
  };

  const handleViewRankings = (quizId) => {
    navigate("" + quizId + "/ranking");
  };

  const handleEdit = (quizId) => {
    navigate("" + quizId + "/update");
  };

  const handleRemove = async (quizId) => {
    try {
      await axiosInstance.delete(`quizzes/${quizId}`);
      fetchQuizzes();
    } catch (err) {
      console.error("Failed to remove quiz", err);
    }
  };

  const handleSolve = (quizId) => {
    navigate("" + quizId + "/solve");
  };

  const totalPages = Math.ceil(totalCount / limit);
  const currentPage = Math.floor(offset / limit) + 1;
  const goToPage = (page) => setOffset((page - 1) * limit);

  return (
    <Container className="my-4">
      <Card className="mb-4">
        <Card.Body>
          <div className="d-flex flex-wrap mb-3">
            <Button
              variant={filterType === "keyword" ? "dark" : "outline-dark"}
              className="me-2 mb-2"
              onClick={() => setFilterType("keyword")}
            >
              Filter by Keyword
            </Button>
            <Button
              variant={filterType === "difficulty" ? "dark" : "outline-dark"}
              className="me-2 mb-2"
              onClick={() => setFilterType("difficulty")}
            >
              Filter by Difficulty
            </Button>
            <Button
              variant={filterType === "category" ? "dark" : "outline-dark"}
              className="me-2 mb-2"
              onClick={() => setFilterType("category")}
            >
              Filter by Category
            </Button>
          </div>

          {filterType === "keyword" && (
            <Form.Control
              type="text"
              placeholder="Enter keyword"
              value={keyword}
              onChange={(e) => setKeyword(e.target.value)}
              className="mb-2"
            />
          )}

          {filterType === "difficulty" && (
            <Form.Select
              value={difficulty}
              onChange={(e) => setDifficulty(e.target.value)}
              className="mb-2"
            >
              <option value="">Select difficulty</option>
              <option value="Easy">Easy</option>
              <option value="Medium">Medium</option>
              <option value="Hard">Hard</option>
            </Form.Select>
          )}

          {filterType === "category" && (
            <Form.Select
              value={categoryId}
              onChange={(e) => setCategoryId(e.target.value)}
              className="mb-2"
            >
              <option value="">Select category</option>
              {categories.map((c) => (
                <option key={c.categoryID} value={c.categoryID}>
                  {c.name}
                </option>
              ))}
            </Form.Select>
          )}

          <div className="d-flex flex-wrap">
            {(
              (filterType === "keyword" && keyword.trim()) ||
              (filterType === "difficulty" && difficulty) ||
              (filterType === "category" && categoryId)
            ) && (
                <Button
                  variant="primary"
                  className="me-2 mb-2"
                  onClick={handleApplyFilters}
                >
                  Apply Filters
                </Button>
              )}

            {Object.keys(appliedFilters).length > 0 && (
              <Button
                variant="secondary"
                className="mb-2"
                onClick={handleResetFilters}
              >
                Reset Filters
              </Button>
            )}
          </div>
        </Card.Body>
      </Card>

      {loading ? (
        <div className="d-flex justify-content-center my-5">
          <Spinner animation="border" role="status">
            <span className="visually-hidden">Loading...</span>
          </Spinner>
        </div>
      ) : quizzes.length === 0 ? (
        <p className="text-center my-5">No quizzes available.</p>
      ) : (
        <>
          <Row className="g-3">
            {quizzes.map((quiz) => (
              <Col key={quiz.quizID} xs={12}>
                <Card>
                  <Card.Body>
                    <Card.Title className="text-center mb-2">
                      {quiz.title}
                    </Card.Title>

                    <div className="d-flex justify-content-between mb-3">
                      <span>Difficulty: {quiz.difficultyLevel}</span>
                      <span className="text-muted">
                        Created: {quiz.creationDate.toLocaleDateString()}
                      </span>
                    </div>

                    <div className="d-flex justify-content-center flex-wrap">
                      <Button
                        variant="success"
                        size="sm"
                        disabled={!quiz.available}
                        className="me-2 mb-2"
                        onClick={() => handleSolve(quiz.quizID)}
                      >
                        Solve Quiz
                      </Button>

                      <Button
                        variant="primary"
                        size="sm"
                        className="me-2 mb-2"
                        disabled={quiz.modifiable}
                        onClick={() => handleViewRankings(quiz.quizID)}
                      >
                        View Rankings
                      </Button>

                      {user?.role === "admin" && (
                        <>
                          <Button
                            variant="warning"
                            size="sm"
                            className="me-2 mb-2"
                            disabled={!quiz.modifiable}
                            onClick={() => handleEdit(quiz.quizID)}
                          >
                            Edit
                          </Button>
                          <Button
                            variant="danger"
                            size="sm"
                            className="mb-2"
                            disabled={!quiz.modifiable}
                            onClick={() => handleRemove(quiz.quizID)}
                          >
                            Remove
                          </Button>
                        </>
                      )}
                    </div>
                  </Card.Body>
                </Card>
              </Col>
            ))}
          </Row>

          {totalPages > 1 && (
            <Pagination className="mt-3 justify-content-center">
              {Array.from({ length: totalPages }, (_, i) => (
                <Pagination.Item
                  key={i + 1}
                  active={i + 1 === currentPage}
                  onClick={() => goToPage(i + 1)}
                >
                  {i + 1}
                </Pagination.Item>
              ))}
            </Pagination>
          )}
        </>
      )}
    </Container>
  );
}

export default QuizzesList;