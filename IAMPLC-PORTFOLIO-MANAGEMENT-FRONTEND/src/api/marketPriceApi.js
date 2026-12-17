import api from "./api";

// Old PortfolioMPUpdate.aspx  ->  api/market-price
// date = "YYYY-MM-DD"

export const getMarketPriceStatus = async (date) => {
  const response = await api.get(`market-price/status?date=${date}`);
  return response.data;
};

export const getDsePrice = async (date) => {
  const response = await api.get(`market-price/dse?date=${date}`);
  return response.data;
};

export const saveDsePrice = async (date) => {
  const response = await api.post("market-price/dse/save", { mP_DATE: date });
  return response.data;
};

export const getCsePrice = async (date) => {
  const response = await api.get(`market-price/cse?date=${date}`);
  return response.data;
};

export const saveCsePrice = async (date) => {
  const response = await api.post("market-price/cse/save", { mP_DATE: date });
  return response.data;
};

export const saveAveragePrice = async (date) => {
  const response = await api.post("market-price/average", { mP_DATE: date });
  return response.data;
};
