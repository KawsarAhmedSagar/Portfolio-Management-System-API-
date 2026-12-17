import api from "./api";

// Old PortfolioFileUpload.aspx  ->  api/file-upload
// date = "YYYY-MM-DD"

export const getFileUploadStatus = async (date) => {
  const response = await api.get(`file-upload/status?date=${date}`);
  return response.data;
};

export const uploadTradeFile = async (date, fileType, file) => {
  const formData = new FormData();
  formData.append("date", date);
  formData.append("fileType", fileType);
  formData.append("file", file);

  const response = await api.post("file-upload", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return response.data;
};
