import React from "react";
import { Chip } from "@mui/material";
import CheckCircleIcon from "@mui/icons-material/CheckCircle";
import ErrorOutlineIcon from "@mui/icons-material/ErrorOutline";

// Green = done for the date, red = still to do (same colours as the old page labels)
const StatusChip = ({ done, doneText, todoText }) => (
  <Chip
    size="small"
    variant="outlined"
    color={done ? "success" : "error"}
    icon={done ? <CheckCircleIcon /> : <ErrorOutlineIcon />}
    label={done ? doneText : todoText}
  />
);

export default StatusChip;
