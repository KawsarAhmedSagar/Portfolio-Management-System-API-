import React, { useCallback, useEffect, useState } from "react";
import {
  Box, Typography, Paper, Button, Table, TableHead, TableBody, TableRow, TableCell, CircularProgress,
} from "@mui/material";
import UploadFileIcon from "@mui/icons-material/UploadFile";
import CloudUploadIcon from "@mui/icons-material/CloudUpload";
import { DatePicker, LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import dayjs from "dayjs";
import { toast } from "react-toastify";
import { getFileUploadStatus, uploadTradeFile } from "../../api/fileUploadApi";
import StatusChip from "../../components/MarketPrice/StatusChip";

/*
  Portfolio File Upload  (old UI/PortfolioFileUpload.aspx)
  Saves the day's exchange files on the trade share under the fixed name for the date.
  A file that is already there is never replaced.
*/

const errorText = (error, fallback) => error?.response?.data?.error || fallback;

const PortfolioFileUpload = () => {
  const [uploadDate, setUploadDate] = useState(dayjs());
  const [files, setFiles] = useState([]);
  const [selected, setSelected] = useState({});
  const [loading, setLoading] = useState(false);
  const [uploading, setUploading] = useState("");

  const dateParam = uploadDate ? dayjs(uploadDate).format("YYYY-MM-DD") : null;

  const loadStatus = useCallback(async () => {
    if (!dateParam) return;
    try {
      setLoading(true);
      setFiles(await getFileUploadStatus(dateParam));
    } catch (error) {
      setFiles([]);
      toast.error(errorText(error, "Failed to read the trade folder"));
    } finally {
      setLoading(false);
    }
  }, [dateParam]);

  useEffect(() => {
    setSelected({});
    loadStatus();
  }, [loadStatus]);

  const handleUpload = async (fileType) => {
    const file = selected[fileType];
    if (!file) {
      toast.error("Please select a file to upload.");
      return;
    }
    try {
      setUploading(fileType);
      const result = await uploadTradeFile(dateParam, fileType, file);
      toast.success(`${result.fileName} saved successfully`);
      setSelected((p) => ({ ...p, [fileType]: null }));
      await loadStatus();
    } catch (error) {
      toast.error(errorText(error, "Upload failed"));
    } finally {
      setUploading("");
    }
  };

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
        <Typography variant="h5" align="center" gutterBottom>
          Portfolio File Upload
        </Typography>

        <Box sx={{ display: "flex", justifyContent: "center", mb: 3 }}>
          <DatePicker
            label="File Date"
            value={uploadDate}
            format="DD-MMM-YYYY"
            onChange={(v) => setUploadDate(v)}
            slotProps={{ textField: { size: "small", sx: { minWidth: 200 } } }}
          />
        </Box>

        {loading && (
          <Box sx={{ textAlign: "center", mt: 4 }}>
            <CircularProgress />
          </Box>
        )}

        {!loading && files.length > 0 && (
          <Paper sx={{ maxWidth: 1100, mx: "auto", overflowX: "auto" }}>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell sx={{ fontWeight: "bold" }}>File</TableCell>
                  <TableCell sx={{ fontWeight: "bold" }}>Saved As</TableCell>
                  <TableCell sx={{ fontWeight: "bold" }}>Status</TableCell>
                  <TableCell sx={{ fontWeight: "bold" }}>Choose File</TableCell>
                  <TableCell />
                </TableRow>
              </TableHead>
              <TableBody>
                {files.map((f) => (
                  <TableRow key={f.filE_TYPE}>
                    <TableCell>{f.caption}</TableCell>
                    <TableCell sx={{ fontFamily: "monospace", fontSize: "0.8rem" }}>{f.filE_NAME}</TableCell>
                    <TableCell>
                      <StatusChip
                        done={f.filE_EXISTS}
                        doneText="Already saved on that date"
                        todoText="Please select file to upload"
                      />
                    </TableCell>
                    <TableCell>
                      <Button
                        component="label"
                        variant="outlined"
                        size="small"
                        startIcon={<UploadFileIcon />}
                        disabled={f.filE_EXISTS}
                        sx={{ maxWidth: 260, justifyContent: "flex-start", overflow: "hidden", whiteSpace: "nowrap", textOverflow: "ellipsis" }}
                      >
                        {selected[f.filE_TYPE]?.name || `Select ${f.ext} file`}
                        <input
                          hidden
                          type="file"
                          accept={f.ext}
                          onChange={(e) => {
                            const file = e.target.files?.[0] || null;
                            setSelected((p) => ({ ...p, [f.filE_TYPE]: file }));
                            e.target.value = "";
                          }}
                        />
                      </Button>
                    </TableCell>
                    <TableCell align="right">
                      <Button
                        variant="contained"
                        color="success"
                        size="small"
                        disabled={f.filE_EXISTS || !selected[f.filE_TYPE] || uploading !== ""}
                        startIcon={uploading === f.filE_TYPE ? <CircularProgress size={14} color="inherit" /> : <CloudUploadIcon />}
                        onClick={() => handleUpload(f.filE_TYPE)}
                      >
                        Upload
                      </Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </Paper>
        )}
      </Box>
    </LocalizationProvider>
  );
};

export default PortfolioFileUpload;
