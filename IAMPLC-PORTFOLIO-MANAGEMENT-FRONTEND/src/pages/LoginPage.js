import React, { useState } from "react";
import {
  TextField,
  Button,
  Container,
  Typography,
  Box,
  Paper,
  CircularProgress,
  InputAdornment,
  IconButton,
} from "@mui/material";
import { Visibility, VisibilityOff } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../contexts/AuthContext";
import { loginUser, describeError } from "../api/userApi";
import { toast } from "react-toastify";
import Logo from "../assets/icb_logo.svg";
import CONFIG from "../config";

const LoginPage = () => {
  const [userID, setUserID] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [errorText, setErrorText] = useState("");
  const navigate = useNavigate();
  const { login } = useAuth();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setErrorText("");

    try {
      const data = await loginUser(userID.trim(), password);
      login(data.token, data.userId);

      if (!data.passwordUpToDate) {
        navigate("/reset-password", {
          state: { userId: data.userId },
        });
        return;
      }

      toast.success("Login successful!");
      navigate("/");
    } catch (err) {
      // Keep the reason visible under the button (the pop-up disappears)
      setErrorText(describeError(err, "Login failed"));
    } finally {
      setLoading(false);
    }
  };

  return (
    <Container
      maxWidth={false}
      disableGutters
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        px: 2,
      }}
    >
      <Paper
        elevation={6}
        sx={{
          width: "100%",
          maxWidth: 420,
          p: { xs: 3, sm: 4 },
          borderRadius: 3,
          textAlign: "center",
        }}
      >
        {/* Logo */}
        <Box sx={{ mb: 1.5 }}>
          <img src={Logo} alt="ICB Asset Management PLC. Logo" style={{ height: 45 }} />
        </Box>

        <Typography variant="h6" gutterBottom sx={{ fontSize: { xs: "1rem", sm: "1.1rem" } }}>
          {CONFIG.APP_TITLE}
        </Typography>

        <form onSubmit={handleSubmit}>
          <TextField
            label="User ID"
            fullWidth
            margin="normal"
            value={userID}
            onChange={(e) => setUserID(e.target.value)}
            autoFocus
            autoComplete="username"
            required
          />

          <TextField
            label="Password"
            type={showPassword ? "text" : "password"}
            fullWidth
            margin="normal"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="current-password"
            required
            slotProps={{
              input: {
                endAdornment: (
                  <InputAdornment position="end">
                    <IconButton
                      aria-label={showPassword ? "Hide password" : "Show password"}
                      onClick={() => setShowPassword((s) => !s)}
                      edge="end"
                    >
                      {showPassword ? <VisibilityOff /> : <Visibility />}
                    </IconButton>
                  </InputAdornment>
                ),
              },
            }}
          />

          <Button
            type="submit"
            variant="contained"
            fullWidth
            disabled={loading}
            sx={{
              mt: 3,
              py: 1.2,
              backgroundColor: "#672d88",
              color: "white",
              "&:hover": { backgroundColor: "#5a2476" },
            }}
          >
            {loading ? <CircularProgress size={24} color="inherit" /> : "Login"}
          </Button>

          {errorText && (
            <Typography color="error" variant="body2" sx={{ mt: 2, wordBreak: "break-word" }}>
              {errorText}
            </Typography>
          )}
        </form>
      </Paper>
    </Container>
  );
};

export default LoginPage;
