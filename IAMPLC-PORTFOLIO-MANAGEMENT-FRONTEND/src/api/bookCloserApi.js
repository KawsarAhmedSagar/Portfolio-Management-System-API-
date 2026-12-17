import api from "./api";

// Old UI/BookCloserEntry.aspx  ->  api/book-closer
// Fields = BOOK_CL columns: comP_CD, fy, recorD_DT, booK_TO, agm, bonus, cash, right, righT_APPR_DT,
//                           remarks, posted, pdate, divI_RECEIVAABLE

export const getBookCloserCompanies = async () => {
  const response = await api.get("book-closer/company-dropdown");
  return response.data;
};

// latest row for company + financial year, or null
export const searchBookCloser = async (compCd, fy) => {
  const response = await api.get(`book-closer/search?compCd=${compCd}&fy=${encodeURIComponent(fy)}`);
  return response.data || null;
};

export const getBookClosersByCompany = async (compCd) => {
  const response = await api.get(`book-closer?compCd=${compCd}`);
  return response.data;
};

export const addBookCloser = async (data) => {
  const response = await api.post("book-closer", data);
  return response.data;
};

export const updateBookCloser = async (data) => {
  const response = await api.put("book-closer", data);
  return response.data;
};
