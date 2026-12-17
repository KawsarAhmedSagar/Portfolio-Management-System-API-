import React from "react";
import { useLocation } from "react-router-dom";
import { Box, Typography, Paper } from "@mui/material";
import ConstructionIcon from "@mui/icons-material/Construction";

// Shown for a permitted menu item whose page has not been moved to the new system yet.
const NotMigratedPage = () => {
  const location = useLocation();
  const page = location.pathname.replace(/^\//, "");

  return (
    <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
      <Paper sx={{ maxWidth: 500, mx: "auto", p: 4, textAlign: "center" }}>
        <ConstructionIcon color="warning" sx={{ fontSize: 48, mb: 1 }} />
        <Typography variant="h5" gutterBottom>
          Coming soon
        </Typography>
        <Typography color="text.secondary">
          The page <strong>{page}</strong> has not been moved to the new system yet.
        </Typography>
      </Paper>
    </Box>
  );
};

export default NotMigratedPage;
