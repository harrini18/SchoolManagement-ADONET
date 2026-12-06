
(function () {
    "use strict";

    angular.module("schoolManagementApp")
        .factory("academicRecordService", [
            "$http",
            "API_BASE_URL",
            function ($http, API_BASE_URL) {

                var endpoint = API_BASE_URL + "/AcademicRecords";

                function getAll() {
                    return $http.get(endpoint);
                }

                function getById(recordId) {
                    return $http.get(endpoint + "/" + recordId);
                }

                function create(record) {
                    return $http.post(endpoint, record);
                }

                function update(recordId, record) {
                    return $http.put(endpoint + "/" + recordId, record);
                }

                function remove(recordId) {
                    return $http.delete(endpoint + "/" + recordId);
                }

                return {
                    getAll: getAll,
                    getById: getById,
                    create: create,
                    update: update,
                    remove: remove
                };
            }
        ]);
})();
