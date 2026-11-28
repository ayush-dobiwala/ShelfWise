package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.DashboardPage;
import com.shelfwise.selenium.pages.HomePage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Guest home → Sign in → Member dashboard → Sign out
 * Role: Member (test@member.com)
 * Validates: successful login, Member role chip, dashboard heading, logout
 */
public class MemberLoginTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Member login → dashboard → sign out";
    }

    @Test
    public void memberCanSignInAndSeeDashboard() {
        DashboardPage dash = new HomePage(driver, report)
                .open()
                .goToSignInFromNav()
                .loginAs(Config.memberEmail(), Config.memberPassword());

        Assert.assertTrue(dash.titleText().toLowerCase().contains("member"),
                "Expected member dashboard title");
        Assert.assertEquals(dash.roleChip().equalsIgnoreCase("Member"), true,
                "Expected Member role chip, got: " + dash.roleChip());
        dash.signOut();
    }
}
