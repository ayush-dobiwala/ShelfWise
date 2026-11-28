package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.support.ui.WebDriverWait;

import java.time.Duration;

public class RegisterPage extends BasePage {

    public RegisterPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
    }

    public RegisterPage open() {
        driver.get(Config.baseUrl() + "/Identity/Account/Register");
        report.step("Open register / sign-up page");
        WaitUtils.visible(driver, ObjectMap.REGISTER_NAME);
        return this;
    }

    public RegisterPage fillForm(String name, String email, String password) {
        type(ObjectMap.REGISTER_NAME, name, "Enter full name: " + name);
        type(ObjectMap.REGISTER_EMAIL, email, "Enter email: " + email);
        type(ObjectMap.REGISTER_PASSWORD, password, "Enter password");
        type(ObjectMap.REGISTER_CONFIRM, password, "Confirm password");
        return this;
    }

    public DashboardPage submitAndLandOnDashboard() {
        click(ObjectMap.REGISTER_SUBMIT, "Click 'Create account'");
        new WebDriverWait(driver, Duration.ofSeconds(Config.explicitWaitSeconds()))
                .until(d -> !d.getCurrentUrl().toLowerCase().contains("/identity/account/register"));
        report.step("Left register page → " + driver.getCurrentUrl());
        WaitUtils.visible(driver, ObjectMap.ROLE_CHIP);
        report.step("Account created — signed in with role chip visible");
        return new DashboardPage(driver, report);
    }
}
