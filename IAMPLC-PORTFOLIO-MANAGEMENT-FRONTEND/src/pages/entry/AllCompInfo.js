import React, { useEffect, useMemo, useState } from "react";
import { Box, Typography, Button, Chip, CircularProgress, TextField, InputAdornment } from "@mui/material";
import { DataGrid, GridOverlay } from "@mui/x-data-grid";
import FileDownloadIcon from "@mui/icons-material/FileDownload";
import SearchIcon from "@mui/icons-material/Search";
import dayjs from "dayjs";
import { toast } from "react-toastify";
import { getAllCompInfo } from "../../api/allCompInfoApi";
import { describeError } from "../../api/userApi";
import { exportToExcel } from "../../helpers/exportExcel";

/*
  Company Information  (old UI/AllCompInfo.aspx)
  All COMP rows with their sector (INNER JOIN SECT_MAJ), ordered by company code. Read only.
*/

const num = (v, d = 2) =>
  v === null || v === undefined || v === "" ? "" : Number(v).toLocaleString("en-US", { maximumFractionDigits: d });

const columns = [
  { field: "comP_CD", headerName: "Company Code", width: 115 },
  { field: "comP_NM", headerName: "Company Name", flex: 1, minWidth: 240 },
  { field: "secT_MAJ_CD", headerName: "Sector Code", width: 105 },
  { field: "secT_MAJ_NM", headerName: "Sector Name", width: 190 },
  { field: "instR_CD", headerName: "Trade Code", width: 130 },
  { field: "tradE_METH", headerName: "Group", width: 75 },
  { field: "athO_CAP", headerName: "Authorize Capital", width: 150, type: "number", valueFormatter: (v) => num(v) },
  { field: "paiD_CAP", headerName: "Paid up Capital", width: 150, type: "number", valueFormatter: (v) => num(v) },
  { field: "fC_VAL", headerName: "Face Value", width: 95, type: "number" },
  {
    field: "flag",
    headerName: "Listing Category",
    width: 125,
    renderCell: (p) => (p.value === "D" ? <Chip size="small" color="error" label="Delisted (D)" /> : p.value),
  },
  { field: "markettype", headerName: "Market Type", width: 105 },
  { field: "isadD_HOWLACHARGE_DSE", headerName: "Is Add. buy/sell charge applicable?", width: 160 },
  {
    field: "adD_HOWLACHARGE_AMTDSE",
    headerName: "Additional buy/sell charge amount",
    width: 160,
    type: "number",
    // old page showed 0 as blank
    valueFormatter: (v) => (Number(v) === 0 ? "" : num(v, 4)),
  },
  { field: "avG_RT", headerName: "DSE Close", width: 100, type: "number" },
  { field: "adC_RT", headerName: "Avg Price", width: 100, type: "number" },
  { field: "rT_UPD_DT", headerName: "Price Date", width: 115, valueFormatter: (v) => (v ? dayjs(v).format("DD-MMM-YYYY") : "") },
];

const AllCompInfo = () => {
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");

  useEffect(() => {
    const load = async () => {
      try {
        setRows(await getAllCompInfo());
      } catch (error) {
        toast.error(describeError(error, "Failed to load company information"));
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  // search box like the old bootstrap table (code, name, sector, trade code)
  const filtered = useMemo(() => {
    const s = search.trim().toLowerCase();
    if (!s) return rows;
    return rows.filter((r) =>
      [r.comP_CD, r.comP_NM, r.secT_MAJ_NM, r.instR_CD, r.secT_MAJ_CD]
        .some((v) => String(v ?? "").toLowerCase().includes(s))
    );
  }, [rows, search]);

  return (
    <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
      <Typography variant="h5" align="center" gutterBottom>
        Company Information
      </Typography>

      <Box
        sx={{
          display: "flex",
          flexDirection: { xs: "column", md: "row" },
          justifyContent: "space-between",
          alignItems: { xs: "stretch", md: "center" },
          gap: 2,
          mb: 2,
        }}
      >
        <TextField
          size="small"
          placeholder="Search code, name, sector, trade code"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={{ minWidth: 320 }}
          InputProps={{ startAdornment: <InputAdornment position="start"><SearchIcon fontSize="small" /></InputAdornment> }}
        />
        <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
          <Typography variant="body2" color="text.secondary">
            {filtered.length} of {rows.length} companies
          </Typography>
          <Button
            variant="contained"
            color="success"
            startIcon={<FileDownloadIcon />}
            disabled={filtered.length === 0}
            onClick={() => exportToExcel(filtered, columns, `Company_Information_${dayjs().format("YYYYMMDD_HHmmss")}`)}
          >
            Export Excel
          </Button>
        </Box>
      </Box>

      {loading ? (
        <Box sx={{ textAlign: "center", mt: 4 }}>
          <CircularProgress />
        </Box>
      ) : (
        <Box sx={{ width: "100%", overflowX: "auto" }}>
          <Box sx={{ minWidth: 1100, height: 600 }}>
            <DataGrid
              rows={filtered}
              columns={columns}
              getRowId={(r) => r.comP_CD}
              density="compact"
              disableRowSelectionOnClick
              pageSizeOptions={[10, 25, 50, 100]}
              initialState={{
                pagination: { paginationModel: { pageSize: 25, page: 0 } },
                sorting: { sortModel: [{ field: "comP_CD", sort: "asc" }] },
              }}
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
    </Box>
  );
};

export default AllCompInfo;
