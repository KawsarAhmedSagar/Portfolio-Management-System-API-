import React from "react";
import { Box, Typography } from "@mui/material";
import { DataGrid, GridOverlay } from "@mui/x-data-grid";

const PriceDataGrid = ({ rows, columns, getRowId }) => (
  <Box sx={{ width: "100%", overflowX: "auto" }}>
    <Box sx={{ minWidth: 800, height: 450 }}>
      <DataGrid
        rows={rows}
        columns={columns}
        getRowId={getRowId}
        disableRowSelectionOnClick
        density="compact"
        pageSizeOptions={[10, 25, 50, 100]}
        initialState={{ pagination: { paginationModel: { pageSize: 25, page: 0 } } }}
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
);

export default PriceDataGrid;
