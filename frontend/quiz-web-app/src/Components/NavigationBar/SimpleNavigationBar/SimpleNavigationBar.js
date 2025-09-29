import {Button, Navbar, Nav, Container, NavbarBrand } from "react-bootstrap";
import {Link} from 'react-router-dom';

function SimpleNavBar({ links }) {
  return (
    <Navbar bg="dark" variant="dark" expand="lg" sticky="top">
      <Container fluid className="px-2">
        <NavbarBrand>Quiz Hub</NavbarBrand>
        <Navbar.Toggle aria-controls="navbar-nav" />
        <Navbar.Collapse id="navbar-nav">
          <Nav className="ms-auto d-flex flex-column flex-lg-row">
            {links.map((link, index) => (
              <Button
                key={index}
                variant="outline-light"
                className="me-lg-2 mb-2 mt-2 mb-lg-0"
                as={Link}
                to={link.href}
                onClick={link.onClick}
              >
                {link.label}
              </Button>
            ))}
          </Nav>
        </Navbar.Collapse>
      </Container>
    </Navbar>
  );
}

export default SimpleNavBar;