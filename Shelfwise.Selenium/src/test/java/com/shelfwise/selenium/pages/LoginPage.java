package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.support.ui.WebDriverWait;

import java.time.Duration;

public class LoginPage extends BasePage {

    public LoginPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
    }

    public LoginPage open() {
        driver.get(Config.baseUrl() + "/Identity/Account/Login");
        report.step("Open login page");
        WaitUtils.visible(driver, ObjectMap.LOGIN_EMAIL);
        return this;
    }

    public LoginPage enterEmail(String email) {
        type(ObjectMap.LOGIN_EMAIL, email, "Enter email: " + email);
        return this;
    }

    public LoginPage enterPassword(String password) {
        type(ObjectMap.LOGIN_PASSWORD, password, "Enter password");
        return this;
    }

    public void submit() {
        click(ObjectMap.LOGIN_SUBMIT, "Click 'Sign in' submit");
    }

    public DashboardPage loginAs(String email, String password) {
        enterEmail(email);
        enterPassword(password);
        submit();

        new WebDriverWait(driver, Duration.ofSeconds(Config.explicitWaitSeconds()))
                .until(d -> !d.getCurrentUrl().toLowerCase().contains("/identity/account/login"));
        report.step("Left login page → " + driver.getCurrentUrl());

        WaitUtils.visible(driver, ObjectMap.ROLE_CHIP);
        report.step("Signed in — role chip visible");
        return new DashboardPage(driver, report);
    }

    public boolean showsValidationError() {
        return isDisplayed(ObjectMap.LOGIN_VALIDATION);
    }
}
