package com.shelfwise.selenium.config;

import java.io.InputStream;
import java.util.Properties;

// loads config.properties + -DbaseUrl override
public final class Config {

    private static final Properties PROPS = new Properties();

    static {
        try (InputStream in = Config.class.getClassLoader().getResourceAsStream("config.properties")) {
            if (in == null) {
                throw new IllegalStateException("config.properties not found on classpath");
            }
            PROPS.load(in);
        } catch (Exception e) {
            throw new ExceptionInInitializerError(e);
        }
    }

    private Config() {
    }

    public static String baseUrl() {
        String fromCmd = System.getProperty("baseUrl");
        if (fromCmd != null && !fromCmd.isBlank() && !fromCmd.equals("${baseUrl}")) {
            return trimSlash(fromCmd);
        }
        return trimSlash(PROPS.getProperty("baseUrl", "http://localhost:5082"));
    }

    public static String librarianEmail() {
        return PROPS.getProperty("librarian.email");
    }

    public static String librarianPassword() {
        return PROPS.getProperty("librarian.password");
    }

    public static String memberEmail() {
        return PROPS.getProperty("member.email");
    }

    public static String memberPassword() {
        return PROPS.getProperty("member.password");
    }

    public static boolean headless() {
        return Boolean.parseBoolean(PROPS.getProperty("headless", "false"));
    }

    public static int explicitWaitSeconds() {
        return Integer.parseInt(PROPS.getProperty("explicitWaitSeconds", "12"));
    }

    // reports/ at repo root (sibling of Shelfwise.Selenium)
    public static java.nio.file.Path reportsDir() {
        java.nio.file.Path seleniumRoot = java.nio.file.Paths.get(System.getProperty("user.dir"));
        java.nio.file.Path repoRoot = seleniumRoot.getFileName().toString().equals("Shelfwise.Selenium")
                ? seleniumRoot.getParent()
                : seleniumRoot;
        return repoRoot.resolve("reports");
    }

    private static String trimSlash(String url) {
        if (url.endsWith("/")) {
            return url.substring(0, url.length() - 1);
        }
        return url;
    }
}
