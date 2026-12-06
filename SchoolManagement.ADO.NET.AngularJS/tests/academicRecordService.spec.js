
describe("academicRecordService", function () {
    var academicRecordService;
    var httpBackend;
    var rootScope;
    var apiBaseUrl;
    var endpoint;

    beforeEach(module("schoolManagementApp"));

    beforeEach(inject(function (
        _academicRecordService_,
        _$httpBackend_,
        _$rootScope_,
        API_BASE_URL
    ) {
        academicRecordService = _academicRecordService_;
        httpBackend = _$httpBackend_;
        rootScope = _$rootScope_;
        apiBaseUrl = API_BASE_URL;
        endpoint = apiBaseUrl + "/AcademicRecords";

        // Handle AngularJS route-template requests.
        httpBackend.whenGET(/^src\/views\//).respond(200, "");
        rootScope.$digest();
        httpBackend.flush();
    }));

    afterEach(function () {
        httpBackend.verifyNoOutstandingExpectation();
        httpBackend.verifyNoOutstandingRequest();
    });

    it("should retrieve all academic records", function () {
        var records = [
            {
                recordId: 1,
                studentId: 1,
                subject: "Mathematics",
                marks: 95,
                grade: "A+"
            }
        ];

        httpBackend.expectGET(endpoint).respond(200, records);

        var result;

        academicRecordService.getAll().then(function (response) {
            result = response.data;
        });

        httpBackend.flush();

        expect(result.length).toBe(1);
        expect(result[0].subject).toBe("Mathematics");
    });

    it("should retrieve an academic record by ID", function () {
        var record = {
            recordId: 2,
            studentId: 1,
            subject: "Science",
            marks: 90,
            grade: "A"
        };

        httpBackend.expectGET(endpoint + "/2").respond(200, record);

        var result;

        academicRecordService.getById(2).then(function (response) {
            result = response.data;
        });

        httpBackend.flush();

        expect(result.recordId).toBe(2);
        expect(result.subject).toBe("Science");
    });

    it("should create an academic record", function () {
        var record = {
            studentId: 1,
            subject: "English",
            marks: 88,
            grade: "A",
            academicYear: "2026-2027"
        };

        httpBackend.expectPOST(endpoint, record).respond(200, {
            message: "Academic record created successfully.",
            recordId: 3
        });

        var result;

        academicRecordService.create(record).then(function (response) {
            result = response.data;
        });

        httpBackend.flush();

        expect(result.recordId).toBe(3);
    });

    it("should update an academic record", function () {
        var record = {
            studentId: 1,
            subject: "English",
            marks: 95,
            grade: "A+",
            academicYear: "2026-2027"
        };

        httpBackend.expectPUT(endpoint + "/3", record).respond(200, {
            message: "Academic record updated successfully."
        });

        var result;

        academicRecordService.update(3, record).then(function (response) {
            result = response.data;
        });

        httpBackend.flush();

        expect(result.message).toBe(
            "Academic record updated successfully."
        );
    });

    it("should delete an academic record", function () {
        httpBackend.expectDELETE(endpoint + "/3").respond(200, {
            message: "Academic record deleted successfully."
        });

        var result;

        academicRecordService.remove(3).then(function (response) {
            result = response.data;
        });

        httpBackend.flush();

        expect(result.message).toBe(
            "Academic record deleted successfully."
        );
    });

    it("should handle an API failure when retrieving records", function () {
        httpBackend.expectGET(endpoint).respond(500, {
            message: "Internal server error."
        });

        var errorResponse;

        academicRecordService.getAll().then(
            function () {
                fail("Expected the API request to fail.");
            },
            function (error) {
                errorResponse = error;
            }
        );

        httpBackend.flush();

        expect(errorResponse.status).toBe(500);
    });
});
