package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.pages.DashboardPage;
import com.shelfwise.selenium.pages.RegisterPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Member sign-up → account created → member dashboard
 * Role: new Member (unique email each run)
 * Validates: register form works, lands on dashboard with Member role
 */
public class MemberSignupTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Member sign-up creates account and opens member dashboard";
    }

    @Test
    public void memberCanSignUpAndCreateAccount() {
        // unique email so re-runs don't hit "already registered"
        String email = "TestUser" + System.currentTimeMillis() + "@mail.test";
        String password = "Member123";

        DashboardPage dash = new RegisterPage(driver, report)
                .open()
                .fillForm("Selenium Member", email, password)
                .submitAndLandOnDashboard();

        Assert.assertTrue(dash.titleText().toLowerCase().contains("member"),
                "Expected member dashboard after sign-up, got: " + dash.titleText());
        Assert.assertTrue(dash.roleChip().equalsIgnoreCase("Member"),
                "Expected Member role after sign-up, got: " + dash.roleChip());
        report.step("Sign-up verified for " + email);
    }
}
