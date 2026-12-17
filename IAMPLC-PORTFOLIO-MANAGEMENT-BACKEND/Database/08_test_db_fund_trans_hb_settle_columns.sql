-- =====================================================================
-- Make the TEST database's INVEST.FUND_TRANS_HB match LIVE
-- (LIVE has these three columns, the test copy does not).
--
-- Written for YOU to review and run. Claude does not run this.
-- Run ONLY on the TEST database. Do NOT run on LIVE (it already has them).
-- Types copied from LIVE: SETTLE_DT DATE, IS_SETTLED CHAR(1), IS_CREDIT CHAR(1), all nullable.
-- =====================================================================

-- STEP 0 (read only): make sure you are on the TEST database and the columns are missing
--   SELECT SYS_CONTEXT('USERENV','DB_NAME') AS DB_NAME, SYS_CONTEXT('USERENV','SERVER_HOST') AS HOST FROM DUAL;
--   SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS
--   WHERE OWNER = 'INVEST' AND TABLE_NAME = 'FUND_TRANS_HB'
--     AND COLUMN_NAME IN ('SETTLE_DT','IS_SETTLED','IS_CREDIT');   -- expect no rows

-- STEP 1: add the columns (nullable, existing rows stay as they are)
ALTER TABLE INVEST.FUND_TRANS_HB ADD (
    SETTLE_DT  DATE,
    IS_SETTLED CHAR(1),
    IS_CREDIT  CHAR(1)
);

-- STEP 2 (read only): check - expect 3 rows
SELECT COLUMN_NAME, DATA_TYPE, DATA_LENGTH, NULLABLE
FROM ALL_TAB_COLUMNS
WHERE OWNER = 'INVEST' AND TABLE_NAME = 'FUND_TRANS_HB'
  AND COLUMN_NAME IN ('SETTLE_DT','IS_SETTLED','IS_CREDIT');

-- After this, restart the backend (it checks for these columns once at start).
