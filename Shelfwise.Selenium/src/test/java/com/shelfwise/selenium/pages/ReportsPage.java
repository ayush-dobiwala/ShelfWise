package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;

public class ReportsPage extends BasePage {

    public ReportsPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
        WaitUtils.visible(driver, ObjectMap.REPORTS_TITLE);
        report.step("Reports page title visible");
    }

    public int panelCount() {
        int n = driver.findElements(ObjectMap.REPORT_PANELS).size();
        report.step("Report panels found: " + n);
        return n;
    }
}
