import api from "./api";

// Old UI/AllCompInfo.aspx  ->  api/all-comp-info
export const getAllCompInfo = async () => {
  const response = await api.get("all-comp-info");
  return response.data;
};
