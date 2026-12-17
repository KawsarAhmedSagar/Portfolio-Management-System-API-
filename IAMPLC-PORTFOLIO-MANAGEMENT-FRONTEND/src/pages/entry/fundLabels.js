// Display text for FUND codes
export const fundTypeLabel = (v) => {
  const t = (v || "").trim().toUpperCase();
  if (t === "O") return "Open End";
  if (t === "C") return "Close End";
  return v || "";
};

export const fundCloseLabel = (v) => {
  const t = (v || "").trim().toUpperCase();
  if (t === "") return "Running";
  if (t === "Y") return "Closed (Y)";
  return v;
};
