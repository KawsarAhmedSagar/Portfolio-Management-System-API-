import api from "./api";

// Old UI/FundTransactionEntry.aspx  ->  api/fund-transaction-entry
// Fields = FUND_TRANS_HB columns: vcH_DT, stocK_EX, f_CD, comP_CD, traN_TP, vcH_NO, nO_SHARE, amount, amT_AFT_COM, recorD_DT

export const getTransFundDropdown = async () => {
  const response = await api.get("fund-transaction-entry/fund-dropdown");
  return response.data;
};

export const getTransCompanyDropdown = async () => {
  const response = await api.get("fund-transaction-entry/company-dropdown");
  return response.data;
};

// date = "YYYY-MM-DD", fCd optional
export const getFundTransactions = async (date, fCd) => {
  const fund = fCd ? `&fCd=${fCd}` : "";
  const response = await api.get(`fund-transaction-entry?date=${date}${fund}`);
  return response.data;
};

export const saveFundTransaction = async (data) => {
  const response = await api.post("fund-transaction-entry", data);
  return response.data;
};
