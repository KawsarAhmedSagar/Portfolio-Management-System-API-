import React, { useCallback, useEffect, useState } from "react";
import {
  Box, Paper, Typography, Stack, TextField, MenuItem, Button, Chip,
} from "@mui/material";
import { DataGrid } from "@mui/x-data-grid";
import SearchIcon from "@mui/icons-material/Search";
import FileDownloadIcon from "@mui/icons-material/FileDownload";
import { getCompanies, getSectors } from "../../api/masterApi";
import { exportToExcel } from "../../helpers/exportExcel";
import dayjs from "dayjs";

const num = (v, d = 2) =>
  v === null || v === undefined || v === "" ? "" : Number(v).toLocaleString("en-US", { maximumFractionDigits: d });

const columns = [
  { field: "compCode", headerName: "Code", width: 80 },
  { field: "compName", headerName: "Company Name", flex: 1, minWidth: 240 },
  { field: "dseCode", headerName: "DSE Code", width: 120 },
  { field: "cseCode", headerName: "CSE Code", width: 120 },
  { field: "sectorName", headerName: "Sector", width: 180 },
  { field: "category", headerName: "Cat.", width: 60 },
  { field: "tradeMethod", headerName: "Trade", width: 70 },
  {
    field: "flag",
    headerName: "Flag",
    width: 90,
    renderCell: (p) => (p.value === "D" ? <Chip size="small" color="error" label="Delisted" /> : p.value),
  },
  { field: "faceValue", headerName: "Face Value", width: 100, type: "number" },
  { field: "marketLot", headerName: "Market Lot", width: 100, type: "number" },
  {
    field: "noOfShares", headerName: "No. of Shares", width: 150, type: "number",
    valueFormatter: (v) => num(v, 0),
  },
  { field: "dseClose", headerName: "DSE Close", width: 100, type: "number" },
  { field: "cseClose", headerName: "CSE Close", width: 100, type: "number" },
  { field: "averagePrice", headerName: "Avg Price", width: 100, type: "number" },
  {
    field: "priceDate", headerName: "Price Date", width: 120,
    valueFormatter: (v) => (v ? dayjs(v).format("DD-MMM-YYYY") : ""),
  },
];

const CompanyListPage = () => {
  const [rows, setRows] = useState([]);
  const [sectors, setSectors] = useState([]);
  const [sectorCode, setSectorCode] = useState("");
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);

  const load = useCallback(async (filter) => {
    setLoading(true);
    try {
      setRows(await getCompanies(filter));
    } catch {
      setRows([]);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    getSectors().then(setSectors).catch(() => {});
    load({});
  }, [load]);

  const handleSearch = (e) => {
    e?.preventDefault();
    load({ sectorCode, search });
  };

  return (
    <Box sx={{ p: 3 }}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" sx={{ mb: 2 }}>
        <Typography variant="h5">Company Information</Typography>
        <Button
          variant="outlined"
          startIcon={<FileDownloadIcon />}
          disabled={!rows.length}
          onClick={() => exportToExcel(rows, columns, "Company_Information")}
        >
          Excel
        </Button>
      </Stack>

      <Paper component="form" onSubmit={handleSearch} sx={{ p: 2, mb: 2 }}>
        <Stack direction={{ xs: "column", md: "row" }} spacing={2}>
          <TextField
            select
            label="Sector"
            size="small"
            value={sectorCode}
            onChange={(e) => setSectorCode(e.target.value)}
            sx={{ minWidth: 260 }}
          >
            <MenuItem value="">All sectors</MenuItem>
            {sectors.map((s) => (
              <MenuItem key={s.sectorCode} value={s.sectorCode}>
                {s.sectorName}
              </MenuItem>
            ))}
          </TextField>
          <TextField
            label="Name / DSE code / CSE code / company code"
            size="small"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            sx={{ flex: 1 }}
          />
          <Button type="submit" variant="contained" startIcon={<SearchIcon />}
                  sx={{ backgroundColor: "#672d88", "&:hover": { backgroundColor: "#5a2476" } }}>
            Search
          </Button>
        </Stack>
      </Paper>

      <Paper sx={{ height: 600 }}>
        <DataGrid
          rows={rows}
          columns={columns}
          loading={loading}
          getRowId={(r) => r.compCode}
          density="compact"
          showToolbar
          disableRowSelectionOnClick
        />
      </Paper>
    </Box>
  );
};

export default CompanyListPage;
