import React, { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Box, Paper, Typography, TextField, Button, MenuItem, CircularProgress,
} from "@mui/material";
import { toast } from "react-toastify";
import { describeError } from "../../api/userApi";
import { getFundById, getFundOptions, addFund, updateFund } from "../../api/fundEntryApi";
import { fundTypeLabel, fundCloseLabel } from "./fundLabels";

/*
  Fund Entry - add / update  (old UI/AddFund.aspx)
  /fund-entry/new         -> Save   (INSERT INTO FUND)
  /fund-entry/edit/:fCd   -> Update (UPDATE FUND ... WHERE F_CD)
*/

const emptyForm = {
  f_CD: "",
  f_NAME: "",
  f_TYPE: "",
  customer: "",
  boid: "",
  sL_BUY_COM_PCT: "",
  comP_CD: "",
  iS_F_CLOSE: "",
};

const FundEntryForm = () => {
  const navigate = useNavigate();
  const { fCd } = useParams();
  const isEdit = !!fCd;

  const [form, setForm] = useState(emptyForm);
  const [fundTypes, setFundTypes] = useState([]);
  const [closeValues, setCloseValues] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [codeTaken, setCodeTaken] = useState(false);

  useEffect(() => {
    const load = async () => {
      try {
        const options = await getFundOptions();
        // values already in FUND; fall back to O / C if the table has none
        setFundTypes(options.f_TYPES?.length ? options.f_TYPES : ["O", "C"]);
        const closes = new Set(options.iS_F_CLOSE_VALUES || []);
        closes.add("Y");
        setCloseValues([...closes]);

        if (isEdit) {
          const fund = await getFundById(fCd);
          setForm({
            f_CD: fund.f_CD ?? "",
            f_NAME: fund.f_NAME ?? "",
            f_TYPE: (fund.f_TYPE ?? "").trim(),
            customer: fund.customer ?? "",
            boid: fund.boid ?? "",
            sL_BUY_COM_PCT: fund.sL_BUY_COM_PCT ?? "",
            comP_CD: fund.comP_CD ?? "",
            iS_F_CLOSE: (fund.iS_F_CLOSE ?? "").trim(),
          });
        }
      } catch (error) {
        toast.error(describeError(error, "Failed to load fund"));
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [fCd, isEdit]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((p) => ({ ...p, [name]: value }));
    if (name === "f_CD") setCodeTaken(false);
  };

  // Old fundCodeTextBox_TextChanged: warn when the code is already in FUND
  const checkFundCode = async () => {
    if (isEdit || !form.f_CD) return;
    try {
      const fund = await getFundById(form.f_CD);
      if (fund) {
        setCodeTaken(true);
        toast.warning(`This fund is already available! (${fund.f_NAME})`);
      }
    } catch {
      setCodeTaken(false); // 404 = code is free
    }
  };

  const validate = () => {
    if (!/^\d{1,3}$/.test(String(form.f_CD))) return "Fund Code is required (number, maximum 3 digits).";
    if (!form.f_NAME.trim()) return "Fund name is required.";
    if (!form.f_TYPE) return "Please select a Fund Type.";
    if (!String(form.customer).trim()) return "Customer Code is required.";
    if (!String(form.boid).trim()) return "BO ID is required.";
    if (String(form.boid).trim().length > 16) return "BO ID can be at most 16 characters.";
    if (form.sL_BUY_COM_PCT === "" || isNaN(Number(form.sL_BUY_COM_PCT))) return "Sell buy commission is required.";
    if (String(form.sL_BUY_COM_PCT).length > 4) return "Sell buy commission must be less than 4 digit.";
    if (form.comP_CD !== "" && isNaN(Number(form.comP_CD))) return "Company Code must be a number.";
    if (codeTaken) return "This fund is already available!";
    return null;
  };

  const handleSave = async () => {
    const message = validate();
    if (message) {
      toast.error(message);
      return;
    }

    const data = {
      f_CD: Number(form.f_CD),
      f_NAME: form.f_NAME.trim(),
      f_TYPE: form.f_TYPE,
      customer: String(form.customer).trim(),
      boid: String(form.boid).trim(),
      sL_BUY_COM_PCT: Number(form.sL_BUY_COM_PCT),
      comP_CD: form.comP_CD === "" ? null : Number(form.comP_CD),
      iS_F_CLOSE: form.iS_F_CLOSE || null,
    };

    try {
      setSaving(true);
      if (isEdit) {
        await updateFund(fCd, data);
        toast.success("Fund updated successfully");
      } else {
        await addFund(data);
        toast.success("Fund saved successfully");
      }
      navigate("/fund-entry");
    } catch (error) {
      toast.error(describeError(error, "Save failed"));
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <Box sx={{ textAlign: "center", mt: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box sx={{ mt: 4, mb: 4, px: 2, width: "100%" }}>
      <Paper sx={{ maxWidth: 500, mx: "auto", p: 3 }}>
        <Typography variant="h5" align="center" gutterBottom>
          {isEdit ? "Update Fund" : "Fund Entry"}
        </Typography>

        <Box sx={{ display: "flex", flexDirection: "column", gap: 2, mt: 2 }}>
          <TextField
            label="Fund Code"
            name="f_CD"
            size="small"
            value={form.f_CD}
            onChange={handleChange}
            onBlur={checkFundCode}
            disabled={isEdit}
            required
            error={codeTaken}
            helperText={codeTaken ? "This fund is already available!" : "Number, maximum 3 digits"}
            inputProps={{ maxLength: 3, inputMode: "numeric" }}
          />
          <TextField label="Fund Name" name="f_NAME" size="small" value={form.f_NAME} onChange={handleChange} required />
          <TextField select label="Fund Type" name="f_TYPE" size="small" value={form.f_TYPE} onChange={handleChange} required>
            {fundTypes.map((t) => (
              <MenuItem key={t} value={t}>
                {fundTypeLabel(t)} ({t})
              </MenuItem>
            ))}
          </TextField>
          <TextField label="Customer (Trade) Code" name="customer" size="small" value={form.customer} onChange={handleChange} required />
          <TextField
            label="BO ID"
            name="boid"
            size="small"
            value={form.boid}
            onChange={handleChange}
            required
            inputProps={{ maxLength: 16 }}
          />
          <TextField
            label="Sell Buy Commission (%)"
            name="sL_BUY_COM_PCT"
            size="small"
            value={form.sL_BUY_COM_PCT}
            onChange={handleChange}
            required
            inputProps={{ maxLength: 4, inputMode: "decimal" }}
          />
          <TextField
            label="Company Code"
            name="comP_CD"
            size="small"
            value={form.comP_CD}
            onChange={handleChange}
            inputProps={{ inputMode: "numeric" }}
          />
          <TextField select label="Is Fund Close?" name="iS_F_CLOSE" size="small" value={form.iS_F_CLOSE} onChange={handleChange}>
            <MenuItem value="">Running (empty)</MenuItem>
            {closeValues.map((v) => (
              <MenuItem key={v} value={v}>
                {fundCloseLabel(v)}
              </MenuItem>
            ))}
          </TextField>
        </Box>

        <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 2, mt: 3 }}>
          <Button variant="outlined" onClick={() => navigate("/fund-entry")} disabled={saving}>
            Cancel
          </Button>
          <Button
            variant="contained"
            onClick={handleSave}
            disabled={saving}
            startIcon={saving ? <CircularProgress size={16} color="inherit" /> : null}
          >
            {isEdit ? "Update" : "Save"}
          </Button>
        </Box>
      </Paper>
    </Box>
  );
};

export default FundEntryForm;
