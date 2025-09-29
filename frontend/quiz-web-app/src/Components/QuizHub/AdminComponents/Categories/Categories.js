import { useState, useEffect } from "react";
import { Container, Card, Button, Form, Spinner, Modal, Table } from "react-bootstrap";
import axiosInstance from "../../../../axios";

const Categories = () => {
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [newCategoryName, setNewCategoryName] = useState("");
  const [editingCategory, setEditingCategory] = useState(null); // { id, name }
  const [saving, setSaving] = useState(false);

  const fetchCategories = async () => {
    setLoading(true);
    try {
      const res = await axiosInstance.get("/categories");
      setCategories(res.data || []);
    } catch (err) {
      console.error("Failed to fetch categories", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCategories();
  }, []);

  const handleDelete = async (id) => {

    try {
      await axiosInstance.delete(`/categories/${id}`);
      setCategories(categories.filter(c => c.categoryID !== id));
    } catch (err) {
      console.error("Failed to delete category", err);
    }
  };

  const handleUpdate = async () => {
    if (!editingCategory.name.trim()) return;

    setSaving(true);
    try {
      const res = await axiosInstance.patch(
        `/categories/${editingCategory.id}`,
        { name: editingCategory.name }
      );
      setCategories(categories.map(c => c.categoryID === res.data.categoryID ? res.data : c));
      setEditingCategory(null);
    } catch (err) {
      console.error("Failed to update category", err);
    } finally {
      setSaving(false);
    }
  };

  const handleCreate = async () => {
    if (!newCategoryName.trim()) return;

    setSaving(true);
    try {
      const res = await axiosInstance.post("/categories", { name: newCategoryName });
      setCategories([...categories, res.data]);
      setNewCategoryName("");
    } catch (err) {
      console.error("Failed to create category", err);
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <Container className="my-4 d-flex justify-content-center">
        <Spinner animation="border" />
      </Container>
    );
  }

  return (
    <Container className="my-4">
      <Card className="mb-4 p-3">
        <h3 className="d-flex justify-content-center">Manage Categories</h3>
        <Form className="d-flex mt-3 mb-3 d-flex justify-content-center" >
            <Form.Control
              type="text"
              placeholder="New Category Name"
              value={newCategoryName}
              onChange={(e) => setNewCategoryName(e.target.value)}
              isInvalid={newCategoryName.trim().length > 0 && newCategoryName.trim().length < 3}
            />
            <Button
              variant="success"
              className="ms-2"
              onClick={handleCreate}
              disabled={saving || newCategoryName.trim().length < 3}
            >
              Add
            </Button>
        </Form>

        <Table striped bordered hover responsive>
          <thead>
            <tr>
              <th className="text-center" style={{ width: "50%" }}>Name</th>
              <th className="text-center" style={{ width: "50%" }}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {categories.map((cat) => (
              <tr key={cat.categoryID}>
                <td className="text-center">{cat.name}</td>
                <td className="text-center">
                  {cat.modifiable && (
                    <>
                      <Button
                        variant="primary"
                        size="sm"
                        className="me-2"
                        onClick={() => setEditingCategory({ id: cat.categoryID, name: cat.name })}
                      >
                        Update
                      </Button>
                      <Button
                        variant="danger"
                        size="sm"
                        onClick={() => handleDelete(cat.categoryID)}
                      >
                        Delete
                      </Button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </Table>
      </Card>

      <Modal show={!!editingCategory} onHide={() => setEditingCategory(null)}>
        <Modal.Header closeButton>
          <Modal.Title  >Update Category</Modal.Title>
        </Modal.Header>
        <Modal.Body>
          <Form.Control
            type="text"
            value={editingCategory?.name || ""}
            onChange={(e) =>
              setEditingCategory({ ...editingCategory, name: e.target.value })
            }
            isInvalid={editingCategory?.name.trim().length > 0 && editingCategory?.name.trim().length < 3}
          />
          <Form.Control.Feedback type="invalid">
            Category name must be at least 3 characters long.
          </Form.Control.Feedback>
        </Modal.Body>

        <Modal.Footer className="justify-content-center">
          <Button variant="secondary" onClick={() => setEditingCategory(null)}>
            Cancel
          </Button>
          <Button
            variant="primary"
            onClick={handleUpdate}
            disabled={saving || (editingCategory?.name.trim().length < 3)}
          >
            Save
          </Button>
        </Modal.Footer>
      </Modal>
    </Container>
  );
};

export default Categories;