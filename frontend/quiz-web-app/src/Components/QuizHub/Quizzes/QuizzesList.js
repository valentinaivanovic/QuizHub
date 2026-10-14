import { useState, useEffect, useCallback, useMemo } from "react";
import { Card, Button, Container, Row, Pagination, Spinner, Form } from "react-bootstrap";
import axiosInstance from "../../../axios";
import SimplifiedQuiz from "../../../Models/SimplifiedQuiz";
import Category from "../../../Models/Category";
import { useNavigate } from "react-router-dom";
import QuizCard from "./QuizCard";
import { useGetQuizzesQuery, useDeleteQuizMutation } from "../../../Store/quizApi";

function QuizzesList({ user }) {
    const [offset, setOffset] = useState(0);
    const [categories, setCategories] = useState([]);

    const [keyword, setKeyword] = useState("");
    const [filterType, setFilterType] = useState(null);
    const [difficulty, setDifficulty] = useState("");
    const [categoryId, setCategoryId] = useState("");
    const [appliedFilters, setAppliedFilters] = useState({});

    const navigate = useNavigate();

    const limit = 5;

    // Učitavanje kvizova pomoću RTK Query
    const {
        data,
        isLoading,
        isFetching,
        error,
        refetch
    } = useGetQuizzesQuery({
        offset,
        limit,
        filters: appliedFilters
    });

    const [deleteQuiz, { isLoading: isDeleting }] =
    useDeleteQuizMutation();

    // Pretvaranje podataka iz API odgovora u modele aplikacije
    const quizzes = data
        ? SimplifiedQuiz.fromJsonArray(data.quizzes)
        : [];

    const totalCount = data?.numberOfQuizzes || 0;

    // Učitavanje kategorija
    const fetchCategories = useCallback(async () => {
        try {
            const res = await axiosInstance.get("categories");
            setCategories(Category.fromJsonArray(res.data));
        } catch (err) {
            console.error("Failed to fetch categories", err);
        }
    }, []);

    useEffect(() => {
        fetchCategories();
    }, [fetchCategories]);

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

    const handleViewRankings = useCallback(
        (quizId) => {
            navigate(`${quizId}/ranking`);
        },
        [navigate]
    );

    const handleEdit = useCallback(
        (quizId) => {
            navigate(`${quizId}/update`);
        },
        [navigate]
    );

    const handleRemove = useCallback(
    async (quizId) => {
        try {
            await deleteQuiz(quizId).unwrap();
        } catch (err) {
            console.error("Failed to remove quiz", err);
        }
    },
    [deleteQuiz]
);

    const handleSolve = useCallback(
        (quizId) => {
            navigate(`${quizId}/solve`);
        },
        [navigate]
    );

    const totalPages = useMemo(
        () => Math.ceil(totalCount / limit),
        [totalCount, limit]
    );

    const currentPage = useMemo(
        () => Math.floor(offset / limit) + 1,
        [offset, limit]
    );

    const goToPage = useCallback(
        (page) => setOffset((page - 1) * limit),
        [limit]
    );

    return (
        <Container className="my-4">

            <Card className="mb-4">
                <Card.Body>

                    <div className="d-flex flex-wrap mb-3">

                        <Button
                            variant={
                                filterType === "keyword"
                                    ? "dark"
                                    : "outline-dark"
                            }
                            className="me-2 mb-2"
                            onClick={() => setFilterType("keyword")}
                        >
                            Filter by Keyword
                        </Button>

                        <Button
                            variant={
                                filterType === "difficulty"
                                    ? "dark"
                                    : "outline-dark"
                            }
                            className="me-2 mb-2"
                            onClick={() => setFilterType("difficulty")}
                        >
                            Filter by Difficulty
                        </Button>

                        <Button
                            variant={
                                filterType === "category"
                                    ? "dark"
                                    : "outline-dark"
                            }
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
                            onChange={(e) =>
                                setDifficulty(e.target.value)
                            }
                            className="mb-2"
                        >
                            <option value="">
                                Select difficulty
                            </option>
                            <option value="Easy">Easy</option>
                            <option value="Medium">Medium</option>
                            <option value="Hard">Hard</option>
                        </Form.Select>
                    )}

                    {filterType === "category" && (
                        <Form.Select
                            value={categoryId}
                            onChange={(e) =>
                                setCategoryId(e.target.value)
                            }
                            className="mb-2"
                        >
                            <option value="">
                                Select category
                            </option>

                            {categories.map((c) => (
                                <option
                                    key={c.categoryID}
                                    value={c.categoryID}
                                >
                                    {c.name}
                                </option>
                            ))}
                        </Form.Select>
                    )}

                    <div className="d-flex flex-wrap">

                        {(
                            (filterType === "keyword" &&
                                keyword.trim()) ||
                            (filterType === "difficulty" &&
                                difficulty) ||
                            (filterType === "category" &&
                                categoryId)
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

            {isLoading || isFetching ? (

                <div className="d-flex justify-content-center my-5">
                    <Spinner
                        animation="border"
                        role="status"
                    >
                        <span className="visually-hidden">
                            Loading...
                        </span>
                    </Spinner>
                </div>

            ) : error ? (

                <p className="text-center my-5">
                    Failed to load quizzes.
                </p>

            ) : quizzes.length === 0 ? (

                <p className="text-center my-5">
                    No quizzes available.
                </p>

            ) : (

                <>
                    <Row className="g-3">

                        {quizzes.map((quiz) => (
                            <QuizCard
                                key={quiz.quizID}
                                quiz={quiz}
                                user={user}
                                onSolve={handleSolve}
                                onViewRankings={handleViewRankings}
                                onEdit={handleEdit}
                                onRemove={handleRemove}
                            />
                        ))}

                    </Row>

                    {totalPages > 1 && (
                        <Pagination className="mt-3 justify-content-center">

                            {Array.from(
                                { length: totalPages },
                                (_, i) => (
                                    <Pagination.Item
                                        key={i + 1}
                                        active={
                                            i + 1 === currentPage
                                        }
                                        onClick={() =>
                                            goToPage(i + 1)
                                        }
                                    >
                                        {i + 1}
                                    </Pagination.Item>
                                )
                            )}

                        </Pagination>
                    )}

                </>
            )}

        </Container>
    );
}

export default QuizzesList;