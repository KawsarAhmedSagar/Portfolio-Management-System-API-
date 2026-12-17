import React from "react";
import { Box, Paper, Typography, Button, Link, CircularProgress } from "@mui/material";
import SearchIcon from "@mui/icons-material/Search";
import SaveIcon from "@mui/icons-material/Save";
import StatusChip from "./StatusChip";
import PriceDataGrid from "./PriceDataGrid";

// One exchange block (DSE or CSE): Show -> grid -> Save
const ExchangePriceSection = ({
  title,
  saved,
  compUpdated,
  fileExists,
  data,
  columns,
  loading,
  onShow,
  onSave,
  onShowSkipped,
}) => (
  <Paper sx={{ p: 2, mb: 3 }}>
    <Box
      sx={{
        display: "flex",
        flexDirection: { xs: "column", md: "row" },
        alignItems: { xs: "stretch", md: "center" },
        justifyContent: "space-between",
        gap: 2,
        mb: 2,
      }}
    >
      <Box sx={{ display: "flex", alignItems: "center", gap: 1, flexWrap: "wrap" }}>
        <Typography variant="h6" sx={{ mr: 1 }}>
          {title}
        </Typography>
        <StatusChip done={fileExists} doneText="File found" todoText="File not uploaded" />
        <StatusChip
          done={saved}
          doneText="Price already saved on that date"
          todoText="Price should be saved on that date"
        />
        {compUpdated > 0 && (
          <Typography variant="body2" color="text.secondary">
            ({compUpdated} companies already have this date's price)
          </Typography>
        )}
      </Box>

      <Box sx={{ display: "flex", gap: 1, flexDirection: { xs: "column", sm: "row" } }}>
        <Button
          variant="contained"
          onClick={onShow}
          disabled={loading}
          startIcon={loading ? <CircularProgress size={16} color="inherit" /> : <SearchIcon />}
          sx={{ height: 40, px: 3 }}
        >
          Show {title}
        </Button>
        <Button
          variant="contained"
          color="success"
          onClick={onSave}
          disabled={!data || data.rows.length === 0 || saved}
          startIcon={<SaveIcon />}
          sx={{ height: 40, px: 3 }}
        >
          Save {title}
        </Button>
      </Box>
    </Box>

    {data && (
      <>
        <Typography variant="body2" sx={{ mb: 1 }}>
          File: <strong>{data.filE_NAME}</strong> — {data.rows.length} row(s) to save
          {data.skipped.length > 0 && (
            <>
              {", "}
              <Link component="button" variant="body2" color="error" onClick={onShowSkipped}>
                {data.skipped.length} skipped
              </Link>
            </>
          )}
        </Typography>
        <PriceDataGrid rows={data.rows} columns={columns} getRowId={(r) => `${r.sl}-${r.comP_CD}`} />
      </>
    )}
  </Paper>
);

export default ExchangePriceSection;
