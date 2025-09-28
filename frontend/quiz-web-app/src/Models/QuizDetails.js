class QuizDetails {
  constructor({quizID,title, description,difficultyLevel,modifiable, timeLimit, available, creationDate, questionsID}) 
  {
    this.quizID = quizID;
    this.title = title;
    this.description = description;
    this.difficultyLevel = difficultyLevel;
    this.modifiable = modifiable;
    this.timeLimit = QuizDetails.parseTimeSpan(timeLimit);
    this.available = available;
    this.creationDate = new Date(creationDate);
    this.questionsID = questionsID || [];
  }

  static parseTimeSpan(timeSpanStr) {
    if (!timeSpanStr) return null;

    const parts = timeSpanStr.split(':').map(Number);
    if (parts.length === 3) {
      const [hours, minutes, seconds] = parts;
      return (hours * 3600 + minutes * 60 + seconds) * 1000;
    }
    return null;
  }

  static fromJsonArray(jsonArray) {
    return jsonArray.map((item) => new QuizDetails(item));
  }

  static fromJson(json){
    return new QuizDetails(json);
  }
}

export default QuizDetails;