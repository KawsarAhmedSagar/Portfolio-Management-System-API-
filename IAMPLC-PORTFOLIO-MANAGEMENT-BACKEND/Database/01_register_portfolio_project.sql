-- =====================================================================
-- Portfolio Management System - one-time setup in schema UNIT
-- Written for YOU to review and run. Claude does not run this.
-- Run on a TEST database first.
-- =====================================================================

-- STEP 0: check the table structures first (column names / NOT NULL columns
--         may differ from what the code shows; adjust the INSERTs if needed)
--   DESC UNIT.PROJECTS;
--   DESC UNIT.MENU;
--   SELECT MAX(ID) FROM UNIT.PROJECTS;
--   SELECT MAX(M_ID) FROM UNIT.MENU;

-- STEP 1: register the new application in PROJECTS
--   Replace :NEW_PROJECT_ID with MAX(ID)+1 from the query above
--   (User Management uses 15 for itself, so pick a free number).
INSERT INTO UNIT.PROJECTS (ID, NAME, URL, VALID, PROJECT_DESC, DEVELOPED_BY, START_DT)
VALUES (:NEW_PROJECT_ID,
        'Portfolio Management System',
        'http://172.16.188.5:<FRONTEND_PORT>/',
        'Y',
        'Portfolio management (API + React) - replaces amclinvanalysisandpfms',
        'IAMPLC Software Department',
        SYSDATE);

-- STEP 2 (optional for now): menus will be added module by module later.
--   Parent menus have M_PARENT_ID = 0; child menus point to a parent and
--   their M_URL must match a path in the frontend file src/pages/menuPages.js.
--   Example (adjust M_ID values and any extra NOT NULL columns):
-- INSERT INTO UNIT.MENU (M_ID, M_NAME, M_CAPTION, M_PARENT_ID, M_URL, PROJECT_ID, VALID)
-- VALUES (:PARENT_ID, 'Daily Process', 'Daily Process', 0, NULL, :NEW_PROJECT_ID, 'Y');

COMMIT;

-- STEP 3: give users access - use the User Management System screens
--   (Project access -> add Portfolio Management System, then Menu management).
--   No SQL is needed for that.

-- STEP 4: put :NEW_PROJECT_ID into
--   backend  appsettings.json        -> "App": { "ProjectId": ... }
--   frontend src/config.js           -> PROJECT_ID
