
(function () {
    "use strict";

    angular.module("schoolManagementApp")
        .controller("AuthController", [
            "authService",
            "$location",
            function (authService, $location) {
                var vm = this;

                vm.credentials = {
                    email: "",
                    password: ""
                };

                vm.student = {
                    fullName: "",
                    email: "",
                    password: "",
                    admissionNumber: "",
                    gradeLevel: "",
                    section: ""
                };

                vm.errorMessage = "";
                vm.successMessage = "";
                vm.isLoading = false;

                vm.login = function () {
                    vm.errorMessage = "";
                    vm.isLoading = true;

                    authService.login(vm.credentials)
                        .then(function (response) {
                            $location.path("/dashboard");
                        })
                        .catch(function (error) {
                            vm.errorMessage =
                                error.data && error.data.message
                                    ? error.data.message
                                    : "Login failed. Please check your email and password.";
                        })
                        .finally(function () {
                            vm.isLoading = false;
                        });
                };

                vm.register = function () {
                    vm.errorMessage = "";
                    vm.successMessage = "";
                    vm.isLoading = true;

                    authService.registerStudent(vm.student)
                        .then(function () {
                            vm.successMessage =
                                "Student registration successful. You can now log in.";

                            $location.path("/login");
                        })
                        .catch(function (error) {
                            vm.errorMessage =
                                error.data && error.data.message
                                    ? error.data.message
                                    : "Registration failed. Please check your details.";
                        })
                        .finally(function () {
                            vm.isLoading = false;
                        });
                };

                vm.goToRegister = function () {
                    $location.path("/register");
                };

                vm.goToLogin = function () {
                    $location.path("/login");
                };
            }
        ]);
})();
