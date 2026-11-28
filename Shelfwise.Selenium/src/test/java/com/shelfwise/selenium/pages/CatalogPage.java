package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;

public class CatalogPage extends BasePage {

    public CatalogPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
        WaitUtils.visible(driver, ObjectMap.CATALOG_SEARCH);
        report.step("Catalog page loaded");
    }

    public CatalogPage search(String keyword) {
        type(ObjectMap.CATALOG_SEARCH, keyword, "Type search keyword: " + keyword);
        click(ObjectMap.CATALOG_SEARCH_BTN, "Click Search");
        return this;
    }

    public int resultRowCount() {
        int count = driver.findElements(ObjectMap.CATALOG_ROWS).size();
        report.step("Catalog result rows visible: " + count);
        return count;
    }

    public boolean librarianAddBookVisible() {
        boolean visible = !driver.findElements(ObjectMap.CATALOG_ADD_BOOK).isEmpty();
        report.step("Add book button visible: " + visible);
        return visible;
    }
}
