
(function () {
    "use strict";

    angular.module("schoolManagementApp")
        .controller("AcademicRecordController", [
            "academicRecordService",
            "authService",
            function (academicRecordService, authService) {
                var vm = this;

                vm.currentUser = authService.getCurrentUser();
                vm.role = authService.getCurrentRole();

                vm.records = [];
                vm.errorMessage = "";
                vm.successMessage = "";
                vm.isLoading = false;

                vm.isTeacher = vm.role === "Teacher";

                vm.record = {
                    studentId: null,
                    subject: "",
                    marks: null,
                    grade: "",
                    academicYear: ""
                };

                vm.editingRecordId = null;

                vm.loadRecords = function () {
                    vm.isLoading = true;
                    vm.errorMessage = "";

                    academicRecordService.getAll()
                        .then(function (response) {
                            vm.records = Array.isArray(response.data)
                                ? response.data
                                : [];
                        })
                        .catch(function (error) {
                            vm.errorMessage =
                                error.data && error.data.message
                                    ? error.data.message
                                    : "Unable to load academic records.";
                        })
                        .finally(function () {
                            vm.isLoading = false;
                        });
                };

                vm.saveRecord = function () {
                    vm.errorMessage = "";
                    vm.successMessage = "";

                    var request = {
                        studentId: Number(vm.record.studentId),
                        subject: vm.record.subject,
                        marks: Number(vm.record.marks),
                        grade: vm.record.grade,
                        academicYear: vm.record.academicYear
                    };

                    var operation = vm.editingRecordId
                        ? academicRecordService.update(
                            vm.editingRecordId,
                            request
                        )
                        : academicRecordService.create(request);

                    operation.then(function () {
                        vm.successMessage = vm.editingRecordId
                            ? "Academic record updated successfully."
                            : "Academic record created successfully.";

                        vm.resetForm();
                        vm.loadRecords();
                    }).catch(function (error) {
                        vm.errorMessage =
                            error.data && error.data.message
                                ? error.data.message
                                : "Unable to save the academic record.";
                    });
                };

                vm.editRecord = function (record) {
                    if (!vm.isTeacher) {
                        return;
                    }

                    vm.editingRecordId = record.recordId;

                    vm.record = {
                        studentId: record.studentId,
                        subject: record.subject,
                        marks: record.marks,
                        grade: record.grade,
                        academicYear: record.academicYear
                    };
                };

                vm.deleteRecord = function (recordId) {
                    if (!vm.isTeacher) {
                        return;
                    }

                    if (!window.confirm(
                        "Are you sure you want to delete this academic record?"
                    )) {
                        return;
                    }

                    academicRecordService.remove(recordId)
                        .then(function () {
                            vm.successMessage =
                                "Academic record deleted successfully.";

                            vm.loadRecords();
                        })
                        .catch(function (error) {
                            vm.errorMessage =
                                error.data && error.data.message
                                    ? error.data.message
                                    : "Unable to delete the academic record.";
                        });
                };

                vm.resetForm = function () {
                    vm.editingRecordId = null;

                    vm.record = {
                        studentId: null,
                        subject: "",
                        marks: null,
                        grade: "",
                        academicYear: ""
                    };
                };

                vm.loadRecords();
            }
        ]);
})();
