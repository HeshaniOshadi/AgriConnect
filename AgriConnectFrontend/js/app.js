
document.addEventListener("DOMContentLoaded", function () {

    console.log("AgriConnect Frontend loaded successfully!");

    const loginForm = document.getElementById("loginForm");

    if (!loginForm) {
        return;
    }

    const loginMessage = document.getElementById("loginMessage");

    // API configuration for each user role
    const loginConfig = {

    farmer: {
        apiUrl: "https://localhost:7054/api/Auth/login",
        tokenKey: "farmerToken",
        userKey: "farmer",
        dashboard: "farmer/dashboard.html"
    },

    supplier: {
        apiUrl: "http://localhost:5078/api/Suppliers/login",
        tokenKey: "supplierToken",
        userKey: "supplier",
        dashboard: "supplier/dashboard.html"
    },

    officer: {
        apiUrl: "OFFICER_LOGIN_API_URL",
        tokenKey: "officerToken",
        userKey: "officer",
        dashboard: "officer/dashboard.html"
    },

    admin: {
        apiUrl: "ADMIN_LOGIN_API_URL",
        tokenKey: "adminToken",
        userKey: "admin",
        dashboard: "admin/dashboard.html"
    }

};

    loginForm.addEventListener("submit", async function (event) {

        event.preventDefault();

        const email = document.getElementById("email").value.trim();

        const password = document.getElementById("password").value;

        const role = document.getElementById("role").value;

        loginMessage.textContent = "";

        // Validate input
        if (!email || !password || !role) {

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                "Please fill in all fields.";

            return;
        }

        const config = loginConfig[role];

        // Check whether selected role is supported
        if (!config) {

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                "Login is not yet configured for this role.";

            return;
        }

        const submitButton = loginForm.querySelector(
            'button[type="submit"]'
        );

        submitButton.disabled = true;
        submitButton.textContent = "Logging in...";

        try {

            // Send login request to selected API
            const response = await fetch(config.apiUrl, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },

                body: JSON.stringify({
                    email: email,
                    password: password
                })

            });

            const data = await response.json().catch(() => ({}));

            // Handle unsuccessful login
            if (!response.ok) {

                loginMessage.style.color = "#c62828";

                loginMessage.textContent =
                    data.message || "Invalid email or password.";

                return;
            }

            const user = data[config.userKey];

            // Validate login response
            if (!data.token || !user) {

                loginMessage.style.color = "#c62828";

                loginMessage.textContent =
                    "Invalid login response from server.";

                return;
            }

            // Clear previous authentication sessions
            sessionStorage.removeItem("farmerToken");
            sessionStorage.removeItem("farmer");

            sessionStorage.removeItem("supplierToken");
            sessionStorage.removeItem("supplier");

            sessionStorage.removeItem("userRole");

            // Store authenticated user session
            sessionStorage.setItem(
                config.tokenKey,
                data.token
            );

            sessionStorage.setItem(
                config.userKey,
                JSON.stringify(user)
            );

            sessionStorage.setItem("userRole", role);

            // Display success message
            loginMessage.style.color = "#2e7d32";

            loginMessage.textContent =
                "Login successful! Redirecting...";

            // Redirect to correct dashboard
            window.location.href = config.dashboard;

        } catch (error) {

            console.error("Login request failed:", error);

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                `Cannot connect to ${role} API. Please check that it is running.`;

        } finally {

            submitButton.disabled = false;

            submitButton.textContent =
                "Login to AgriConnect";

        }

    });

});
