import React from "react";
import { Box, Paper, Typography } from "@mui/material";
import { useAuth } from "../contexts/AuthContext";

const Dashboard = () => {
  const { userId } = useAuth();

  return (
    <Box sx={{ p: 3 }}>
      <Typography variant="h5" gutterBottom>
        Dashboard Home
      </Typography>

      <Paper sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h6">Welcome, {userId}</Typography>
        <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
          Portfolio Management System. Modules will appear in the menu on the left
          as they are added.
        </Typography>
      </Paper>
    </Box>
  );
};

export default Dashboard;
