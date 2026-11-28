package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.LoginPage;
import com.shelfwise.selenium.pages.ReportsPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Librarian login → Reports
 * Role: Librarian
 * Validates: reports page opens with multiple panels (raw SQL sections)
 */
public class LibrarianReportsNavTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Librarian opens Reports page";
    }

    @Test
    public void librarianCanOpenReports() {
        ReportsPage reports = new LoginPage(driver, report)
                .open()
                .loginAs(Config.librarianEmail(), Config.librarianPassword())
                .openReports();

        Assert.assertTrue(reports.panelCount() >= 3, "Expected at least 3 report panels");
    }
}
