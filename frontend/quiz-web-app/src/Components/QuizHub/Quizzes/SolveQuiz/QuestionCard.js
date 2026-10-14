import React from "react";
import { Card } from "react-bootstrap";

function QuestionCard({ question, index, onAnswerChange }) {
    return (
        <Card className="my-3">
            <Card.Header>
                <strong>Question {index + 1}</strong> - {question.questionCategory}
            </Card.Header>

            <Card.Body>
                <p>
                    <b>Text : </b>
                    {question.text}
                </p>

                <p>
                    <b>Type : </b>
                    {question.type}
                </p>

                <div className="card border border-secondary p-1 mb-1">

                    {question.type === "SingleChoice" &&
                        question.answers.length > 0 && (
                            <div>
                                {question.answers.map((ans) => (
                                    <div
                                        key={ans.answerID}
                                        className="form-check"
                                    >
                                        <input
                                            className="form-check-input border-primary"
                                            type="radio"
                                            name={`question-${question.questionID}`}
                                            value={ans.answerText}
                                            checked={
                                                question.userAnswer ===
                                                ans.answerText
                                            }
                                            onChange={() =>
                                                onAnswerChange(
                                                    question.questionID,
                                                    ans.answerText
                                                )
                                            }
                                        />

                                        <label className="form-check-label">
                                            {ans.answerText}
                                        </label>
                                    </div>
                                ))}
                            </div>
                        )}

                    {question.type === "MultipleChoice" &&
                        question.answers.length > 0 && (
                            <div>
                                {question.answers.map((ans) => (
                                    <div
                                        key={ans.answerID}
                                        className="form-check"
                                    >
                                        <input
                                            className="form-check-input border-primary"
                                            type="checkbox"
                                            value={ans.answerText}
                                            checked={
                                                question.userAnswers?.includes(
                                                    ans.answerText
                                                ) || false
                                            }
                                            onChange={() => {
                                                const currentAnswers =
                                                    question.userAnswers || [];

                                                let newAnswers;

                                                if (
                                                    currentAnswers.includes(
                                                        ans.answerText
                                                    )
                                                ) {
                                                    newAnswers =
                                                        currentAnswers.filter(
                                                            (text) =>
                                                                text !==
                                                                ans.answerText
                                                        );
                                                } else {
                                                    newAnswers = [
                                                        ...currentAnswers,
                                                        ans.answerText,
                                                    ];
                                                }

                                                onAnswerChange(
                                                    question.questionID,
                                                    newAnswers
                                                );
                                            }}
                                        />

                                        <label className="form-check-label">
                                            {ans.answerText}
                                        </label>
                                    </div>
                                ))}
                            </div>
                        )}

                    {question.type === "TrueFalse" && (
                        <div>
                            {["True", "False"].map((val) => (
                                <div
                                    key={val}
                                    className="form-check"
                                >
                                    <input
                                        className="form-check-input border-primary"
                                        type="radio"
                                        name={`question-${question.questionID}`}
                                        value={val}
                                        checked={
                                            question.userAnswer === val
                                        }
                                        onChange={() =>
                                            onAnswerChange(
                                                question.questionID,
                                                val
                                            )
                                        }
                                    />

                                    <label className="form-check-label">
                                        {val}
                                    </label>
                                </div>
                            ))}
                        </div>
                    )}

                    {question.type === "FillIn" && (
                        <input
                            type="text"
                            className="form-control"
                            value={question.userAnswer}
                            onChange={(e) =>
                                onAnswerChange(
                                    question.questionID,
                                    e.target.value
                                )
                            }
                            placeholder="Write your answer here"
                        />
                    )}
                </div>
            </Card.Body>
        </Card>
    );
}

export default React.memo(QuestionCard);