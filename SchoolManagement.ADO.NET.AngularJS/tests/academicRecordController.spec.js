
describe("AcademicRecordController", function () {
    var $controller;
    var $rootScope;
    var $q;
    var $httpBackend;
    var academicRecordService;
    var controller;
    var currentRole = "Student";

    beforeEach(function () {
        currentRole = "Student";
    });

    beforeEach(module("schoolManagementApp"));

    beforeEach(module(function ($provide) {
        $provide.factory("academicRecordService", ["$q", function ($q) {
            return {
                getAll: jasmine.createSpy("getAll").and.callFake(function () {
                    return $q.when({ data: [] });
                }),
                getById: jasmine.createSpy("getById"),
                create: jasmine.createSpy("create").and.callFake(function () {
                    return $q.when({ data: {} });
                }),
                update: jasmine.createSpy("update").and.callFake(function () {
                    return $q.when({ data: {} });
                }),
                remove: jasmine.createSpy("remove").and.callFake(function () {
                    return $q.when({ data: {} });
                })
            };
        }]);

        $provide.value("authService", {
            getCurrentUser: function () {
                return {
                    userId: currentRole === "Teacher" ? 2 : 1,
                    role: currentRole
                };
            },
            getCurrentRole: function () {
                return currentRole;
            }
        });
    }));

    beforeEach(inject(function (
        _$controller_,
        _$rootScope_,
        _$q_,
        _$httpBackend_,
        _academicRecordService_
    ) {
        $controller = _$controller_;
        $rootScope = _$rootScope_;
        $q = _$q_;
        $httpBackend = _$httpBackend_;
        academicRecordService = _academicRecordService_;

        $httpBackend.whenGET(/^src\/views\//).respond(200, "");
        $rootScope.$digest();
        $httpBackend.flush();
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    function createController(role) {
        currentRole = role;
        controller = $controller("AcademicRecordController");
        $rootScope.$digest();
        return controller;
    }

    it("should identify a Student and disable teacher controls", function () {
        var vm = createController("Student");

        expect(vm.role).toBe("Student");
        expect(vm.isTeacher).toBe(false);
    });

    it("should identify a Teacher and enable teacher controls", function () {
        var vm = createController("Teacher");

        expect(vm.role).toBe("Teacher");
        expect(vm.isTeacher).toBe(true);
    });

    it("should prevent a Student from editing a record", function () {
        var vm = createController("Student");

        vm.editRecord({
            recordId: 1,
            studentId: 1,
            subject: "Mathematics",
            marks: 90,
            grade: "A",
            academicYear: "2026-2027"
        });

        expect(vm.editingRecordId).toBeNull();
        expect(academicRecordService.update).not.toHaveBeenCalled();
    });

    it("should prevent a Student from deleting a record", function () {
        var vm = createController("Student");

        spyOn(window, "confirm").and.returnValue(true);
        vm.deleteRecord(1);

        expect(academicRecordService.remove).not.toHaveBeenCalled();
        expect(window.confirm).not.toHaveBeenCalled();
    });

    it("should load academic records successfully", function () {
        var records = [{
            recordId: 1,
            studentId: 1,
            subject: "Mathematics",
            marks: 95,
            grade: "A+",
            academicYear: "2026-2027"
        }];

        academicRecordService.getAll.and.returnValue(
            $q.when({ data: records })
        );

        var vm = createController("Student");

        expect(vm.records.length).toBe(1);
        expect(vm.records[0].subject).toBe("Mathematics");
        expect(vm.isLoading).toBe(false);
    });

    it("should display an error when loading records fails", function () {
        academicRecordService.getAll.and.returnValue(
            $q.reject({
                data: {
                    message: "Unable to retrieve records."
                }
            })
        );

        var vm = createController("Student");

        expect(vm.errorMessage).toBe("Unable to retrieve records.");
        expect(vm.isLoading).toBe(false);
    });

    it("should create a record successfully as a Teacher", function () {
        var vm = createController("Teacher");

        vm.record = {
            studentId: 1,
            subject: "Science",
            marks: 90,
            grade: "A",
            academicYear: "2026-2027"
        };

        vm.saveRecord();
        $rootScope.$digest();

        expect(academicRecordService.create).toHaveBeenCalled();
        expect(vm.successMessage).toBe(
            "Academic record created successfully."
        );
    });

    it("should display an error when saving a record fails", function () {
        var deferred = $q.defer();

        academicRecordService.create.and.returnValue(deferred.promise);

        var vm = createController("Teacher");

        vm.record = {
            studentId: 1,
            subject: "Science",
            marks: 90,
            grade: "A",
            academicYear: "2026-2027"
        };

        vm.saveRecord();

        deferred.reject({
            data: {
                message: "Unable to save record."
            }
        });

        $rootScope.$digest();

        expect(vm.errorMessage).toBe("Unable to save record.");
    });

    it("should delete a record successfully as a Teacher", function () {
        var vm = createController("Teacher");

        spyOn(window, "confirm").and.returnValue(true);

        vm.deleteRecord(1);
        $rootScope.$digest();

        expect(academicRecordService.remove).toHaveBeenCalledWith(1);
        expect(vm.successMessage).toBe(
            "Academic record deleted successfully."
        );
    });
});
