class Category {
  constructor(categoryID, name) {
    this.categoryID = categoryID;
    this.name = name;
  }

  static fromJson(json) {
    return new Category(json.categoryID, json.name);
  }

  static fromJsonArray(jsonArray) {
    return jsonArray.map((c) => Category.fromJson(c));
  }
}

export default Category;