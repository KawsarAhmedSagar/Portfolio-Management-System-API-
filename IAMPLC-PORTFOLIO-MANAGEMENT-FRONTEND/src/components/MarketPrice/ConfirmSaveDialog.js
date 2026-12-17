import React from "react";
import {
  Dialog, DialogTitle, DialogContent, DialogContentText, DialogActions, Button, CircularProgress,
} from "@mui/material";

const ConfirmSaveDialog = ({ open, title, text, saving, onCancel, onConfirm }) => (
  <Dialog open={open} onClose={saving ? undefined : onCancel} maxWidth="xs" fullWidth>
    <DialogTitle>{title}</DialogTitle>
    <DialogContent>
      <DialogContentText>{text}</DialogContentText>
    </DialogContent>
    <DialogActions>
      <Button variant="outlined" onClick={onCancel} disabled={saving}>
        Cancel
      </Button>
      <Button
        variant="contained"
        color="success"
        onClick={onConfirm}
        disabled={saving}
        startIcon={saving ? <CircularProgress size={16} color="inherit" /> : null}
      >
        Confirm
      </Button>
    </DialogActions>
  </Dialog>
);

export default ConfirmSaveDialog;
