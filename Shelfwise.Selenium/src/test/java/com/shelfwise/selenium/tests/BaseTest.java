package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.utils.DriverFactory;
import com.shelfwise.selenium.utils.HtmlReporter;
import org.openqa.selenium.WebDriver;
import org.testng.ITestResult;
import org.testng.annotations.AfterMethod;
import org.testng.annotations.BeforeMethod;

import java.lang.reflect.Method;
import java.nio.file.Path;

public abstract class BaseTest {

    protected WebDriver driver;
    protected HtmlReporter report;

    protected abstract String flowDescription();

    @BeforeMethod(alwaysRun = true)
    public void setUp(Method method) {
        driver = DriverFactory.create();
        report = new HtmlReporter(method.getName(), flowDescription());
    }

    @AfterMethod(alwaysRun = true)
    public void tearDown(ITestResult result) {
        try {
            if (result.getStatus() == ITestResult.FAILURE) {
                Throwable t = result.getThrowable();
                String msg = t != null ? t.getMessage() : "Test failed";
                report.markFailed(msg);
                report.stepFail("Test assertion/error", msg);
            }
            if (driver != null) {
                report.captureFinalScreenshot(driver);
            }
            Path reportFile = report.write();
            System.out.println("HTML report: " + reportFile.toAbsolutePath());
        } finally {
            if (driver != null) {
                driver.quit();
            }
        }
    }
}
