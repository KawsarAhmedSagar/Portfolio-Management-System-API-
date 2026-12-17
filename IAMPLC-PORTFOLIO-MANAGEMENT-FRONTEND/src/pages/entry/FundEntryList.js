import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, Button, Chip, IconButton, Tooltip, CircularProgress } from "@mui/material";
import { DataGrid, GridOverlay } from "@mui/x-data-grid";
import AddIcon from "@mui/icons-material/Add";
import EditIcon from "@mui/icons-material/Edit";
import { toast } from "react-toastify";
import { describeError } from "../../api/userApi";
import { getFunds } from "../../api/fundEntryApi";
import { fundTypeLabel, fundCloseLabel } from "./fundLabels";

/*
  Fund Entry - list  (old UI/FundEntry.aspx "Fund Information")
  FUND rows with BOID, Add New -> /fund-entry/new, Update -> /fund-entry/edit/:fCd
*/

const FundEntryList = () => {
  const navigate = useNavigate();
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const load = async () => {
      try {
        setRows(await getFunds());
      } catch (error) {
        toast.error(describeError(error, "Failed to load funds"));
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  const columns = [
    { field: "f_CD", headerName: "ID", width: 70 },
    { field: "f_NAME", headerName: "Fund Name", flex: 1, minWidth: 260 },
    { field: "f_TYPE", headerName: "Fund Type", width: 110, valueFormatter: (v) => fundTypeLabel(v) },
    {
      field: "iS_F_CLOSE",
      headerName: "Fund Status",
      width: 120,
      renderCell: (p) =>
        p.value ? (
          <Chip size="small" color="error" variant="outlined" label={fundCloseLabel(p.value)} />
        ) : (
          <Chip size="small" color="success" variant="outlined" label="Running" />
        ),
    },
    { field: "customer", headerName: "Trade Code", width: 120 },
    { field: "boid", headerName: "BO ID", width: 170 },
    { field: "sL_BUY_COM_PCT", headerName: "Sell Buy Commission", width: 160, type: "number" },
    { field: "comP_CD", headerName: "Company Code", width: 130, type: "number" },
    {
      field: "action",
      headerName: "Action",
      width: 90,
      sortable: false,
      filterable: false,
      renderCell: (p) => (
        <Tooltip title="Update">
          <IconButton size="small" color="primary" onClick={() => navigate(`/fund-entry/edit/${p.row.f_CD}`)}>
            <EditIcon fontSize="small" />
          </IconButton>
        </Tooltip>
      ),
    },
  ];

  return (
    <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
        <Typography variant="h5">Fund Information</Typography>
        <Button variant="contained" startIcon={<AddIcon />} onClick={() => navigate("/fund-entry/new")}>
          Add New
        </Button>
      </Box>

      {loading ? (
        <Box sx={{ textAlign: "center", mt: 4 }}>
          <CircularProgress />
        </Box>
      ) : (
        <Box sx={{ width: "100%", overflowX: "auto" }}>
          <Box sx={{ minWidth: 900 }}>
            <DataGrid
              autoHeight
              rows={rows}
              columns={columns}
              getRowId={(r) => r.f_CD}
              disableRowSelectionOnClick
              pageSizeOptions={[10, 25, 50]}
              initialState={{
                pagination: { paginationModel: { pageSize: 10, page: 0 } },
                sorting: { sortModel: [{ field: "f_CD", sort: "asc" }] },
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

export default FundEntryList;
