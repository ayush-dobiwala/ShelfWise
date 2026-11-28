package com.shelfwise.selenium.utils;

import com.shelfwise.selenium.config.Config;
import org.openqa.selenium.By;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import java.time.Duration;

public final class WaitUtils {

    private WaitUtils() {
    }

    public static WebElement visible(WebDriver driver, By locator) {
        return new WebDriverWait(driver, Duration.ofSeconds(Config.explicitWaitSeconds()))
                .until(ExpectedConditions.visibilityOfElementLocated(locator));
    }

    public static WebElement clickable(WebDriver driver, By locator) {
        return new WebDriverWait(driver, Duration.ofSeconds(Config.explicitWaitSeconds()))
                .until(ExpectedConditions.elementToBeClickable(locator));
    }

    public static boolean urlContains(WebDriver driver, String fragment) {
        return new WebDriverWait(driver, Duration.ofSeconds(Config.explicitWaitSeconds()))
                .until(ExpectedConditions.urlContains(fragment));
    }
}
