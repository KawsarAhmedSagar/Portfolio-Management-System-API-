import React, { useCallback, useEffect, useState } from "react";
import {
  Box, Paper, Typography, TextField, MenuItem, Button, Autocomplete, Grid, CircularProgress, Chip,
} from "@mui/material";
import { DataGrid, GridOverlay } from "@mui/x-data-grid";
import SearchIcon from "@mui/icons-material/Search";
import SaveIcon from "@mui/icons-material/Save";
import EditIcon from "@mui/icons-material/Edit";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { toast } from "react-toastify";
import {
  getBookCloserCompanies, searchBookCloser, getBookClosersByCompany, addBookCloser, updateBookCloser,
} from "../../api/bookCloserApi";
import { describeError } from "../../api/userApi";

/*
  Book Closer Entry  (old UI/BookCloserEntry.aspx "Book Closer Entry Form") on INVEST.BOOK_CL
  Company + Financial Year -> Search: found = Update, not found = Save (new)
*/

const emptyFields = {
  recorD_DT: null,
  booK_TO: null,
  agm: null,
  bonus: "",
  cash: "",
  right: "",
  righT_APPR_DT: null,
  remarks: "",
  posted: "",
  pdate: null,
  divI_RECEIVAABLE: "",
};

const toDay = (v) => (v ? dayjs(v) : null);
const fmtDate = (v) => (v ? dayjs(v).format("DD-MMM-YYYY") : "");
const sendDate = (v) => (v && dayjs(v).isValid() ? dayjs(v).format("YYYY-MM-DD") : null);
const sendNum = (v) => (v === "" || v === null || v === undefined ? null : Number(v));

const YesNo = ({ label, name, value, onChange }) => {
  const options = ["Y", "N"];
  if (value && !options.includes(value)) options.push(value); // keep an existing other value
  return (
    <TextField select fullWidth size="small" label={label} name={name} value={value} onChange={onChange}>
      <MenuItem value="">(empty)</MenuItem>
      {options.map((o) => (
        <MenuItem key={o} value={o}>{o === "Y" ? "Yes (Y)" : o === "N" ? "No (N)" : o}</MenuItem>
      ))}
    </TextField>
  );
};

const BookCloserEntry = () => {
  const [companies, setCompanies] = useState([]);
  const [company, setCompany] = useState(null);
  const [fy, setFy] = useState("");
  const [fields, setFields] = useState(emptyFields);
  const [mode, setMode] = useState(""); // "" = not searched, "new", "update"
  const [searching, setSearching] = useState(false);
  const [saving, setSaving] = useState(false);
  const [history, setHistory] = useState([]);
  const [loadingHistory, setLoadingHistory] = useState(false);

  useEffect(() => {
    const load = async () => {
      try {
        setCompanies(await getBookCloserCompanies());
      } catch (error) {
        toast.error(describeError(error, "Failed to load company list"));
      }
    };
    load();
  }, []);

  /* ===========================
     History of the selected company
     =========================== */
  const loadHistory = useCallback(async (compCd) => {
    if (!compCd) {
      setHistory([]);
      return;
    }
    try {
      setLoadingHistory(true);
      const rows = await getBookClosersByCompany(compCd);
      setHistory(rows.map((r, i) => ({ id: i + 1, ...r })));
    } catch (error) {
      setHistory([]);
      toast.error(describeError(error, "Failed to load book closers"));
    } finally {
      setLoadingHistory(false);
    }
  }, []);

  // old companyNameDropDownList_SelectedIndexChanged: clear fields, back to "Add"
  const handleCompanyChange = (value) => {
    setCompany(value);
    setFy("");
    setFields(emptyFields);
    setMode("");
    loadHistory(value?.comP_CD);
  };

  const fillFields = (row) => {
    setFields({
      recorD_DT: toDay(row.recorD_DT),
      booK_TO: toDay(row.booK_TO),
      agm: toDay(row.agm),
      bonus: row.bonus ?? "",
      cash: row.cash ?? "",
      right: row.right ?? "",
      righT_APPR_DT: toDay(row.righT_APPR_DT),
      remarks: row.remarks ?? "",
      posted: (row.posted ?? "").trim(),
      pdate: toDay(row.pdate),
      divI_RECEIVAABLE: (row.divI_RECEIVAABLE ?? "").trim(),
    });
  };

  /* ===========================
     Search (old searchButton_Click)
     =========================== */
  const handleSearch = async () => {
    if (!company) {
      toast.error("Please Select a Company Name To Search");
      return;
    }
    if (!fy.trim()) {
      toast.error("Please Enter Financial year To Search");
      return;
    }
    try {
      setSearching(true);
      const row = await searchBookCloser(company.comP_CD, fy.trim());
      if (row) {
        fillFields(row);
        setMode("update");
      } else {
        setFields(emptyFields);
        setMode("new");
        toast.info("No Data Found. Enter the details and Save.");
      }
    } catch (error) {
      toast.error(describeError(error, "Search failed"));
    } finally {
      setSearching(false);
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFields((p) => ({ ...p, [name]: value }));
  };
  const setDate = (name) => (v) => setFields((p) => ({ ...p, [name]: v }));

  /* ===========================
     Validation (old fnCheckInput)
     =========================== */
  const validate = () => {
    if (!company) return "Please Select a Company Name.";
    if (!fy.trim()) return "Please Enter Financial year.";
    if (!fields.recorD_DT || !dayjs(fields.recorD_DT).isValid()) return "Please Insert Record Date.";
    if (!fields.agm || !dayjs(fields.agm).isValid())
      return "Please Insert AGM Date. If AGM Date is not available then AGM Date will be Same as Record Date.";
    if (fields.bonus === "" && fields.cash === "") return "Please Insert Stock/Cash Dividend Rate.";
    for (const [key, label] of [["bonus", "Stock"], ["cash", "Cash"], ["right", "Right"]]) {
      if (fields[key] !== "" && isNaN(Number(fields[key]))) return `${label} must be a number.`;
    }
    return null;
  };

  const handleSave = async () => {
    const message = validate();
    if (message) {
      toast.error(message);
      return;
    }
    const data = {
      comP_CD: company.comP_CD,
      fy: fy.trim(),
      recorD_DT: sendDate(fields.recorD_DT),
      booK_TO: sendDate(fields.booK_TO),
      agm: sendDate(fields.agm),
      bonus: sendNum(fields.bonus),
      cash: sendNum(fields.cash),
      right: sendNum(fields.right),
      righT_APPR_DT: sendDate(fields.righT_APPR_DT),
      remarks: fields.remarks || null,
      posted: fields.posted || null,
      pdate: sendDate(fields.pdate),
      divI_RECEIVAABLE: fields.divI_RECEIVAABLE || null,
    };
    try {
      setSaving(true);
      if (mode === "update") {
        await updateBookCloser(data);
        toast.success("Data Updated Successfully.");
      } else {
        await addBookCloser(data);
        toast.success("Data Saved Successfully.");
      }
      setMode("update");
      await loadHistory(company.comP_CD);
    } catch (error) {
      toast.error(describeError(error, "Save failed"));
    } finally {
      setSaving(false);
    }
  };

  const handleClear = () => {
    setCompany(null);
    setFy("");
    setFields(emptyFields);
    setMode("");
    setHistory([]);
  };

  // click a history row -> load it for update
  const handleRowClick = (params) => {
    setFy((params.row.fy ?? "").trim());
    fillFields(params.row);
    setMode("update");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const datePicker = (label, name, required = false) => (
    <DatePicker
      label={label}
      value={fields[name]}
      format="DD-MMM-YYYY"
      onChange={setDate(name)}
      slotProps={{ textField: { size: "small", fullWidth: true, required }, field: { clearable: true } }}
    />
  );

  const columns = [
    { field: "fy", headerName: "Financial Year", width: 120 },
    { field: "recorD_DT", headerName: "Record Date", width: 120, valueFormatter: (v) => fmtDate(v) },
    { field: "booK_TO", headerName: "Book To", width: 120, valueFormatter: (v) => fmtDate(v) },
    { field: "agm", headerName: "AGM Date", width: 120, valueFormatter: (v) => fmtDate(v) },
    { field: "bonus", headerName: "Stock %", width: 90, type: "number" },
    { field: "cash", headerName: "Cash %", width: 90, type: "number" },
    { field: "right", headerName: "Right", width: 80, type: "number" },
    { field: "righT_APPR_DT", headerName: "Right Appr. Date", width: 130, valueFormatter: (v) => fmtDate(v) },
    { field: "posted", headerName: "Posted", width: 80 },
    { field: "pdate", headerName: "Posted Date", width: 120, valueFormatter: (v) => fmtDate(v) },
    { field: "divI_RECEIVAABLE", headerName: "Received", width: 90 },
    { field: "remarks", headerName: "Remarks", flex: 1, minWidth: 180 },
  ];

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
        <Paper sx={{ maxWidth: 850, mx: "auto", p: 3, mb: 3 }}>
          <Typography variant="h5" align="center" gutterBottom>
            Book Closer Entry
          </Typography>

          {/* Search row */}
          <Box sx={{ display: "flex", flexDirection: { xs: "column", md: "row" }, gap: 2, mt: 2 }}>
            <Autocomplete
              size="small"
              sx={{ flex: 2 }}
              options={companies}
              value={company}
              onChange={(e, v) => handleCompanyChange(v)}
              getOptionLabel={(o) => `${o.comP_NM} (${o.comP_CD})`}
              isOptionEqualToValue={(o, v) => o.comP_CD === v.comP_CD}
              renderInput={(params) => <TextField {...params} label="Company Name" required />}
            />
            <TextField
              size="small"
              sx={{ flex: 1 }}
              label="Financial Year"
              required
              value={fy}
              onChange={(e) => {
                setFy(e.target.value);
                setMode("");
              }}
              onKeyDown={(e) => e.key === "Enter" && handleSearch()}
            />
            <Button
              variant="contained"
              onClick={handleSearch}
              disabled={searching}
              startIcon={searching ? <CircularProgress size={16} color="inherit" /> : <SearchIcon />}
              sx={{ height: 40, px: 3 }}
            >
              Search
            </Button>
          </Box>

          {mode && (
            <Box sx={{ mt: 2 }}>
              <Chip
                size="small"
                color={mode === "update" ? "primary" : "success"}
                label={mode === "update" ? "Found — editing existing book closer" : "New book closer"}
              />
            </Box>
          )}

          {/* Details */}
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid size={{ xs: 12, sm: 4 }}>{datePicker("Record Date", "recorD_DT", true)}</Grid>
            <Grid size={{ xs: 12, sm: 4 }}>{datePicker("Book To", "booK_TO")}</Grid>
            <Grid size={{ xs: 12, sm: 4 }}>{datePicker("AGM Date", "agm", true)}</Grid>

            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField fullWidth size="small" label="Stock (%)" name="bonus" value={fields.bonus} onChange={handleChange}
                inputProps={{ inputMode: "decimal" }} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField fullWidth size="small" label="Cash (%)" name="cash" value={fields.cash} onChange={handleChange}
                inputProps={{ inputMode: "decimal" }} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField fullWidth size="small" label="Right" name="right" value={fields.right} onChange={handleChange}
                inputProps={{ inputMode: "decimal" }} />
            </Grid>

            <Grid size={{ xs: 12, sm: 4 }}>{datePicker("Right Approval Date", "righT_APPR_DT")}</Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <YesNo label="Is Posted?" name="posted" value={fields.posted} onChange={handleChange} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>{datePicker("Posted Date", "pdate")}</Grid>

            <Grid size={{ xs: 12, sm: 4 }}>
              <YesNo label="Is Receive?" name="divI_RECEIVAABLE" value={fields.divI_RECEIVAABLE} onChange={handleChange} />
            </Grid>
            <Grid size={{ xs: 12, sm: 8 }}>
              <TextField fullWidth size="small" label="Remarks" name="remarks" value={fields.remarks} onChange={handleChange}
                multiline minRows={2} />
            </Grid>
          </Grid>

          <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 2, mt: 3 }}>
            <Button variant="outlined" startIcon={<RestartAltIcon />} onClick={handleClear} disabled={saving}>
              Clear
            </Button>
            <Button
              variant="contained"
              color={mode === "update" ? "primary" : "success"}
              startIcon={saving ? <CircularProgress size={16} color="inherit" /> : mode === "update" ? <EditIcon /> : <SaveIcon />}
              onClick={handleSave}
              disabled={saving || !mode}
            >
              {mode === "update" ? "Update" : "Save"}
            </Button>
          </Box>
          {!mode && (
            <Typography variant="body2" color="text.secondary" align="right" sx={{ mt: 1 }}>
              Select a company, enter the financial year and click Search first.
            </Typography>
          )}
        </Paper>

        {/* History of the company */}
        {company && (
          <>
            <Typography variant="h6" sx={{ mb: 1 }}>
              Book closers of {company.comP_NM} <Typography component="span" variant="body2" color="text.secondary">(click a row to edit)</Typography>
            </Typography>
            {loadingHistory ? (
              <Box sx={{ textAlign: "center", mt: 4 }}>
                <CircularProgress />
              </Box>
            ) : (
              <Box sx={{ width: "100%", overflowX: "auto" }}>
                <Box sx={{ minWidth: 1100 }}>
                  <DataGrid
                    autoHeight
                    rows={history}
                    columns={columns}
                    density="compact"
                    onRowClick={handleRowClick}
                    disableRowSelectionOnClick
                    pageSizeOptions={[10, 25, 50]}
                    initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }}
                    sx={{ "& .MuiDataGrid-row": { cursor: "pointer" } }}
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
          </>
        )}
      </Box>
    </LocalizationProvider>
  );
};

export default BookCloserEntry;
