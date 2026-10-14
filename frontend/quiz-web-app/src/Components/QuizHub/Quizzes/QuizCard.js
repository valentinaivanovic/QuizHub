import React from "react";
import { Card, Button, Col } from "react-bootstrap";

function QuizCard({
    quiz,
    user,
    onSolve,
    onViewRankings,
    onEdit,
    onRemove
}) {
    return (
        <Col xs={12}>
            <Card>
                <Card.Body>
                    <Card.Title className="text-center mb-2">
                        {quiz.title}
                    </Card.Title>

                    <div className="d-flex justify-content-between mb-3">
                        <span>
                            Difficulty: {quiz.difficultyLevel}
                        </span>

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
                            onClick={() => onSolve(quiz.quizID)}
                        >
                            Solve Quiz
                        </Button>

                        <Button
                            variant="primary"
                            size="sm"
                            disabled={quiz.modifiable}
                            className="me-2 mb-2"
                            onClick={() => onViewRankings(quiz.quizID)}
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
                                    onClick={() => onEdit(quiz.quizID)}
                                >
                                    Edit
                                </Button>

                                <Button
                                    variant="danger"
                                    size="sm"
                                    className="mb-2"
                                    disabled={!quiz.modifiable}
                                    onClick={() => onRemove(quiz.quizID)}
                                >
                                    Remove
                                </Button>
                            </>
                        )}
                    </div>
                </Card.Body>
            </Card>
        </Col>
    );
}

export default React.memo(QuizCard);