package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.LoginPage;
import com.shelfwise.selenium.pages.MyLoansPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Member login → My loans
 * Role: Member
 * Validates: loans page loads with table or empty state
 */
public class MemberMyLoansTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Member opens My loans";
    }

    @Test
    public void memberCanOpenMyLoans() {
        MyLoansPage loans = new LoginPage(driver, report)
                .open()
                .loginAs(Config.memberEmail(), Config.memberPassword())
                .openMyLoans();

        Assert.assertTrue(loans.hasTableOrEmptyState(), "Expected loans table or empty state");
    }
}
