import api from "./api";
import { toast } from "react-toastify";
import { describeError } from "./userApi";

export const getFunds = async (activeOnly = true) => {
  try {
    const res = await api.get(`masters/funds?activeOnly=${activeOnly}`);
    return res.data;
  } catch (error) {
    toast.error(describeError(error, "Failed to load funds"));
    throw error;
  }
};

export const getCompanies = async ({ sectorCode = "", search = "" } = {}) => {
  try {
    const params = new URLSearchParams();
    if (sectorCode) params.append("sectorCode", sectorCode);
    if (search) params.append("search", search);
    const res = await api.get(`masters/companies?${params.toString()}`);
    return res.data;
  } catch (error) {
    toast.error(describeError(error, "Failed to load companies"));
    throw error;
  }
};

export const getSectors = async () => {
  try {
    const res = await api.get("masters/sectors");
    return res.data;
  } catch (error) {
    toast.error(describeError(error, "Failed to load sectors"));
    throw error;
  }
};
