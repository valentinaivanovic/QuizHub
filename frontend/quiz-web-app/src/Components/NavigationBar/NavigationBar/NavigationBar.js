import SimpleNavBar from "../SimpleNavigationBar/SimpleNavigationBar";

function NavigationBar({user,handleLogout}) {
    let links = [];

    if (!user) {
        links = [
            { label: "Login", href:"/login" },
            { label: "Register", href: "/registration" }
        ];
    } else if (user.role !== "admin") {
        links = [
            { label: "Quizzes", href: "/quizzes" },
            { label: "My Results", href: "/results" },
            { label: "Global Ranking", href: "/globalranking" },
            { label: "Logout",href:"/login", onClick: handleLogout }
        ];
    } else if (user.role === "admin") {
        links = [
            { label: "Quizzes", href: "/quizzes" },
            { label: "Create Quiz", href: "/quizzes/create" },
            { label: "Categories", href: "/categories" },
            { label: "Users Results", href: "/usersresults" },
            { label: "My Results", href: "/results" },
            { label: "Global Ranking", href: "/globalranking" },
            { label: "Logout",href:"/login", onClick: handleLogout }
        ];
    }

    return (<SimpleNavBar links={links}></SimpleNavBar>);
}

export default NavigationBar;