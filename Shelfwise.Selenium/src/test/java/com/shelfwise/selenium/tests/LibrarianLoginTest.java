package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.DashboardPage;
import com.shelfwise.selenium.pages.LoginPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Login as librarian → librarian dashboard + staff nav
 * Role: Librarian (test@librarian.com)
 * Validates: role chip, Loan desk link visible
 */
public class LibrarianLoginTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Librarian login → dashboard and staff navigation";
    }

    @Test
    public void librarianCanSignInAndSeeStaffNav() {
        DashboardPage dash = new LoginPage(driver, report)
                .open()
                .loginAs(Config.librarianEmail(), Config.librarianPassword());

        Assert.assertTrue(dash.titleText().toLowerCase().contains("librarian"),
                "Expected librarian dashboard title");
        Assert.assertEquals(dash.roleChip(), "LIBRARIAN");
        Assert.assertTrue(dash.hasLoanDeskLink(), "Librarian should see Loan desk link");
    }
}
