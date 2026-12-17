-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu: Entry  ->  Fund Transaction Entry   (old UI/FundTransactionEntry.aspx)
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first. Needs the "Entry" parent from 05_menu_entry_fund.sql.
-- =====================================================================

-- STEP 0 (read only): the "Entry" parent must exist
--   SELECT M_ID, M_NAME FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Entry';

-- STEP 1: child menu (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Fund Transaction Entry', 'Fund Transaction Entry',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Entry'),
       'fund-transaction-entry', 6, 'Y'
FROM DUAL;

-- STEP 2 (read only): check
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 3: in User Management tick "Fund Transaction Entry" for the users who may post manual transactions.
