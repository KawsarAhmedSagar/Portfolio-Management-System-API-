-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu group: Master Data  ->  Fund List, Company Information, Sector List
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first.
-- =====================================================================

-- STEP 0 (read only): check the MENU table and what already exists
--   DESC UNIT.MENU;
--   SELECT NVL(MAX(M_ID), 0) FROM UNIT.MENU;
--   SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID FROM UNIT.MENU WHERE PROJECT_ID = 6 ORDER BY M_ID;
-- If DESC shows other NOT NULL columns, add them to the INSERTs below.
-- If "Master Data" already exists for project 6, skip STEP 1.

-- STEP 1: parent menu
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT NVL(MAX(M_ID), 0) + 1, 'Master Data', 'Master Data', 0, NULL, 6, 'Y'
FROM UNIT.MENU;

-- STEP 2: child menus (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Fund List', 'Fund List',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Master Data'),
       'fund-list', 6, 'Y'
FROM DUAL;

INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Company Information', 'Company Information',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Master Data'),
       'company-info', 6, 'Y'
FROM DUAL;

INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Sector List', 'Sector List',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Master Data'),
       'sector-list', 6, 'Y'
FROM DUAL;

-- STEP 3 (read only): check the result - 1 parent + 3 children
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 4: give the menus to users in User Management
--   (user -> project "Portfolio Management System" -> Menu management -> tick the 3 menus)
