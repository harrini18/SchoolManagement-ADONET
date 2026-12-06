
module.exports = function (config) {
    config.set({
        basePath: "",

        frameworks: ["jasmine"],

        files: [
            "node_modules/angular/angular.min.js",
            "node_modules/angular-route/angular-route.min.js",
            "node_modules/angular-mocks/angular-mocks.js",

            "src/app.js",
            "src/services/authService.js",
            "src/services/academicRecordService.js",
            "src/controllers/mainController.js",
            "src/controllers/authController.js",
            "src/controllers/academicRecordController.js",

            "tests/**/*.spec.js"
        ],

        reporters: ["progress"],

        port: 9876,
        colors: true,
        logLevel: config.LOG_INFO,

        autoWatch: false,
        singleRun: true,

        captureTimeout: 120000,
        browserNoActivityTimeout: 120000,
        processKillTimeout: 5000,

        customLaunchers: {
            ChromeHeadlessStable: {
                base: "ChromeHeadless",
                flags: [
                    "--no-sandbox",
                    "--disable-gpu",
                    "--disable-extensions",
                    "--remote-debugging-port=0"
                ]
            }
        },

        browsers: ["ChromeHeadlessStable"]
    });
};