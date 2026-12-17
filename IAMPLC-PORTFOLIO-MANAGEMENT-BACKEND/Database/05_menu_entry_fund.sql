-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu: Entry  ->  Fund Entry   (old UI/FundEntry.aspx)
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first. Same pattern as 02 / 03.
-- =====================================================================

-- STEP 0 (read only): what already exists for project 6
--   SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID FROM UNIT.MENU WHERE PROJECT_ID = 6 ORDER BY M_ID;
-- If "Entry" already exists for project 6, skip STEP 1.

-- STEP 1: parent menu "Entry"
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT NVL(MAX(M_ID), 0) + 1, 'Entry', 'Entry', 0, NULL, 6, 'Y'
FROM UNIT.MENU;

-- STEP 2: child menu "Fund Entry" (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Fund Entry', 'Fund Entry',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Entry'),
       'fund-entry', 6, 'Y'
FROM DUAL;

-- STEP 3 (read only): check the result
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 4: in User Management tick "Fund Entry" for the users who may add/update funds.
