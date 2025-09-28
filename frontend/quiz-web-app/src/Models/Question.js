import Answer from "../Models/Answer";

class Question {
  constructor({ questionID, type, text, questionCategory, answers, answer }) {
    this.questionID = questionID;
    this.type = type; // SingleChoice, MultipleChoice, TrueFalse, FillIn
    this.text = text;
    this.questionCategory = questionCategory;
    this.userAnswer="";
    this.userAnswers=[];
    
    if (type === "SingleChoice" || type === "MultipleChoice") {
      this.answers = Answer.fromJsonArray(answers);
    } else {
      this.answers = []; 
    }

    this.answer = answer ? new Answer(answer) : null; 
  }

  static fromJsonArray(jsonArray) {
    return jsonArray?.map((item) => new Question(item)) || [];
  }

   toSubmissionJSON() {
    const submission = { QuestionID: this.questionID };

    if (this.type === "TrueFalse" && this.userAnswer) {
      submission.TrueFalseUserAnswer = this.userAnswer === "True";
    } else if ((this.type === "SingleChoice" || this.type === "FillIn") && this.userAnswer) {
      submission.SingleUserAnswer = this.userAnswer;
    } else if (this.type === "MultipleChoice" && this.userAnswers?.length > 0) {
      submission.MultipleUserAnswers = this.userAnswers;
    }

    return submission;
  }
}

export default Question;