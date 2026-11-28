package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import org.openqa.selenium.WebDriver;

public class HomePage extends BasePage {

    public HomePage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
    }

    public HomePage open() {
        driver.get(Config.baseUrl() + "/");
        report.step("Open home page: " + Config.baseUrl());
        return this;
    }

    public LoginPage goToSignInFromNav() {
        click(ObjectMap.NAV_SIGN_IN, "Click nav 'Sign in'");
        return new LoginPage(driver, report);
    }

    public LoginPage goToSignInFromHero() {
        click(ObjectMap.HERO_SIGN_IN, "Click hero 'Sign in'");
        return new LoginPage(driver, report);
    }
}
