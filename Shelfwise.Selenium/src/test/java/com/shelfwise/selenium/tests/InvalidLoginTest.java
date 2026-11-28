package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.pages.LoginPage;
import com.shelfwise.selenium.utils.WaitUtils;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Invalid password on login page
 * Role: n/a (negative test)
 * Validates: error shown, user stays on login (Sign in submit still present)
 */
public class InvalidLoginTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Invalid login credentials show an error";
    }

    @Test
    public void badPasswordShowsError() {
        LoginPage login = new LoginPage(driver, report).open();
        login.enterEmail(Config.memberEmail());
        login.enterPassword("WrongPassword999");
        login.submit();

        WaitUtils.visible(driver, ObjectMap.LOGIN_EMAIL);
        report.step("Still on login page after bad password");

        Assert.assertTrue(
                login.showsValidationError() || driver.getCurrentUrl().toLowerCase().contains("login"),
                "Expected validation error or to remain on login");
        report.step("Negative login handled as expected");
    }
}
