-- READ ONLY. Why a user does / does not see menus in the Portfolio app (project 6).
-- Replace 'share' with the login user id.

-- 1. Project access (must return a row with VALID empty)
SELECT USER_ID, PROJECT_ID, VALID FROM UNIT.USER_PROJECT
WHERE TRIM(USER_ID) = 'share' AND PROJECT_ID = 6;

-- 2. Menus defined for project 6 (parents have M_PARENT_ID = 0)
SELECT M_ID, M_NAME, M_PARENT_ID, M_URL, VALID FROM UNIT.MENU
WHERE PROJECT_ID = 6 ORDER BY M_PARENT_ID, M_ID;

-- 3. Menus given to the user (VALID empty = active)
SELECT UM.M_ID, M.M_NAME, M.M_URL, UM.VALID
FROM UNIT.USER_MENU UM JOIN UNIT.MENU M ON M.M_ID = UM.M_ID
WHERE UM.USER_ID = 'share' AND M.PROJECT_ID = 6
ORDER BY UM.M_ID;
