using Microsoft.EntityFrameworkCore;
using KvizWebServer.Models.Abstraction;
using KvizWebServer.Models.QuizSolution;
using KvizWebServer.Models.Quizzes;
using KvizWebServer.Models.Quizzes.Answer;
using KvizWebServer.Models.User;
using KvizWebServer.Models.Quizzes.Details;
using KvizWebServer.Models.QuizSolution.SolutionDetails;
using KvizWebServer.Models.QuizSolution.UserAnswers;

namespace KvizWebServer.Infrastructure
{
    public class QuizHubDbContext : DbContext
    {
        //User
        public DbSet<User> Users { get; set; }

        //QuestionCategories
        public DbSet<QuestionCategory> QuestionCategories { get; set; }

        //Quiz 
        public DbSet<Quiz> Quizzes { get; set; }

        public DbSet<QuestionInformation> QuestionInformations { get; set; }

        //Quiz-Details
        public DbSet<SingleChoiceQuestionDetails> SingleChoiceQuestionDetails { get; set; }
        public DbSet<MultipleChoiceQuestionDetails> MultipleChoiceQuestionDetails { get; set; }
        public DbSet<TrueFalseQuestionDetails> TrueFalseQuestionDetails { get; set; }
        public DbSet<FillInQuestionDetails> FillInQuestionDetails { get; set; }

        //Quiz-Answers
        public DbSet<SingleChoiceQuestionAnswer> SingleChoiceQuestionAnswer { get; set; }
        public DbSet<MultipleChoiceQuestionAnswer> MultipleChoiceQuestionAnswer { get; set; }
        public DbSet<FillInQuestionAnswer> FillInQuestionAnswer { get; set; }
        public DbSet<TrueFalseQuestionAnswer> TrueFalseQuestionAnswer { get; set; }

        //SoulutionAttempt 
        public DbSet<QuizSolutionAttempt> QuizSolutionAttempts { get; set; }

        public DbSet<QuestionSolutionInformation> QuestionSolutions { get; set; }

        //Solution-Details
        public DbSet<SingleChoiceQuestionSolutionDetails> SingleChoiceQuestionSolutionDetails { get; set; }
        public DbSet<MultipleChoiceQuestionSolutionDetails> MultipleChoiceQuestionSolutionDetails { get; set; }
        public DbSet<TrueFalseQuestionSolutionDetails> TrueFalseQuestionSolutionDetails { get; set; }
        public DbSet<FillInQuestionSolutionDetails> FillInQuestionSolutionDetails { get; set; }

        //Solution-UserAnswer
        public DbSet<SingleChoiceQuestionUserAnswer> SingleChoiceQuestionUserAnswer { get; set; }
        public DbSet<MultipleChoiceQuestionUserAnswer> MultipleChoiceQuestionUserAnswer { get; set; }
        public DbSet<FillInQuestionUserAnswer> FillInQuestionUserAnswer { get; set; }
        public DbSet<TrueFalseQuestionUserAnswer> TrueFalseQuestionUserAnswer { get; set; }

        public QuizHubDbContext(DbContextOptions<QuizHubDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Ignore<QuestionDetailsBase>();
            modelBuilder.Ignore<QuestionSolutionDetailsBase>();
            modelBuilder.Ignore<AnswerBase>();
            modelBuilder.Ignore<UserAnswerBase>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuizHubDbContext).Assembly);
        }
    }
}
