package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;

public class DashboardPage extends BasePage {

    public DashboardPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
    }

    public String titleText() {
        String t = text(ObjectMap.DASHBOARD_TITLE);
        report.step("Read dashboard title: " + t);
        return t;
    }

    public String roleChip() {
        String role = text(ObjectMap.ROLE_CHIP);
        report.step("Read role chip: " + role);
        return role;
    }

    public CatalogPage openCatalog() {
        click(ObjectMap.NAV_CATALOG, "Navigate to Catalog");
        return new CatalogPage(driver, report);
    }

    public MyLoansPage openMyLoans() {
        click(ObjectMap.NAV_MY_LOANS, "Navigate to My loans");
        return new MyLoansPage(driver, report);
    }

    public LoanDeskPage openLoanDesk() {
        click(ObjectMap.NAV_LOAN_DESK, "Navigate to Loan desk");
        return new LoanDeskPage(driver, report);
    }

    public ReportsPage openReports() {
        click(ObjectMap.NAV_REPORTS, "Navigate to Reports");
        return new ReportsPage(driver, report);
    }

    public boolean hasLoanDeskLink() {
        try {
            return driver.findElements(ObjectMap.NAV_LOAN_DESK).stream().anyMatch(e -> e.isDisplayed());
        } catch (Exception e) {
            return false;
        }
    }

    public void signOut() {
        click(ObjectMap.NAV_SIGN_OUT, "Click Sign out");
        WaitUtils.visible(driver, ObjectMap.NAV_SIGN_IN);
        report.step("Signed out — Sign in visible again");
    }
}
