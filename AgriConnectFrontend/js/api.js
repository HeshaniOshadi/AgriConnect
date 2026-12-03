const API_CONFIG = {
    farmer: "https://localhost:7054",
    supplier: "https://localhost:7096",
    officer: "https://localhost:7259",
    admin: "https://localhost:7202"
};

const API = {


    async request(service, endpoint, options = {}) {

        const baseUrl = API_CONFIG[service];

        if (!baseUrl) {
            throw new Error(
                `Unknown API service: ${service}`
            );
        }

        const headers = {
            "Accept": "application/json",
            ...(options.headers || {})
        };


        if (
            options.body !== undefined &&
            !(options.body instanceof FormData)
        ) {
            headers["Content-Type"] = "application/json";
        }

        const response = await fetch(
            `${baseUrl}${endpoint}`,
            {
                ...options,
                headers
            }
        );

        if (!response.ok) {

            let errorMessage =
                `API request failed (${response.status})`;

            try {
                const errorData = await response.json();

                errorMessage =
                    errorData.message ||
                    errorData.title ||
                    errorMessage;

            } catch {
                // Keep the HTTP status message.
            }

            throw new Error(errorMessage);
        }

        if (response.status === 204) {
            return null;
        }

        const responseText = await response.text();

        if (!responseText) {
            return null;
        }

        try {
            return JSON.parse(responseText);
        } catch {
            return responseText;
        }
    },


    farmers: {

        getAll() {
            return API.request(
                "farmer",
                "/api/Farmers"
            );
        },

        getById(id) {
            return API.request(
                "farmer",
                `/api/Farmers/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "farmer",
                "/api/Farmers",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "farmer",
                `/api/Farmers/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "farmer",
                `/api/Farmers/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    cropListings: {

        getAll() {
            return API.request(
                "farmer",
                "/api/CropListings"
            );
        },

        getById(id) {
            return API.request(
                "farmer",
                `/api/CropListings/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "farmer",
                "/api/CropListings",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "farmer",
                `/api/CropListings/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "farmer",
                `/api/CropListings/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    supplyRequests: {

        getAll() {
            return API.request(
                "farmer",
                "/api/SupplyRequests"
            );
        },

        getById(id) {
            return API.request(
                "farmer",
                `/api/SupplyRequests/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "farmer",
                "/api/SupplyRequests",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "farmer",
                `/api/SupplyRequests/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "farmer",
                `/api/SupplyRequests/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    farmerOrders: {

        getAll() {
            return API.request(
                "farmer",
                "/api/FarmerOrders"
            );
        },

        getById(id) {
            return API.request(
                "farmer",
                `/api/FarmerOrders/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "farmer",
                "/api/FarmerOrders",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "farmer",
                `/api/FarmerOrders/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "farmer",
                `/api/FarmerOrders/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    suppliers: {

        getAll() {
            return API.request(
                "supplier",
                "/api/Suppliers"
            );
        },

        getById(id) {
            return API.request(
                "supplier",
                `/api/Suppliers/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "supplier",
                "/api/Suppliers",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "supplier",
                `/api/Suppliers/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "supplier",
                `/api/Suppliers/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    supplyProducts: {

        getAll() {
            return API.request(
                "supplier",
                "/api/SupplyProducts"
            );
        },

        getById(id) {
            return API.request(
                "supplier",
                `/api/SupplyProducts/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "supplier",
                "/api/SupplyProducts",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "supplier",
                `/api/SupplyProducts/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "supplier",
                `/api/SupplyProducts/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    supplierQuotations: {

        getAll() {
            return API.request(
                "supplier",
                "/api/SupplierQuotations"
            );
        },

        getById(id) {
            return API.request(
                "supplier",
                `/api/SupplierQuotations/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "supplier",
                "/api/SupplierQuotations",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "supplier",
                `/api/SupplierQuotations/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "supplier",
                `/api/SupplierQuotations/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    supplierOrders: {

        getAll() {
            return API.request(
                "supplier",
                "/api/SupplierOrders"
            );
        },

        getById(id) {
            return API.request(
                "supplier",
                `/api/SupplierOrders/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "supplier",
                "/api/SupplierOrders",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "supplier",
                `/api/SupplierOrders/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "supplier",
                `/api/SupplierOrders/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    officers: {

        getAll() {
            return API.request(
                "officer",
                "/api/Officers"
            );
        },

        getById(id) {
            return API.request(
                "officer",
                `/api/Officers/${encodeURIComponent(id)}`
            );
        }
    },


    supplyRequestReviews: {

        getAll() {
            return API.request(
                "officer",
                "/api/SupplyRequestReviews"
            );
        },

        getById(id) {
            return API.request(
                "officer",
                `/api/SupplyRequestReviews/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "officer",
                "/api/SupplyRequestReviews",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "officer",
                `/api/SupplyRequestReviews/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        }
    },


    quotationReviews: {

        getAll() {
            return API.request(
                "officer",
                "/api/QuotationReviews"
            );
        },

        getById(id) {
            return API.request(
                "officer",
                `/api/QuotationReviews/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "officer",
                "/api/QuotationReviews",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "officer",
                `/api/QuotationReviews/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        }
    },


    officerActivityLogs: {

        getAll() {
            return API.request(
                "officer",
                "/api/OfficerActivityLogs"
            );
        }
    },


    admins: {

        getAll() {
            return API.request(
                "admin",
                "/api/Admins"
            );
        },

        getById(id) {
            return API.request(
                "admin",
                `/api/Admins/${encodeURIComponent(id)}`
            );
        }
    },


    systemUsers: {

        getAll() {
            return API.request(
                "admin",
                "/api/SystemUsers"
            );
        },

        getById(id) {
            return API.request(
                "admin",
                `/api/SystemUsers/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "admin",
                "/api/SystemUsers",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "admin",
                `/api/SystemUsers/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        }
    },


    systemAnnouncements: {

        getAll() {
            return API.request(
                "admin",
                "/api/SystemAnnouncements"
            );
        },

        getById(id) {
            return API.request(
                "admin",
                `/api/SystemAnnouncements/${encodeURIComponent(id)}`
            );
        },

        create(data) {
            return API.request(
                "admin",
                "/api/SystemAnnouncements",
                {
                    method: "POST",
                    body: JSON.stringify(data)
                }
            );
        },

        update(id, data) {
            return API.request(
                "admin",
                `/api/SystemAnnouncements/${encodeURIComponent(id)}`,
                {
                    method: "PUT",
                    body: JSON.stringify(data)
                }
            );
        },

        delete(id) {
            return API.request(
                "admin",
                `/api/SystemAnnouncements/${encodeURIComponent(id)}`,
                {
                    method: "DELETE"
                }
            );
        }
    },


    userActivityLogs: {

        getAll() {
            return API.request(
                "admin",
                "/api/UserActivityLogs"
            );
        }
    }

};
