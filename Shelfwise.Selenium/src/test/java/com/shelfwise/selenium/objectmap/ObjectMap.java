package com.shelfwise.selenium.objectmap;

import org.openqa.selenium.By;

/**
 * Central locator map for Shelfwise UI.
 * Prefer id/CSS when stable; XPath when we match visible text.
 */
public final class ObjectMap {

    private ObjectMap() {
    }

    // ----- nav / chrome -----
    public static final By BRAND_LINK = By.cssSelector("a.brand-link");
    public static final By NAV_SIGN_IN = By.xpath("//a[contains(@class,'btn') and normalize-space()='Sign in']");
    public static final By NAV_SIGN_UP = By.xpath("//a[contains(@class,'btn') and normalize-space()='Sign up']");
    public static final By NAV_SIGN_OUT = By.xpath("//button[normalize-space()='Sign out']");
    public static final By NAV_DASHBOARD = By.xpath("//a[normalize-space()='Dashboard']");
    public static final By NAV_CATALOG = By.xpath("//a[normalize-space()='Catalog']");
    public static final By NAV_MY_LOANS = By.xpath("//a[normalize-space()='My loans']");
    public static final By NAV_MEMBERS = By.xpath("//a[normalize-space()='Members']");
    public static final By NAV_LOAN_DESK = By.xpath("//a[normalize-space()='Loan desk']");
    public static final By NAV_OVERDUE = By.xpath("//a[normalize-space()='Overdue']");
    public static final By NAV_REPORTS = By.xpath("//a[normalize-space()='Reports']");
    public static final By ROLE_CHIP = By.cssSelector("span.role-chip");
    public static final By NAV_USER = By.cssSelector("span.nav-user");

    // ----- home (guest) -----
    public static final By HERO_SIGN_IN = By.cssSelector("a.btn-hero");
    public static final By HERO_CREATE_ACCOUNT = By.xpath("//a[contains(@class,'btn-hero-ghost') or normalize-space()='Create account']");
    public static final By PAGE_TITLE = By.cssSelector("h1.page-title, h1.brand-hero");

    // ----- login (ASP.NET turns Input.Email into id Input_Email) -----
    public static final By LOGIN_EMAIL = By.cssSelector("input#Input_Email");
    public static final By LOGIN_PASSWORD = By.cssSelector("input#Input_Password");
    public static final By LOGIN_SUBMIT = By.cssSelector("form button[type='submit']");
    public static final By LOGIN_VALIDATION = By.cssSelector(".validation-summary-errors, .text-danger");
    public static final By LOGIN_CREATE_LINK = By.xpath("//a[contains(.,'Create a member account')]");

    // ----- register -----
    public static final By REGISTER_NAME = By.cssSelector("input#Input_Name");
    public static final By REGISTER_EMAIL = By.cssSelector("input#Input_Email");
    public static final By REGISTER_PASSWORD = By.cssSelector("input#Input_Password");
    public static final By REGISTER_CONFIRM = By.cssSelector("input#Input_ConfirmPassword");
    public static final By REGISTER_SUBMIT = By.cssSelector("form button[type='submit']");

    // ----- dashboard -----                
    public static final By DASHBOARD_TITLE = By.cssSelector("h1.page-title");
    public static final By STAT_CARDS = By.cssSelector("div.stat");

    // ----- catalog -----
    public static final By CATALOG_SEARCH = By.cssSelector("input#Search, input[name='Search']");
    public static final By CATALOG_SEARCH_BTN = By.xpath("//form[contains(@class,'toolbar')]//button[@type='submit']");
    public static final By CATALOG_CLEAR = By.xpath("//a[normalize-space()='Clear']");
    public static final By CATALOG_TABLE = By.cssSelector("table.data-table");
    public static final By CATALOG_ROWS = By.cssSelector("table.data-table tbody tr");
    public static final By CATALOG_ADD_BOOK = By.xpath("//a[normalize-space()='Add book']");

    // ----- my loans -----
    public static final By LOANS_TABLE = By.cssSelector("table.data-table");
    public static final By LOANS_EMPTY = By.cssSelector("div.empty-state");

    // ----- loan desk -----
    public static final By DESK_BOOK_SELECT = By.cssSelector("select#SelectedBookId");
    public static final By DESK_MEMBER_SELECT = By.cssSelector("select#SelectedMemberId");
    public static final By DESK_CHECKOUT_BTN = By.xpath("//form[.//select[@id='SelectedBookId']]//button[@type='submit']");
    public static final By DESK_STATUS = By.cssSelector("div.status-banner");
    public static final By DESK_OPEN_LOANS = By.cssSelector("table.data-table tbody tr");
    public static final By DESK_FIRST_RETURN = By.xpath("(//table[contains(@class,'data-table')]//button[normalize-space()='Return'])[1]");

    // ----- reports -----
    public static final By REPORTS_TITLE = By.xpath("//h1[contains(@class,'page-title') and contains(.,'Reports')]");
    public static final By REPORT_PANELS = By.cssSelector("div.panel");
}
