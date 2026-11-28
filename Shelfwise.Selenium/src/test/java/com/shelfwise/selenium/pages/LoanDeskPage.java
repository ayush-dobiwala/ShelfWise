package com.shelfwise.selenium.pages;

import com.shelfwise.selenium.objectmap.ObjectMap;
import com.shelfwise.selenium.utils.HtmlReporter;
import com.shelfwise.selenium.utils.WaitUtils;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.support.ui.Select;

public class LoanDeskPage extends BasePage {

    public LoanDeskPage(WebDriver driver, HtmlReporter report) {
        super(driver, report);
        WaitUtils.visible(driver, ObjectMap.DESK_BOOK_SELECT);
        report.step("Loan desk loaded");
    }

    public LoanDeskPage checkoutFirstOptions() {
        Select books = new Select(WaitUtils.visible(driver, ObjectMap.DESK_BOOK_SELECT));
        Select members = new Select(WaitUtils.visible(driver, ObjectMap.DESK_MEMBER_SELECT));

        if (books.getOptions().isEmpty() || members.getOptions().isEmpty()) {
            report.stepFail("Checkout dropdowns empty", "Need seeded books/members with availability");
            throw new IllegalStateException("Checkout dropdowns empty");
        }

        books.selectByIndex(0);
        report.step("Select first available book");
        members.selectByIndex(0);
        report.step("Select first member");
        click(ObjectMap.DESK_CHECKOUT_BTN, "Click Check out");
        return this;
    }

    public String statusMessage() {
        if (isDisplayed(ObjectMap.DESK_STATUS)) {
            String msg = text(ObjectMap.DESK_STATUS);
            report.step("Status banner: " + msg);
            return msg;
        }
        report.step("No status banner (page may have reloaded without message)");
        return "";
    }
}
