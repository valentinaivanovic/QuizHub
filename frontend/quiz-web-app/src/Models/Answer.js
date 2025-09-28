class Answer{

    constructor({ answerID, answerText, isCorrect }) {
        this.answerID = answerID;
        this.answerText = answerText;
        this.isCorrect = isCorrect || false; 
    }

    static fromJsonArray(jsonArray) {
        console.log(jsonArray);
        return jsonArray?.map((a) => new Answer(a)) || [];
    }

    static fromJson(json){
        return Answer(json);
    }
}

export default Answer;