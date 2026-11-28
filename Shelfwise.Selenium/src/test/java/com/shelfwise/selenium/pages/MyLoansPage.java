package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;

public class MyLoansPage extends BasePage {

    public MyLoansPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
        WaitUtils.visible(driver, ObjectMap.DASHBOARD_TITLE);
        report.step("My loans page loaded: " + text(ObjectMap.DASHBOARD_TITLE));
    }

    public boolean hasTableOrEmptyState() {
        boolean table = !driver.findElements(ObjectMap.LOANS_TABLE).isEmpty();
        boolean empty = !driver.findElements(ObjectMap.LOANS_EMPTY).isEmpty();
        report.step("Loans table present: " + table + " | empty state: " + empty);
        return table || empty;
    }
}
