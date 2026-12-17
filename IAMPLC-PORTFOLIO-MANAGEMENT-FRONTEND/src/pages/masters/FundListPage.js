import React, { useCallback, useEffect, useState } from "react";
import { Box, Paper, Typography, Stack, FormControlLabel, Switch, Button, Chip } from "@mui/material";
import { DataGrid } from "@mui/x-data-grid";
import FileDownloadIcon from "@mui/icons-material/FileDownload";
import { getFunds } from "../../api/masterApi";
import { exportToExcel } from "../../helpers/exportExcel";

const fundTypeLabel = (t) => (t === "O" ? "Open-end" : t === "C" ? "Close-end" : "Own fund");

const columns = [
  { field: "fundCode", headerName: "Code", width: 80 },
  { field: "fundName", headerName: "Fund Name", flex: 1, minWidth: 260 },
  {
    field: "fundType",
    headerName: "Type",
    width: 120,
    renderCell: (p) => <Chip size="small" label={fundTypeLabel(p.value)} />,
  },
  { field: "clientCode", headerName: "Client Code", width: 130 },
  { field: "boid", headerName: "BO ID", width: 180 },
  { field: "commissionPct", headerName: "Commission %", width: 120, type: "number" },
  {
    field: "isClosed",
    headerName: "Status",
    width: 100,
    renderCell: (p) => (
      <Chip size="small" color={p.value ? "default" : "success"} label={p.value ? "Closed" : "Active"} />
    ),
  },
];

const FundListPage = () => {
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);
  const [activeOnly, setActiveOnly] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      setRows(await getFunds(activeOnly));
    } catch {
      setRows([]);
    } finally {
      setLoading(false);
    }
  }, [activeOnly]);

  useEffect(() => {
    load();
  }, [load]);

  return (
    <Box sx={{ p: 3 }}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" sx={{ mb: 2 }}>
        <Typography variant="h5">Fund List</Typography>
        <Stack direction="row" spacing={2} alignItems="center">
          <FormControlLabel
            control={<Switch checked={activeOnly} onChange={(e) => setActiveOnly(e.target.checked)} />}
            label="Active funds only"
          />
          <Button
            variant="outlined"
            startIcon={<FileDownloadIcon />}
            disabled={!rows.length}
            onClick={() => exportToExcel(rows, columns, "Fund_List")}
          >
            Excel
          </Button>
        </Stack>
      </Stack>

      <Paper sx={{ height: 620 }}>
        <DataGrid
          rows={rows}
          columns={columns}
          loading={loading}
          getRowId={(r) => r.fundCode}
          density="compact"
          showToolbar
          disableRowSelectionOnClick
        />
      </Paper>
    </Box>
  );
};

export default FundListPage;
