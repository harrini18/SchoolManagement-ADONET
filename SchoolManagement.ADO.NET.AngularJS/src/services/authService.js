
(function () {
    "use strict";

    angular.module("schoolManagementApp")

        .factory("authService", [
            "$http",
            "API_BASE_URL",
            function ($http, API_BASE_URL) {

                var TOKEN_KEY = "schoolManagementToken";
                var USER_KEY = "schoolManagementUser";

                function saveSession(response) {
                    sessionStorage.setItem(TOKEN_KEY, response.token);
                    sessionStorage.setItem(USER_KEY, JSON.stringify(response.user));
                }

                function getToken() {
                    return sessionStorage.getItem(TOKEN_KEY);
                }

                function getUser() {
                    var user = sessionStorage.getItem(USER_KEY);

                    if (!user) {
                        return null;
                    }

                    try {
                        return JSON.parse(user);
                    } catch (error) {
                        clearSession();
                        return null;
                    }
                }

                function clearSession() {
                    sessionStorage.removeItem(TOKEN_KEY);
                    sessionStorage.removeItem(USER_KEY);
                }

                function registerStudent(student) {
                    var request = {
                        fullName: student.fullName,
                        email: student.email,
                        password: student.password,
                        admissionNumber: student.admissionNumber,
                        gradeLevel: student.gradeLevel,
                        section: student.section
                    };

                    return $http.post(
                        API_BASE_URL + "/Auth/register",
                        request
                    );
                }

                function login(credentials) {
                    return $http.post(
                        API_BASE_URL + "/Auth/login",
                        {
                            email: credentials.email,
                            password: credentials.password
                        }
                    ).then(function (response) {
                        saveSession(response.data);
                        return response.data;
                    });
                }

                function logout() {
                    clearSession();
                }

                function isAuthenticated() {
                    return !!getToken() && !!getUser();
                }

                function getCurrentUser() {
                    return getUser();
                }

                function getCurrentRole() {
                    var user = getUser();
                    return user ? user.role : null;
                }

                return {
                    registerStudent: registerStudent,
                    login: login,
                    logout: logout,
                    getToken: getToken,
                    getCurrentUser: getCurrentUser,
                    getCurrentRole: getCurrentRole,
                    isAuthenticated: isAuthenticated
                };
            }
        ])

        .factory("authInterceptor", [
            "$injector",
            "$q",
            "API_BASE_URL",
            function ($injector, $q, API_BASE_URL) {

                return {
                    request: function (config) {

                        // Resolve authService lazily to avoid a circular dependency.
                        if (config.url.indexOf(API_BASE_URL) === 0) {
                            var authService = $injector.get("authService");
                            var token = authService.getToken();

                            if (token) {
                                config.headers.Authorization =
                                    "Bearer " + token;
                            }
                        }

                        return config;
                    },

                    responseError: function (rejection) {

                        var isApiRequest =
                            rejection.config &&
                            rejection.config.url.indexOf(API_BASE_URL) === 0;

                        if (rejection.status === 401 && isApiRequest) {
                            var authService = $injector.get("authService");
                            authService.logout();
                        }

                        return $q.reject(rejection);
                    }
                };
            }
        ]);
})();
