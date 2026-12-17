-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu group: Daily Process  ->  Portfolio File Upload, Market Price Update
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first. Same pattern as 02_menu_master_data.sql.
-- =====================================================================

-- STEP 0 (read only): what already exists for project 6
--   SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID FROM UNIT.MENU WHERE PROJECT_ID = 6 ORDER BY M_ID;
-- If "Daily Process" already exists for project 6, skip STEP 1.

-- STEP 1: parent menu
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT NVL(MAX(M_ID), 0) + 1, 'Daily Process', 'Daily Process', 0, NULL, 6, 'Y'
FROM UNIT.MENU;

-- STEP 2: child menus (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Portfolio File Upload', 'Portfolio File Upload',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Daily Process'),
       'portfolio-file-upload', 6, 'Y'
FROM DUAL;

INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Market Price Update', 'Market Price Update',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Daily Process'),
       'market-price-update', 6, 'Y'
FROM DUAL;

-- STEP 3 (read only): check the result
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 4: give the menus to users in User Management
--   (user -> project "Portfolio Management System" -> Menu management -> tick the menus)
