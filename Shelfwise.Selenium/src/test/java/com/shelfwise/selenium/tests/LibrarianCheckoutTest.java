package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.LoanDeskPage;
import com.shelfwise.selenium.pages.LoginPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Librarian login → Loan desk → check out a book
 * Role: Librarian
 * Validates: checkout form works and status/page reflects action
 */
public class LibrarianCheckoutTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Librarian checks out a book from Loan desk";
    }

    @Test
    public void librarianCanCheckoutBook() {
        LoanDeskPage desk = new LoginPage(driver, report)
                .open()
                .loginAs(Config.librarianEmail(), Config.librarianPassword())
                .openLoanDesk()
                .checkoutFirstOptions();

        String status = desk.statusMessage();
        Assert.assertTrue(
                status.toLowerCase().contains("checked out") || driver.getPageSource().contains("Open loans"),
                "Expected checkout confirmation or open loans list. Status was: " + status);
        report.step("Checkout flow completed");
    }
}
