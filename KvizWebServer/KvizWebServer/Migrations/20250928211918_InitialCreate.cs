using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace KvizWebServer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "QuestionCategories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionCategories", x => x.CategoryID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    QuizID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DifficultyLevel = table.Column<int>(type: "int", nullable: false),
                    TimeLimit = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    Available = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.QuizID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Username = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Image = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Username);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "QuestionInformations",
                columns: table => new
                {
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Text = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    QuestionCategoryID = table.Column<int>(type: "int", nullable: false),
                    QuestionDetailsType = table.Column<int>(type: "int", nullable: false),
                    QuizID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionInformations", x => x.QuestionInformationID);
                    table.ForeignKey(
                        name: "FK_QuestionInformations_QuestionCategories_QuestionCategoryID",
                        column: x => x.QuestionCategoryID,
                        principalTable: "QuestionCategories",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionInformations_Quizzes_QuizID",
                        column: x => x.QuizID,
                        principalTable: "Quizzes",
                        principalColumn: "QuizID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "QuizSolutionAttempts",
                columns: table => new
                {
                    QuizSolutionAttemptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumberOfCorrectAnswers = table.Column<int>(type: "int", nullable: false),
                    NumberOfAllAnswers = table.Column<int>(type: "int", nullable: false),
                    NumberOfBadAnswers = table.Column<int>(type: "int", nullable: false),
                    ScorePoints = table.Column<double>(type: "double", nullable: false),
                    ScorePercentage = table.Column<double>(type: "double", nullable: false),
                    AttemptDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    Username = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    QuizId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizSolutionAttempts", x => x.QuizSolutionAttemptID);
                    table.ForeignKey(
                        name: "FK_QuizSolutionAttempts_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "QuizID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuizSolutionAttempts_Users_Username",
                        column: x => x.Username,
                        principalTable: "Users",
                        principalColumn: "Username",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FillInQuestionDetails",
                columns: table => new
                {
                    QuestionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FillInQuestionDetails", x => x.QuestionDetailsID);
                    table.ForeignKey(
                        name: "FK_FillInQuestionDetails_QuestionInformations_QuestionInformati~",
                        column: x => x.QuestionInformationID,
                        principalTable: "QuestionInformations",
                        principalColumn: "QuestionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MultipleChoiceQuestionDetails",
                columns: table => new
                {
                    QuestionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MultipleChoiceQuestionDetails", x => x.QuestionDetailsID);
                    table.ForeignKey(
                        name: "FK_MultipleChoiceQuestionDetails_QuestionInformations_QuestionI~",
                        column: x => x.QuestionInformationID,
                        principalTable: "QuestionInformations",
                        principalColumn: "QuestionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SingleChoiceQuestionDetails",
                columns: table => new
                {
                    QuestionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SingleChoiceQuestionDetails", x => x.QuestionDetailsID);
                    table.ForeignKey(
                        name: "FK_SingleChoiceQuestionDetails_QuestionInformations_QuestionInf~",
                        column: x => x.QuestionInformationID,
                        principalTable: "QuestionInformations",
                        principalColumn: "QuestionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TrueFalseQuestionDetails",
                columns: table => new
                {
                    QuestionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrueFalseQuestionDetails", x => x.QuestionDetailsID);
                    table.ForeignKey(
                        name: "FK_TrueFalseQuestionDetails_QuestionInformations_QuestionInform~",
                        column: x => x.QuestionInformationID,
                        principalTable: "QuestionInformations",
                        principalColumn: "QuestionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "QuestionSolutions",
                columns: table => new
                {
                    QuestionSolutionInformationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionSolutionType = table.Column<int>(type: "int", nullable: false),
                    QuizSolutionAttemptInformationID = table.Column<int>(type: "int", nullable: false),
                    QuestionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionSolutions", x => x.QuestionSolutionInformationID);
                    table.ForeignKey(
                        name: "FK_QuestionSolutions_QuestionInformations_QuestionInformationID",
                        column: x => x.QuestionInformationID,
                        principalTable: "QuestionInformations",
                        principalColumn: "QuestionInformationID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionSolutions_QuizSolutionAttempts_QuizSolutionAttemptIn~",
                        column: x => x.QuizSolutionAttemptInformationID,
                        principalTable: "QuizSolutionAttempts",
                        principalColumn: "QuizSolutionAttemptID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FillInQuestionAnswer",
                columns: table => new
                {
                    AnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FillInQuestionDetailsID = table.Column<int>(type: "int", nullable: false),
                    AnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCorrect = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FillInQuestionAnswer", x => x.AnswerID);
                    table.ForeignKey(
                        name: "FK_FillInQuestionAnswer_FillInQuestionDetails_FillInQuestionDet~",
                        column: x => x.FillInQuestionDetailsID,
                        principalTable: "FillInQuestionDetails",
                        principalColumn: "QuestionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MultipleChoiceQuestionAnswer",
                columns: table => new
                {
                    AnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MultipleChoiceQuestionDetailsID = table.Column<int>(type: "int", nullable: false),
                    AnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCorrect = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MultipleChoiceQuestionAnswer", x => x.AnswerID);
                    table.ForeignKey(
                        name: "FK_MultipleChoiceQuestionAnswer_MultipleChoiceQuestionDetails_M~",
                        column: x => x.MultipleChoiceQuestionDetailsID,
                        principalTable: "MultipleChoiceQuestionDetails",
                        principalColumn: "QuestionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SingleChoiceQuestionAnswer",
                columns: table => new
                {
                    AnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    SingleChoiceQuestionDetailsID = table.Column<int>(type: "int", nullable: false),
                    AnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCorrect = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SingleChoiceQuestionAnswer", x => x.AnswerID);
                    table.ForeignKey(
                        name: "FK_SingleChoiceQuestionAnswer_SingleChoiceQuestionDetails_Singl~",
                        column: x => x.SingleChoiceQuestionDetailsID,
                        principalTable: "SingleChoiceQuestionDetails",
                        principalColumn: "QuestionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TrueFalseQuestionAnswer",
                columns: table => new
                {
                    AnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TrueFalseQuestionDetailsID = table.Column<int>(type: "int", nullable: false),
                    AnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsCorrect = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrueFalseQuestionAnswer", x => x.AnswerID);
                    table.ForeignKey(
                        name: "FK_TrueFalseQuestionAnswer_TrueFalseQuestionDetails_TrueFalseQu~",
                        column: x => x.TrueFalseQuestionDetailsID,
                        principalTable: "TrueFalseQuestionDetails",
                        principalColumn: "QuestionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FillInQuestionSolutionDetails",
                columns: table => new
                {
                    QuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionSolutionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FillInQuestionSolutionDetails", x => x.QuestionSolutionDetailsID);
                    table.ForeignKey(
                        name: "FK_FillInQuestionSolutionDetails_QuestionSolutions_QuestionSolu~",
                        column: x => x.QuestionSolutionInformationID,
                        principalTable: "QuestionSolutions",
                        principalColumn: "QuestionSolutionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MultipleChoiceQuestionSolutionDetails",
                columns: table => new
                {
                    QuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionSolutionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MultipleChoiceQuestionSolutionDetails", x => x.QuestionSolutionDetailsID);
                    table.ForeignKey(
                        name: "FK_MultipleChoiceQuestionSolutionDetails_QuestionSolutions_Ques~",
                        column: x => x.QuestionSolutionInformationID,
                        principalTable: "QuestionSolutions",
                        principalColumn: "QuestionSolutionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SingleChoiceQuestionSolutionDetails",
                columns: table => new
                {
                    QuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionSolutionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SingleChoiceQuestionSolutionDetails", x => x.QuestionSolutionDetailsID);
                    table.ForeignKey(
                        name: "FK_SingleChoiceQuestionSolutionDetails_QuestionSolutions_Questi~",
                        column: x => x.QuestionSolutionInformationID,
                        principalTable: "QuestionSolutions",
                        principalColumn: "QuestionSolutionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TrueFalseQuestionSolutionDetails",
                columns: table => new
                {
                    QuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    QuestionSolutionInformationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrueFalseQuestionSolutionDetails", x => x.QuestionSolutionDetailsID);
                    table.ForeignKey(
                        name: "FK_TrueFalseQuestionSolutionDetails_QuestionSolutions_QuestionS~",
                        column: x => x.QuestionSolutionInformationID,
                        principalTable: "QuestionSolutions",
                        principalColumn: "QuestionSolutionInformationID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FillInQuestionUserAnswer",
                columns: table => new
                {
                    UserAnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FillInQuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false),
                    UserAnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FillInQuestionUserAnswer", x => x.UserAnswerID);
                    table.ForeignKey(
                        name: "FK_FillInQuestionUserAnswer_FillInQuestionSolutionDetails_FillI~",
                        column: x => x.FillInQuestionSolutionDetailsID,
                        principalTable: "FillInQuestionSolutionDetails",
                        principalColumn: "QuestionSolutionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MultipleChoiceQuestionUserAnswer",
                columns: table => new
                {
                    UserAnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MultipleChoiceQuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false),
                    UserAnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MultipleChoiceQuestionUserAnswer", x => x.UserAnswerID);
                    table.ForeignKey(
                        name: "FK_MultipleChoiceQuestionUserAnswer_MultipleChoiceQuestionSolut~",
                        column: x => x.MultipleChoiceQuestionSolutionDetailsID,
                        principalTable: "MultipleChoiceQuestionSolutionDetails",
                        principalColumn: "QuestionSolutionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SingleChoiceQuestionUserAnswer",
                columns: table => new
                {
                    UserAnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    SingleChoiceQuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false),
                    UserAnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SingleChoiceQuestionUserAnswer", x => x.UserAnswerID);
                    table.ForeignKey(
                        name: "FK_SingleChoiceQuestionUserAnswer_SingleChoiceQuestionSolutionD~",
                        column: x => x.SingleChoiceQuestionSolutionDetailsID,
                        principalTable: "SingleChoiceQuestionSolutionDetails",
                        principalColumn: "QuestionSolutionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TrueFalseQuestionUserAnswer",
                columns: table => new
                {
                    UserAnswerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TrueFalseQuestionSolutionDetailsID = table.Column<int>(type: "int", nullable: false),
                    UserAnswerText = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrueFalseQuestionUserAnswer", x => x.UserAnswerID);
                    table.ForeignKey(
                        name: "FK_TrueFalseQuestionUserAnswer_TrueFalseQuestionSolutionDetails~",
                        column: x => x.TrueFalseQuestionSolutionDetailsID,
                        principalTable: "TrueFalseQuestionSolutionDetails",
                        principalColumn: "QuestionSolutionDetailsID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_FillInQuestionAnswer_FillInQuestionDetailsID",
                table: "FillInQuestionAnswer",
                column: "FillInQuestionDetailsID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FillInQuestionDetails_QuestionInformationID",
                table: "FillInQuestionDetails",
                column: "QuestionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FillInQuestionSolutionDetails_QuestionSolutionInformationID",
                table: "FillInQuestionSolutionDetails",
                column: "QuestionSolutionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FillInQuestionUserAnswer_FillInQuestionSolutionDetailsID",
                table: "FillInQuestionUserAnswer",
                column: "FillInQuestionSolutionDetailsID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MultipleChoiceQuestionAnswer_MultipleChoiceQuestionDetailsID",
                table: "MultipleChoiceQuestionAnswer",
                column: "MultipleChoiceQuestionDetailsID");

            migrationBuilder.CreateIndex(
                name: "IX_MultipleChoiceQuestionDetails_QuestionInformationID",
                table: "MultipleChoiceQuestionDetails",
                column: "QuestionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MultipleChoiceQuestionSolutionDetails_QuestionSolutionInform~",
                table: "MultipleChoiceQuestionSolutionDetails",
                column: "QuestionSolutionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MultipleChoiceQuestionUserAnswer_MultipleChoiceQuestionSolut~",
                table: "MultipleChoiceQuestionUserAnswer",
                column: "MultipleChoiceQuestionSolutionDetailsID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCategories_Name",
                table: "QuestionCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionInformations_QuestionCategoryID",
                table: "QuestionInformations",
                column: "QuestionCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionInformations_QuizID",
                table: "QuestionInformations",
                column: "QuizID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionSolutions_QuestionInformationID",
                table: "QuestionSolutions",
                column: "QuestionInformationID");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionSolutions_QuizSolutionAttemptInformationID",
                table: "QuestionSolutions",
                column: "QuizSolutionAttemptInformationID");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSolutionAttempts_QuizId",
                table: "QuizSolutionAttempts",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSolutionAttempts_Username",
                table: "QuizSolutionAttempts",
                column: "Username");

            migrationBuilder.CreateIndex(
                name: "IX_SingleChoiceQuestionAnswer_SingleChoiceQuestionDetailsID",
                table: "SingleChoiceQuestionAnswer",
                column: "SingleChoiceQuestionDetailsID");

            migrationBuilder.CreateIndex(
                name: "IX_SingleChoiceQuestionDetails_QuestionInformationID",
                table: "SingleChoiceQuestionDetails",
                column: "QuestionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SingleChoiceQuestionSolutionDetails_QuestionSolutionInformat~",
                table: "SingleChoiceQuestionSolutionDetails",
                column: "QuestionSolutionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SingleChoiceQuestionUserAnswer_SingleChoiceQuestionSolutionD~",
                table: "SingleChoiceQuestionUserAnswer",
                column: "SingleChoiceQuestionSolutionDetailsID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrueFalseQuestionAnswer_TrueFalseQuestionDetailsID",
                table: "TrueFalseQuestionAnswer",
                column: "TrueFalseQuestionDetailsID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrueFalseQuestionDetails_QuestionInformationID",
                table: "TrueFalseQuestionDetails",
                column: "QuestionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrueFalseQuestionSolutionDetails_QuestionSolutionInformation~",
                table: "TrueFalseQuestionSolutionDetails",
                column: "QuestionSolutionInformationID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrueFalseQuestionUserAnswer_TrueFalseQuestionSolutionDetails~",
                table: "TrueFalseQuestionUserAnswer",
                column: "TrueFalseQuestionSolutionDetailsID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FillInQuestionAnswer");

            migrationBuilder.DropTable(
                name: "FillInQuestionUserAnswer");

            migrationBuilder.DropTable(
                name: "MultipleChoiceQuestionAnswer");

            migrationBuilder.DropTable(
                name: "MultipleChoiceQuestionUserAnswer");

            migrationBuilder.DropTable(
                name: "SingleChoiceQuestionAnswer");

            migrationBuilder.DropTable(
                name: "SingleChoiceQuestionUserAnswer");

            migrationBuilder.DropTable(
                name: "TrueFalseQuestionAnswer");

            migrationBuilder.DropTable(
                name: "TrueFalseQuestionUserAnswer");

            migrationBuilder.DropTable(
                name: "FillInQuestionDetails");

            migrationBuilder.DropTable(
                name: "FillInQuestionSolutionDetails");

            migrationBuilder.DropTable(
                name: "MultipleChoiceQuestionDetails");

            migrationBuilder.DropTable(
                name: "MultipleChoiceQuestionSolutionDetails");

            migrationBuilder.DropTable(
                name: "SingleChoiceQuestionDetails");

            migrationBuilder.DropTable(
                name: "SingleChoiceQuestionSolutionDetails");

            migrationBuilder.DropTable(
                name: "TrueFalseQuestionDetails");

            migrationBuilder.DropTable(
                name: "TrueFalseQuestionSolutionDetails");

            migrationBuilder.DropTable(
                name: "QuestionSolutions");

            migrationBuilder.DropTable(
                name: "QuestionInformations");

            migrationBuilder.DropTable(
                name: "QuizSolutionAttempts");

            migrationBuilder.DropTable(
                name: "QuestionCategories");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
