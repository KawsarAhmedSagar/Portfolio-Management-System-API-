import React, { useCallback, useEffect, useState } from "react";
import {
  Box, Paper, Typography, TextField, MenuItem, Button, Autocomplete, Grid, CircularProgress, Chip,
} from "@mui/material";
import { DataGrid, GridOverlay } from "@mui/x-data-grid";
import SaveIcon from "@mui/icons-material/Save";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { toast } from "react-toastify";
import { describeError } from "../../api/userApi";
import {
  getTransFundDropdown, getTransCompanyDropdown, getFundTransactions, saveFundTransaction,
} from "../../api/fundTransEntryApi";
import ConfirmSaveDialog from "../../components/MarketPrice/ConfirmSaveDialog";

/*
  Fund Transaction Entry  (old UI/FundTransactionEntry.aspx "FUND TRANSACTION ENTRY FORM")
  One manual row into FUND_TRANS_HB. Rules are checked again on the server.
*/

const TRAN_TYPES = [
  { value: "B", label: "Bonus Share" },
  { value: "C", label: "Purchase of Share" },
  { value: "S", label: "Sale of Share" },
  { value: "R", label: "Right Share" },
  { value: "I", label: "IPO Share" },
  { value: "N", label: "Reconciliation of Share" },
];
const EXCHANGES = [
  { value: "A", label: "ALL" },
  { value: "D", label: "DSE" },
  { value: "C", label: "CSE" },
];
const tranLabel = (v) => TRAN_TYPES.find((t) => t.value === v)?.label || v;
const exLabel = (v) => EXCHANGES.find((t) => t.value === v)?.label || v;
const fmtDate = (v) => (v ? dayjs(v).format("DD-MMM-YYYY") : "");
const num = (v, d = 2) =>
  v === null || v === undefined || v === "" ? "" : Number(v).toLocaleString("en-US", { maximumFractionDigits: d });

const emptyAmounts = { nO_SHARE: "", amount: "", amT_AFT_COM: "", vcH_NO: "", recorD_DT: null };

const FundTransactionEntry = () => {
  const [vchDate, setVchDate] = useState(dayjs());
  const [stockEx, setStockEx] = useState("");
  const [tranTp, setTranTp] = useState("");
  const [fund, setFund] = useState("");
  const [company, setCompany] = useState(null);
  const [form, setForm] = useState(emptyAmounts);
  const [aftComTouched, setAftComTouched] = useState(false);

  const [funds, setFunds] = useState([]);
  const [companies, setCompanies] = useState([]);
  const [rows, setRows] = useState([]);
  const [loadingRows, setLoadingRows] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);
  const [saving, setSaving] = useState(false);

  const isBonus = tranTp === "B";
  const dateParam = vchDate ? dayjs(vchDate).format("YYYY-MM-DD") : null;

  // Rate = Amount / No. of Shares (old amountTextBox_TextChanged)
  const shares = Number(form.nO_SHARE);
  const amountNum = Number(form.amount);
  const rate = isBonus ? 0 : shares > 0 && form.amount !== "" && !isNaN(amountNum) ? amountNum / shares : "";

  /* ===========================
     Dropdowns
     =========================== */
  useEffect(() => {
    const load = async () => {
      try {
        const [f, c] = await Promise.all([getTransFundDropdown(), getTransCompanyDropdown()]);
        setFunds(Array.isArray(f) ? f : []);
        setCompanies(Array.isArray(c) ? c : []);
        if (!Array.isArray(f) || f.length === 0) toast.warning("No running fund found (FUND with BO ID and fund not closed).");
        if (!Array.isArray(c) || c.length === 0) toast.warning("No company found in COMP.");
      } catch (error) {
        toast.error(describeError(error, "Failed to load fund / company list"));
      }
    };
    load();
  }, []);

  /* ===========================
     Rows already saved for the date (and fund)
     =========================== */
  const loadRows = useCallback(async () => {
    if (!dateParam) return;
    try {
      setLoadingRows(true);
      const data = await getFundTransactions(dateParam, fund || null);
      setRows(data.map((r, i) => ({ id: i + 1, ...r })));
    } catch (error) {
      setRows([]);
      toast.error(describeError(error, "Failed to load transactions"));
    } finally {
      setLoadingRows(false);
    }
  }, [dateParam, fund]);

  useEffect(() => {
    loadRows();
  }, [loadRows]);

  /* ===========================
     Field changes
     =========================== */
  const handleTranTpChange = (value) => {
    // old transTypeDropDownList_SelectedIndexChanged: clear the amounts
    setTranTp(value);
    setForm(value === "B" ? { ...emptyAmounts, amount: "0", amT_AFT_COM: "0" } : emptyAmounts);
    setAftComTouched(false);
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((p) => {
      const next = { ...p, [name]: value };
      // Amount (Commission) follows Amount until the user changes it
      if (name === "amount" && !aftComTouched) next.amT_AFT_COM = value;
      return next;
    });
    if (name === "amT_AFT_COM") setAftComTouched(true);
  };

  const handleReset = () => {
    setStockEx("");
    setTranTp("");
    setFund("");
    setCompany(null);
    setForm(emptyAmounts);
    setAftComTouched(false);
  };

  /* ===========================
     Validation (old fnCheckInput)
     =========================== */
  const validate = () => {
    if (!vchDate || !dayjs(vchDate).isValid()) return "Please Insert Howla Date.";
    if (!stockEx) return "Please Select Stock Exchange.";
    if (!fund) return "Please Select Fund Name.";
    if (!company) return "Please Select Company Name.";
    if (!tranTp) return "Please Select Transaction Type.";
    if (!/^\d+$/.test(String(form.nO_SHARE)) || Number(form.nO_SHARE) <= 0) return "Please Enter No. of Shares.";
    if (isBonus) {
      if (stockEx !== "A") return "Please Select Stock Exchange as ALL";
      if (!form.recorD_DT || !dayjs(form.recorD_DT).isValid()) return "Please Insert Record Date.";
    } else {
      if (form.amount === "" || isNaN(Number(form.amount))) return "Please Enter Amount.";
      if (form.amT_AFT_COM !== "" && isNaN(Number(form.amT_AFT_COM))) return "Amount (Commission) must be a number.";
    }
    return null;
  };

  const openConfirm = () => {
    const message = validate();
    if (message) {
      toast.error(message);
      return;
    }
    setConfirmOpen(true);
  };

  const handleSave = async () => {
    const data = {
      vcH_DT: dayjs(vchDate).format("YYYY-MM-DD"),
      stocK_EX: stockEx,
      f_CD: Number(fund),
      comP_CD: Number(company.comP_CD),
      traN_TP: tranTp,
      vcH_NO: form.vcH_NO.trim() || null,
      nO_SHARE: Number(form.nO_SHARE),
      amount: isBonus ? 0 : Number(form.amount),
      amT_AFT_COM: isBonus ? 0 : form.amT_AFT_COM === "" ? Number(form.amount) : Number(form.amT_AFT_COM),
      recorD_DT: isBonus ? dayjs(form.recorD_DT).format("YYYY-MM-DD") : null,
    };

    try {
      setSaving(true);
      const result = await saveFundTransaction(data);
      toast.success(result.message || "Saved Successfully");
      // old ClearFields: keep date / exchange / fund / company / type
      setForm(isBonus ? { ...emptyAmounts, amount: "0", amT_AFT_COM: "0" } : emptyAmounts);
      setAftComTouched(false);
      await loadRows();
    } catch (error) {
      toast.error(describeError(error, "Save failed"));
    } finally {
      setSaving(false);
      setConfirmOpen(false);
    }
  };

  const fundName = funds.find((f) => String(f.f_CD) === String(fund))?.f_NAME || "";
  const confirmText = `${tranLabel(tranTp)} — ${fundName} / ${company?.comP_NM || ""}, ${form.nO_SHARE} share(s)` +
    (isBonus ? `, record date ${fmtDate(form.recorD_DT)}` : `, amount ${num(form.amount)}`) +
    ` on ${fmtDate(vchDate)} (${exLabel(stockEx)}). Save?`;

  /* ===========================
     Grid
     =========================== */
  const columns = [
    { field: "f_NAME", headerName: "Fund", flex: 1, minWidth: 180 },
    { field: "comP_NM", headerName: "Company", flex: 1, minWidth: 200 },
    { field: "traN_TP", headerName: "Type", width: 150, valueFormatter: (v) => tranLabel(v) },
    { field: "stocK_EX", headerName: "Exch.", width: 70, valueFormatter: (v) => exLabel(v) },
    { field: "vcH_NO", headerName: "Voucher", width: 100 },
    { field: "nO_SHARE", headerName: "Shares", width: 100, type: "number", valueFormatter: (v) => num(v, 0) },
    { field: "rate", headerName: "Rate", width: 100, type: "number", valueFormatter: (v) => num(v, 4) },
    { field: "amount", headerName: "Amount", width: 130, type: "number", valueFormatter: (v) => num(v) },
    { field: "amT_AFT_COM", headerName: "Amt (Comm.)", width: 130, type: "number", valueFormatter: (v) => num(v) },
    { field: "settlE_DT", headerName: "Settle Date", width: 115, valueFormatter: (v) => fmtDate(v) },
    {
      field: "iS_SETTLED", headerName: "Settled", width: 80,
      renderCell: (p) => (p.value ? <Chip size="small" label={p.value} color={p.value === "Y" ? "success" : "default"} /> : ""),
    },
    {
      field: "iS_CREDIT", headerName: "Credit", width: 80,
      renderCell: (p) => (p.value ? <Chip size="small" label={p.value} color={p.value === "Y" ? "success" : "default"} /> : ""),
    },
    { field: "recorD_DT", headerName: "Record Date", width: 115, valueFormatter: (v) => fmtDate(v) },
    { field: "oP_NAME", headerName: "Entry By", width: 100 },
  ];

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
        <Paper sx={{ maxWidth: 850, mx: "auto", p: 3, mb: 3 }}>
          <Typography variant="h5" align="center" gutterBottom>
            Fund Transaction Entry
          </Typography>

          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid size={{ xs: 12, sm: 6 }}>
              <DatePicker
                label="Howla Date"
                value={vchDate}
                format="DD-MMM-YYYY"
                onChange={(v) => setVchDate(v)}
                slotProps={{ textField: { size: "small", fullWidth: true, required: true } }}
              />
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField select fullWidth size="small" label="Stock Exchange" required value={stockEx}
                onChange={(e) => setStockEx(e.target.value)}>
                {EXCHANGES.map((x) => <MenuItem key={x.value} value={x.value}>{x.label}</MenuItem>)}
              </TextField>
            </Grid>

            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField select fullWidth size="small" label="Trans Type" required value={tranTp}
                onChange={(e) => handleTranTpChange(e.target.value)}>
                {TRAN_TYPES.map((x) => <MenuItem key={x.value} value={x.value}>{x.label}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField fullWidth size="small" label="Voucher No." name="vcH_NO" value={form.vcH_NO} onChange={handleChange}
                inputProps={{ maxLength: 10 }} />
            </Grid>

            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField select fullWidth size="small" label="Fund Name" required value={fund}
                onChange={(e) => setFund(e.target.value)}
                SelectProps={{ MenuProps: { disableScrollLock: true, PaperProps: { style: { maxHeight: 300 } } } }}>
                {funds.map((f) => <MenuItem key={f.f_CD} value={f.f_CD}>{f.f_NAME} ({f.f_CD})</MenuItem>)}
              </TextField>
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <Autocomplete
                size="small"
                options={companies}
                value={company}
                onChange={(e, v) => setCompany(v)}
                getOptionLabel={(o) => `${o.comP_NM} (${o.comP_CD})`}
                isOptionEqualToValue={(o, v) => o.comP_CD === v.comP_CD}
                renderInput={(params) => <TextField {...params} label="Company Name" required />}
              />
            </Grid>

            {isBonus && (
              <Grid size={{ xs: 12, sm: 6 }}>
                <DatePicker
                  label="Record Date"
                  value={form.recorD_DT}
                  format="DD-MMM-YYYY"
                  onChange={(v) => setForm((p) => ({ ...p, recorD_DT: v }))}
                  slotProps={{ textField: { size: "small", fullWidth: true, required: true } }}
                />
              </Grid>
            )}
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField fullWidth size="small" label="No. of Shares" name="nO_SHARE" required value={form.nO_SHARE}
                onChange={handleChange} inputProps={{ inputMode: "numeric" }} />
            </Grid>

            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField fullWidth size="small" label="Amount" name="amount" required={!isBonus} value={form.amount}
                onChange={handleChange} disabled={isBonus} inputProps={{ inputMode: "decimal" }} />
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField fullWidth size="small" label="Rate (Amount / Shares)" value={rate === "" ? "" : rate}
                InputProps={{ readOnly: true }} />
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField fullWidth size="small" label="Amount (Commission)" name="amT_AFT_COM" value={form.amT_AFT_COM}
                onChange={handleChange} disabled={isBonus} inputProps={{ inputMode: "decimal" }} />
            </Grid>
          </Grid>

          {tranTp === "I" && (
            <Typography variant="body2" color="warning.main" sx={{ mt: 2 }}>
              IPO: saving also sets the company's DSE, CSE and average price to this rate.
            </Typography>
          )}
          {stockEx === "A" && (tranTp === "C" || tranTp === "S") && (
            <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
              Exchange ALL: saved as settled on the howla date{tranTp === "S" ? " and credited" : ""}.
            </Typography>
          )}

          <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 2, mt: 3 }}>
            <Button variant="outlined" startIcon={<RestartAltIcon />} onClick={handleReset} disabled={saving}>
              Reset
            </Button>
            <Button variant="contained" color="success" startIcon={<SaveIcon />} onClick={openConfirm} disabled={saving}>
              Save
            </Button>
          </Box>
        </Paper>

        {/* Rows already in FUND_TRANS_HB */}
        <Typography variant="h6" sx={{ mb: 1 }}>
          Transactions on {fmtDate(vchDate)}{fundName ? ` — ${fundName}` : " — all funds"}
        </Typography>
        {loadingRows ? (
          <Box sx={{ textAlign: "center", mt: 4 }}>
            <CircularProgress />
          </Box>
        ) : (
          <Box sx={{ width: "100%", overflowX: "auto" }}>
            <Box sx={{ minWidth: 1100 }}>
              <DataGrid
                autoHeight
                rows={rows}
                columns={columns}
                density="compact"
                disableRowSelectionOnClick
                pageSizeOptions={[10, 25, 50]}
                initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }}
                slots={{
                  noRowsOverlay: () => (
                    <GridOverlay>
                      <Typography sx={{ mt: 1 }}>No data found</Typography>
                    </GridOverlay>
                  ),
                }}
              />
            </Box>
          </Box>
        )}

        <ConfirmSaveDialog
          open={confirmOpen}
          title="Confirm Save"
          text={confirmText}
          saving={saving}
          onCancel={() => setConfirmOpen(false)}
          onConfirm={handleSave}
        />
      </Box>
    </LocalizationProvider>
  );
};

export default FundTransactionEntry;
