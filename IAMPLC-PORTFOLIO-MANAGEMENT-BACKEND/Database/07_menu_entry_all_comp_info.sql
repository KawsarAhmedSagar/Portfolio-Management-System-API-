-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu: Entry  ->  Company Information   (old UI/AllCompInfo.aspx)
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first. Needs the "Entry" parent from 05_menu_entry_fund.sql.
-- =====================================================================

-- STEP 1: child menu (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Company Information', 'Company Information',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Entry'),
       'all-comp-info', 6, 'Y'
FROM DUAL;

-- STEP 2 (read only): check
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 3: in User Management tick "Company Information" for the users.
