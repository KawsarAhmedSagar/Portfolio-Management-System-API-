import Dashboard from "./Dashboard";

// Master Data
import FundListPage from "./masters/FundListPage";
import CompanyListPage from "./masters/CompanyListPage";
import SectorListPage from "./masters/SectorListPage";

// Entry
import FundEntryList from "./entry/FundEntryList";
import FundEntryForm from "./entry/FundEntryForm";
import FundTransactionEntry from "./entry/FundTransactionEntry";
import AllCompInfo from "./entry/AllCompInfo";
import BookCloserEntry from "./entry/BookCloserEntry";

// Daily Process
import PortfolioFileUpload from "./dailyProcess/PortfolioFileUpload";
import PortfolioMPUpdate from "./dailyProcess/PortfolioMPUpdate";

// Map menuLink (UNIT.MENU.M_URL) to the React page - same as Fixed Income Receivable.
// Key = "/" + M_URL. A menu whose M_URL is not listed here opens the "Coming soon" page.
const menuPages = {
  "/dashboard": Dashboard,

  // Master Data
  "/fund-list": FundListPage,
  "/company-info": CompanyListPage,
  "/sector-list": SectorListPage,

  // Entry
  "/fund-entry": FundEntryList,
  "/fund-entry/new": FundEntryForm,
  "/fund-entry/edit/:fCd": FundEntryForm,
  "/fund-transaction-entry": FundTransactionEntry,
  "/all-comp-info": AllCompInfo,
  "/book-closer-entry": BookCloserEntry,

  // Daily Process
  "/portfolio-file-upload": PortfolioFileUpload,
  "/market-price-update": PortfolioMPUpdate,
};

export default menuPages;
