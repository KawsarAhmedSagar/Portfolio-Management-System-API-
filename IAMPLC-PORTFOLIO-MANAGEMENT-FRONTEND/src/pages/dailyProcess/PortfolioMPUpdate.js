import React, { useCallback, useEffect, useState } from "react";
import { Box, Typography, Paper, Button, Chip, CircularProgress } from "@mui/material";
import CalculateIcon from "@mui/icons-material/Calculate";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { toast } from "react-toastify";
import {
  getMarketPriceStatus, getDsePrice, saveDsePrice, getCsePrice, saveCsePrice, saveAveragePrice,
} from "../../api/marketPriceApi";
import ExchangePriceSection from "../../components/MarketPrice/ExchangePriceSection";
import StatusChip from "../../components/MarketPrice/StatusChip";
import SkippedRecordsModal from "../../components/MarketPrice/SkippedRecordsModal";
import ConfirmSaveDialog from "../../components/MarketPrice/ConfirmSaveDialog";

/*
  Market Price Update  (old UI/PortfolioMPUpdate.aspx)
  1. Show / Save DSE price  -> COMP.RT_UPD_DT, AVG_RT, DSE_HIGH/LOW/OPEN
  2. Show / Save CSE price  -> COMP.CSE_DT, CSE_RT
  3. Calculate average      -> COMP.ADC_RT + day's rows in MARKET_PRICE
*/

const priceCol = (field, headerName) => ({
  field, headerName, width: 110, type: "number", align: "right", headerAlign: "right",
});

const flagCol = {
  field: "flag",
  headerName: "Flag",
  width: 90,
  renderCell: (p) => (p.value === "D" ? <Chip size="small" color="error" label="Delisted" /> : p.value),
};

const dseColumns = [
  { field: "sl", headerName: "SL", width: 60 },
  { field: "tradE_CODE", headerName: "Trading Code", width: 140 },
  { field: "comP_CD", headerName: "Company Code", width: 120 },
  { field: "comP_NM", headerName: "Company Name", flex: 1, minWidth: 220 },
  flagCol,
  priceCol("open", "Open Price"),
  priceCol("high", "High Price"),
  priceCol("low", "Low Price"),
  priceCol("close", "Close Price"),
];

const cseColumns = [
  { field: "sl", headerName: "SL", width: 60 },
  { field: "tradE_CODE", headerName: "Trading Code", width: 140 },
  { field: "comP_CD", headerName: "Company Code", width: 120 },
  { field: "comP_NM", headerName: "Company Name", flex: 1, minWidth: 220 },
  { field: "filE_COMP_NAME", headerName: "Name in File", flex: 1, minWidth: 200 },
  flagCol,
  priceCol("close", "Close Price"),
];

const errorText = (error, fallback) => error?.response?.data?.error || fallback;

const PortfolioMPUpdate = () => {
  const [mpDate, setMpDate] = useState(dayjs());
  const [status, setStatus] = useState(null);
  const [dseData, setDseData] = useState(null);
  const [cseData, setCseData] = useState(null);
  const [loading, setLoading] = useState({ dse: false, cse: false });
  const [skipped, setSkipped] = useState({ open: false, rows: [], title: "" });
  const [confirm, setConfirm] = useState({ open: false, type: "" });
  const [saving, setSaving] = useState(false);

  const dateParam = mpDate ? dayjs(mpDate).format("YYYY-MM-DD") : null;
  const dateText = mpDate ? dayjs(mpDate).format("DD-MMM-YYYY") : "";

  /* ===========================
     Status for the date
     =========================== */
  const loadStatus = useCallback(async () => {
    if (!dateParam) return;
    try {
      setStatus(await getMarketPriceStatus(dateParam));
    } catch (error) {
      setStatus(null);
      toast.error(errorText(error, "Failed to load status"));
    }
  }, [dateParam]);

  useEffect(() => {
    // new date -> clear grids, reload status (old marketPriceDateTextBox_TextChanged)
    setDseData(null);
    setCseData(null);
    loadStatus();
  }, [loadStatus]);

  /* ===========================
     Show DSE / CSE
     =========================== */
  const handleShow = async (type) => {
    if (!dateParam) {
      toast.error("Please select market price date");
      return;
    }
    const read = type === "dse" ? getDsePrice : getCsePrice;
    const setData = type === "dse" ? setDseData : setCseData;

    try {
      setLoading((p) => ({ ...p, [type]: true }));
      setData(null);
      const data = await read(dateParam);
      if (!data.filE_EXISTS) {
        toast.error(`File not found: ${data.filE_NAME}. Upload it in Portfolio File Upload first.`);
        return;
      }
      if (data.rows.length === 0) {
        toast.warning(`No ${type.toUpperCase()} price found on that date`);
      }
      setData(data);
    } catch (error) {
      toast.error(errorText(error, "File read failed"));
    } finally {
      setLoading((p) => ({ ...p, [type]: false }));
    }
  };

  /* ===========================
     Save (after confirm)
     =========================== */
  const confirmText = {
    dse: `Save DSE price of ${dseData?.rows.length ?? 0} companies for ${dateText}?`,
    cse: `Save CSE price of ${cseData?.rows.length ?? 0} companies for ${dateText}?`,
    avg: `Calculate the average market price for ${dateText} and save the day's prices into MARKET_PRICE? This can be done only once for a date.`,
  };

  const handleConfirmSave = async () => {
    const type = confirm.type;
    const save = { dse: saveDsePrice, cse: saveCsePrice, avg: saveAveragePrice }[type];

    try {
      setSaving(true);
      const result = await save(dateParam);
      toast.success(result.message || "Saved successfully");
      if (type === "dse") setDseData(null);
      if (type === "cse") setCseData(null);
      await loadStatus();
    } catch (error) {
      toast.error(errorText(error, "Save failed"));
    } finally {
      setSaving(false);
      setConfirm({ open: false, type: "" });
    }
  };

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
        <Typography variant="h5" align="center" gutterBottom>
          Market Price Update
        </Typography>

        {/* Date */}
        <Box sx={{ display: "flex", justifyContent: "center", alignItems: "center", gap: 2, mb: 3 }}>
          <DatePicker
            label="Market Price Date"
            value={mpDate}
            format="DD-MMM-YYYY"
            onChange={(v) => setMpDate(v)}
            slotProps={{ textField: { size: "small", sx: { minWidth: 200 } } }}
          />
        </Box>

        {/* 1. DSE */}
        <ExchangePriceSection
          title="DSE Price"
          saved={!!status?.dsE_SAVED}
          compUpdated={status?.dsE_COMP_UPDATED || 0}
          fileExists={!!status?.dsE_FILE_EXISTS}
          data={dseData}
          columns={dseColumns}
          loading={loading.dse}
          onShow={() => handleShow("dse")}
          onSave={() => setConfirm({ open: true, type: "dse" })}
          onShowSkipped={() => setSkipped({ open: true, rows: dseData.skipped, title: "Skipped DSE Records" })}
        />

        {/* 2. CSE */}
        <ExchangePriceSection
          title="CSE Price"
          saved={!!status?.csE_SAVED}
          compUpdated={status?.csE_COMP_UPDATED || 0}
          fileExists={!!status?.csE_FILE_EXISTS}
          data={cseData}
          columns={cseColumns}
          loading={loading.cse}
          onShow={() => handleShow("cse")}
          onSave={() => setConfirm({ open: true, type: "cse" })}
          onShowSkipped={() => setSkipped({ open: true, rows: cseData.skipped, title: "Skipped CSE Records" })}
        />

        {/* 3. Average */}
        <Paper sx={{ p: 2 }}>
          <Box
            sx={{
              display: "flex",
              flexDirection: { xs: "column", md: "row" },
              alignItems: { xs: "stretch", md: "center" },
              justifyContent: "space-between",
              gap: 2,
            }}
          >
            <Box sx={{ display: "flex", alignItems: "center", gap: 1, flexWrap: "wrap" }}>
              <Typography variant="h6" sx={{ mr: 1 }}>
                Average Market Price
              </Typography>
              <StatusChip
                done={!!status?.avG_SAVED}
                doneText="Price already averaged on that date"
                todoText="Price should be averaged on that date"
              />
            </Box>
            <Button
              variant="contained"
              color="success"
              onClick={() => setConfirm({ open: true, type: "avg" })}
              disabled={!dateParam || !!status?.avG_SAVED}
              startIcon={<CalculateIcon />}
              sx={{ height: 40, px: 3 }}
            >
              Calculate Average Market Price
            </Button>
          </Box>
          <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
            Average = (DSE close + CSE close) / 2, or the one that exists. Save DSE and CSE price first.
          </Typography>
        </Paper>

        {!status && dateParam && (
          <Box sx={{ textAlign: "center", mt: 4 }}>
            <CircularProgress size={24} />
          </Box>
        )}

        <ConfirmSaveDialog
          open={confirm.open}
          title="Confirm Save"
          text={confirmText[confirm.type] || ""}
          saving={saving}
          onCancel={() => setConfirm({ open: false, type: "" })}
          onConfirm={handleConfirmSave}
        />

        <SkippedRecordsModal
          open={skipped.open}
          rows={skipped.rows}
          title={skipped.title}
          onClose={() => setSkipped({ open: false, rows: [], title: "" })}
        />
      </Box>
    </LocalizationProvider>
  );
};

export default PortfolioMPUpdate;
