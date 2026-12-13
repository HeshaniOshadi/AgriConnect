document.addEventListener("DOMContentLoaded", function () {

    console.log("AgriConnect Frontend loaded successfully!");

    const loginForm = document.getElementById("loginForm");

    if (!loginForm) {
        return;
    }

    const loginMessage = document.getElementById("loginMessage");


    // API CONFIGURATION FOR ALL USER ROLES

    const loginConfig = {

        farmer: {
            apiUrl: "http://localhost:5094/api/Auth/login",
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
            apiUrl: "http://localhost:5186/api/Officers/login",
            tokenKey: "officerToken",
            userKey: "officer",
            dashboard: "officer/dashboard.html"
        },

        admin: {
            apiUrl: "http://localhost:5130/api/Admins/login",
            tokenKey: "adminToken",
            userKey: "admin",
            dashboard: "admin/dashboard.html"
        }

    };


    // LOGIN FORM SUBMISSION

    loginForm.addEventListener("submit", async function (event) {

        event.preventDefault();

        const email =
            document.getElementById("email").value.trim();

        const password =
            document.getElementById("password").value;

        const role =
            document.getElementById("role").value;

        loginMessage.textContent = "";


        // VALIDATE INPUT

        if (!email || !password || !role) {

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                "Please fill in all fields.";

            return;
        }

        const config = loginConfig[role];


        // CHECK SELECTED ROLE

        if (!config) {

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                "Login is not configured for this role.";

            return;
        }

        const submitButton = loginForm.querySelector(
            'button[type="submit"]'
        );

        submitButton.disabled = true;

        submitButton.textContent = "Logging in...";


        try {

            console.log("Connecting to:", config.apiUrl);


            // SEND LOGIN REQUEST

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


            // HANDLE UNSUCCESSFUL LOGIN

            if (!response.ok) {

                loginMessage.style.color = "#c62828";

                if (response.status === 401) {

                    loginMessage.textContent =
                        data.message ||
                        "Invalid email or password.";

                } else if (response.status === 403) {

                    loginMessage.textContent =
                        data.message ||
                        "Access denied.";

                } else if (response.status === 404) {

                    loginMessage.textContent =
                        "Login API endpoint not found.";

                } else if (response.status >= 500) {

                    loginMessage.textContent =
                        "Server error. Please check the backend API.";

                } else {

                    loginMessage.textContent =
                        data.message ||
                        data.title ||
                        "Login failed. Please try again.";

                }

                return;
            }


            // GET AUTHENTICATED USER

            const user = data[config.userKey];


            // VALIDATE LOGIN RESPONSE

            if (!data.token || !user) {

                loginMessage.style.color = "#c62828";

                loginMessage.textContent =
                    "Invalid login response from server.";

                return;
            }


            // CLEAR PREVIOUS AUTHENTICATION SESSIONS

            sessionStorage.removeItem("farmerToken");
            sessionStorage.removeItem("farmer");

            sessionStorage.removeItem("supplierToken");
            sessionStorage.removeItem("supplier");

            sessionStorage.removeItem("officerToken");
            sessionStorage.removeItem("officer");

            sessionStorage.removeItem("adminToken");
            sessionStorage.removeItem("admin");

            sessionStorage.removeItem("userRole");


            // STORE AUTHENTICATED USER SESSION

            sessionStorage.setItem(
                config.tokenKey,
                data.token
            );

            sessionStorage.setItem(
                config.userKey,
                JSON.stringify(user)
            );

            sessionStorage.setItem(
                "userRole",
                role
            );


            // DISPLAY SUCCESS MESSAGE

            loginMessage.style.color = "#2e7d32";

            loginMessage.textContent =
                "Login successful! Redirecting...";


            // REDIRECT TO CORRECT DASHBOARD

            window.location.href = config.dashboard;


        } catch (error) {

            console.error("Login request failed:", error);

            loginMessage.style.color = "#c62828";

            loginMessage.textContent =
                `Cannot connect to ${role} API. Check the API connection and CORS configuration.`;


        } finally {

            submitButton.disabled = false;

            submitButton.textContent =
                "Login to AgriConnect";

        }

    });

});
