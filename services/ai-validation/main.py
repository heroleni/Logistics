from fastapi import FastAPI, UploadFile, File
from datetime import datetime
import random
app = FastAPI(title="AI Delivery Validation")
@app.get("/health")
def health(): return {"status": "ok"}
@app.post("/validate")
async def validate(file: UploadFile = File(...)):
    await file.read()
    return {"receiverName": "Juan Pérez", "receiverIdNumber": "1020304050",
            "receptionDate": datetime.utcnow().isoformat(),
            "guideNumber": f"G-{random.randint(10000,99999)}", "approved": random.random() > 0.2}
