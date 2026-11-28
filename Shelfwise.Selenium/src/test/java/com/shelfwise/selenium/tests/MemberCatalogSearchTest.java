package com.shelfwise.selenium.tests;

import com.shelfwise.selenium.config.Config;
import com.shelfwise.selenium.pages.CatalogPage;
import com.shelfwise.selenium.pages.DashboardPage;
import com.shelfwise.selenium.pages.LoginPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Flow under test: Member login → Catalog → search keyword
 * Role: Member
 * Validates: search runs and returns rows; member does not see Add book
 */
public class MemberCatalogSearchTest extends BaseTest {

    @Override
    protected String flowDescription() {
        return "Member searches the catalog";
    }

    @Test
    public void memberCanSearchCatalog() {
        DashboardPage dash = new LoginPage(driver, report)
                .open()
                .loginAs(Config.memberEmail(), Config.memberPassword());

        CatalogPage catalog = dash.openCatalog().search("Hobbit");

        Assert.assertTrue(catalog.resultRowCount() >= 1, "Expected at least one search result for Hobbit");
        Assert.assertFalse(catalog.librarianAddBookVisible(), "Member must not see Add book");
    }
}
