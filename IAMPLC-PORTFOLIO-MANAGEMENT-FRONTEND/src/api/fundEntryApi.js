import api from "./api";

// Old UI/FundEntry.aspx + AddFund.aspx  ->  api/fund-entry
// Field names come from FUND columns: f_CD, f_NAME, f_TYPE, iS_F_CLOSE, customer, boid, sL_BUY_COM_PCT, comP_CD

export const getFunds = async () => {
  const response = await api.get("fund-entry");
  return response.data;
};

export const getFundById = async (fCd) => {
  const response = await api.get(`fund-entry/${fCd}`);
  return response.data;
};

export const getFundOptions = async () => {
  const response = await api.get("fund-entry/options");
  return response.data;
};

export const addFund = async (data) => {
  const response = await api.post("fund-entry", data);
  return response.data;
};

export const updateFund = async (fCd, data) => {
  const response = await api.put(`fund-entry/${fCd}`, data);
  return response.data;
};
