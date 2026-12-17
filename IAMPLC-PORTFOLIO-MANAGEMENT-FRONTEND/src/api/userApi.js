import api from "./api";
import { toast } from "react-toastify";
import CONFIG from "../config";

const projectId = CONFIG.PROJECT_ID;

/**
 * Login API
 * @returns {Promise<{ token: string, userId: string, userName: string, passwordUpToDate: boolean }>}
 */
export const loginUser = async (userID, password) => {
  try {
    const response = await api.post("auth/login", {
      userId: userID,
      password: password,
      projectId: projectId,
    });
    return response.data;
  } catch (error) {
    console.error(error);
    toast.error(describeError(error, "Login failed"), { autoClose: 8000 });
    throw error;
  }
};

/**
 * Turns an axios error into a clear message, so the cause is visible on screen.
 */
export const describeError = (error, fallback) => {
  // Backend answered with our own message, e.g. "Invalid credentials"
  if (error.response?.data?.error) return error.response.data.error;

  // Backend answered, but with no message (e.g. 404, 405, 500)
  if (error.response) {
    return `${fallback}: server returned HTTP ${error.response.status} (${api.defaults.baseURL})`;
  }

  // No answer at all: backend not running, wrong address, or blocked by CORS
  return `${fallback}: cannot reach the backend at ${api.defaults.baseURL}. ` +
         `Check that "dotnet watch run" is running and this page's address is allowed in Program.cs.`;
};

export const logoutUser = async (userId) => {
  const response = await api.post("auth/logout", { userId, projectId });
  return response.data;
};

export const updatePassword = async ({ userId, oldPassword, newPassword }) => {
  try {
    const response = await api.post("users/update-password", {
      userId,
      oldPassword,
      newPassword,
    });
    toast.success("Password updated successfully.");
    return response.data;
  } catch (error) {
    console.error(error);
    toast.error(error.response?.data?.error || "Password update failed");
    throw error;
  }
};

export const getUserMenus = async (userId, projectId) => {
  try {
    const res = await api.get(`users/menus?userId=${encodeURIComponent(userId)}&projectId=${projectId}`);
    return res.data;
  } catch (err) {
    console.error(err);
    toast.error(err.response?.data?.error || "Failed to load menu");
    throw err;
  }
};

export const getProjectDetails = async (projectId) => {
  try {
    const res = await api.get(`users/project?projectId=${projectId}`);
    return res.data;
  } catch (error) {
    console.error(error);
    toast.error("Failed to load project info");
    throw error;
  }
};

export const getUserImage = async (userId) => {
  const response = await api.get(`users/image/${encodeURIComponent(userId)}.jpg`, {
    responseType: "blob",
  });
  return response.data;
};
