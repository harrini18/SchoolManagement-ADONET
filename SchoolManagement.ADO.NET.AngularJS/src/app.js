
(function () {
    "use strict";

    angular.module("schoolManagementApp", ["ngRoute"])
        .constant("API_BASE_URL", "http://localhost:5134/api")
        .config([
            "$routeProvider",
            "$httpProvider",
            function ($routeProvider, $httpProvider) {

                $routeProvider
                    .when("/login", {
                        templateUrl: "src/views/login.html",
                        controller: "AuthController",
                        controllerAs: "auth"
                    })
                    .when("/register", {
                        templateUrl: "src/views/register.html",
                        controller: "AuthController",
                        controllerAs: "auth"
                    })
                    .when("/dashboard", {
                        templateUrl: "src/views/dashboard.html",
                        controller: "MainController",
                        controllerAs: "main"
                    })
                    .when("/records", {
                        templateUrl: "src/views/academic-records.html",
                        controller: "AcademicRecordController",
                        controllerAs: "records"
                    })
                    .otherwise({
                        redirectTo: "/login"
                    });

                $httpProvider.interceptors.push("authInterceptor");
            }
        ]);
})();
