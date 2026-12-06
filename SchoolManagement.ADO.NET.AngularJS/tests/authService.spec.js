
describe("authService", function () {
    var authService;
    var httpBackend;
    var apiBaseUrl;
    var rootScope;

    beforeEach(module("schoolManagementApp"));

    beforeEach(inject(function (
        _authService_,
        _$httpBackend_,
        _$rootScope_,
        API_BASE_URL
    ) {
        authService = _authService_;
        httpBackend = _$httpBackend_;
        rootScope = _$rootScope_;
        apiBaseUrl = API_BASE_URL;

        // Handle AngularJS's automatic route-template request.
        httpBackend.whenGET(/^src\/views\//).respond(200, "");

        // Start the initial route and complete its template request.
        rootScope.$digest();
        httpBackend.flush();

        sessionStorage.clear();
    }));

    afterEach(function () {
        httpBackend.verifyNoOutstandingExpectation();
        httpBackend.verifyNoOutstandingRequest();
        sessionStorage.clear();
    });

    it("should register a student without sending a role", function () {
        var student = {
            fullName: "Test Student",
            email: "test@example.com",
            password: "Student@12345",
            admissionNumber: "TEST001",
            gradeLevel: "10",
            section: "A"
        };

        httpBackend.expectPOST(
            apiBaseUrl + "/Auth/register",
            function (data) {
                var request = JSON.parse(data);

                return request.fullName === student.fullName &&
                    request.email === student.email &&
                    request.admissionNumber === student.admissionNumber &&
                    !Object.prototype.hasOwnProperty.call(request, "role");
            }
        ).respond(200, {
            message: "Student registration successful.",
            userId: 10,
            fullName: "Test Student",
            email: "test@example.com",
            role: "Student"
        });

        authService.registerStudent(student);

        httpBackend.flush();
    });

    it("should save the token and user after successful login", function () {
        var response = {
            message: "Login successful.",
            token: "test-jwt-token",
            user: {
                userId: 1,
                fullName: "Test Student",
                email: "app2.student.test@example.com",
                role: "Student"
            }
        };

        httpBackend.expectPOST(
            apiBaseUrl + "/Auth/login",
            {
                email: "app2.student.test@example.com",
                password: "Student@12345"
            }
        ).respond(200, response);

        authService.login({
            email: "app2.student.test@example.com",
            password: "Student@12345"
        });

        httpBackend.flush();

        expect(authService.getToken()).toBe("test-jwt-token");
        expect(authService.getCurrentUser().role).toBe("Student");
        expect(authService.isAuthenticated()).toBe(true);
    });

    it("should clear the session after logout", function () {
        sessionStorage.setItem("schoolManagementToken", "test-token");
        sessionStorage.setItem(
            "schoolManagementUser",
            JSON.stringify({
                userId: 1,
                role: "Student"
            })
        );

        authService.logout();

        expect(authService.getToken()).toBeNull();
        expect(authService.getCurrentUser()).toBeNull();
        expect(authService.isAuthenticated()).toBe(false);
    });
});
