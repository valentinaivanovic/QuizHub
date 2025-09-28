class SimplifiedQuiz {
  constructor({ quizID, title, creationDate, difficultyLevel, modifiable,available,description}) {
    this.quizID = quizID;
    this.title = title;
    this.creationDate = new Date(creationDate);
    this.difficultyLevel = difficultyLevel;
    this.modifiable = modifiable;
    this.available=available;
    this.description=description;
  }

  static fromJsonArray(jsonArray) {
    return jsonArray.map((item) => new SimplifiedQuiz(item));
  }
}

export default SimplifiedQuiz;