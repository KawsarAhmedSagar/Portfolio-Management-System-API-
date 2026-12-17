-- =====================================================================
-- Portfolio Management System (PROJECT_ID = 6)
-- Menu: Entry  ->  Book Closer Entry   (old UI/BookCloserEntry.aspx)
--
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first. Needs the "Entry" parent from 05_menu_entry_fund.sql.
-- =====================================================================

-- STEP 0 (read only): BOOK_CL columns the page uses
--   SELECT COLUMN_NAME, DATA_TYPE, DATA_LENGTH, NULLABLE FROM ALL_TAB_COLUMNS
--   WHERE OWNER = 'INVEST' AND TABLE_NAME = 'BOOK_CL' ORDER BY COLUMN_ID;

-- STEP 1: child menu (M_URL must match src/pages/menuPages.js without the leading "/")
INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
SELECT (SELECT NVL(MAX(M_ID), 0) + 1 FROM UNIT.MENU),
       'Book Closer Entry', 'Book Closer Entry',
       (SELECT M_ID FROM UNIT.MENU WHERE PROJECT_ID = 6 AND M_PARENT_ID = 0 AND M_NAME = 'Entry'),
       'book-closer-entry', 6, 'Y'
FROM DUAL;

-- STEP 2 (read only): check
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID
FROM UNIT.MENU
WHERE PROJECT_ID = 6
ORDER BY M_PARENT_ID, M_ID;

COMMIT;

-- STEP 3: in User Management tick "Book Closer Entry" for the users.
