import React from "react";
import { Box, Typography, IconButton, Modal, Paper } from "@mui/material";
import CloseIcon from "@mui/icons-material/Close";
import { DataGrid } from "@mui/x-data-grid";

const columns = [
  { field: "tradE_CODE", headerName: "Trading Code", width: 150 },
  { field: "comP_NM", headerName: "Company", flex: 1, minWidth: 200 },
  { field: "close", headerName: "Close Price", width: 120, align: "right" },
  { field: "skipReason", headerName: "Skip Reason", flex: 1.5, minWidth: 260 },
];

const SkippedRecordsModal = ({ open, onClose, rows, title = "Skipped Records" }) => (
  <Modal open={open} onClose={onClose} sx={{ zIndex: (theme) => theme.zIndex.modal + 10 }}>
    <Paper
      sx={{
        position: "absolute",
        top: "50%",
        left: "50%",
        transform: "translate(-50%, -50%)",
        width: "85%",
        maxWidth: 1000,
        maxHeight: "80vh",
        p: 3,
        outline: "none",
        display: "flex",
        flexDirection: "column",
      }}
    >
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
        <Typography variant="h6">{title}</Typography>
        <IconButton onClick={onClose}>
          <CloseIcon />
        </IconButton>
      </Box>
      <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
        These rows are in the file but will not be saved.
      </Typography>
      <Box sx={{ flex: 1, minHeight: 300 }}>
        <DataGrid
          rows={rows.map((r, i) => ({ id: `skipped-${i}`, ...r }))}
          columns={columns}
          disableRowSelectionOnClick
          density="compact"
          pageSizeOptions={[10, 25, 50]}
          initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }}
        />
      </Box>
    </Paper>
  </Modal>
);

export default SkippedRecordsModal;
