import React, { useEffect, useState } from "react";
import { Box, Paper, Typography, Stack, Button } from "@mui/material";
import { DataGrid } from "@mui/x-data-grid";
import FileDownloadIcon from "@mui/icons-material/FileDownload";
import { getSectors } from "../../api/masterApi";
import { exportToExcel } from "../../helpers/exportExcel";

const columns = [
  { field: "sectorCode", headerName: "Code", width: 90 },
  { field: "sectorName", headerName: "Sector Name", flex: 1, minWidth: 260 },
  { field: "companyCount", headerName: "Companies", width: 120, type: "number" },
];

const SectorListPage = () => {
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    getSectors()
      .then(setRows)
      .catch(() => setRows([]))
      .finally(() => setLoading(false));
  }, []);

  return (
    <Box sx={{ p: 3 }}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" sx={{ mb: 2 }}>
        <Typography variant="h5">Sector List</Typography>
        <Button
          variant="outlined"
          startIcon={<FileDownloadIcon />}
          disabled={!rows.length}
          onClick={() => exportToExcel(rows, columns, "Sector_List")}
        >
          Excel
        </Button>
      </Stack>

      <Paper sx={{ height: 620 }}>
        <DataGrid
          rows={rows}
          columns={columns}
          loading={loading}
          getRowId={(r) => r.sectorCode}
          density="compact"
          showToolbar
          disableRowSelectionOnClick
        />
      </Paper>
    </Box>
  );
};

export default SectorListPage;
