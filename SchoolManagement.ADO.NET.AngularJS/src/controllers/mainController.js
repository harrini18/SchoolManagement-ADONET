
(function () {
    "use strict";

    angular.module("schoolManagementApp")
        .controller("MainController", [
            "authService",
            "$location",
            function (authService, $location) {
                var vm = this;

                vm.currentUser = authService.getCurrentUser();
                vm.isAuthenticated = authService.isAuthenticated();

                vm.logout = function () {
                    authService.logout();
                    vm.currentUser = null;
                    vm.isAuthenticated = false;
                    $location.path("/login");
                };

                vm.openRecords = function () {
                    $location.path("/records");
                };

                vm.openDashboard = function () {
                    $location.path("/dashboard");
                };
            }
        ]);
})();
