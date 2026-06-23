const express = require("express");
const app = express();
app.use(express.json());
const inbox = [];
app.get("/health", (_, res) => res.json({ status: "ok" }));
app.post("/notify", (req, res) => {
  const { eventType, recipientUserId, payload } = req.body;
  console.log(`[EMAIL] ${recipientUserId} | ${eventType} | ${payload}`);
  inbox.push({ recipientUserId, eventType, payload, at: new Date() });
  res.json({ delivered: true, channels: ["email", "in-app"] });
});
app.listen(3000, () => console.log("Notifications on :3000"));
