package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.By;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.WebElement;

public abstract class BasePage {

    protected final WebDriver driver;
    protected final HtmlReporter report;

    protected BasePage(WebDriver driver, HtmlReporter report) {
        this.driver = driver;
        this.report = report;
    }

    protected void click(By locator, String stepLabel) {
        WaitUtils.clickable(driver, locator).click();
        report.step(stepLabel);
    }

    protected void type(By locator, String text, String stepLabel) {
        WebElement el = WaitUtils.visible(driver, locator);
        el.clear();
        el.sendKeys(text);
        report.step(stepLabel);
    }

    protected String text(By locator) {
        return WaitUtils.visible(driver, locator).getText().trim();
    }

    protected boolean isDisplayed(By locator) {
        try {
            return WaitUtils.visible(driver, locator).isDisplayed();
        } catch (Exception e) {
            return false;
        }
    }
}
