from fastapi import FastAPI, UploadFile, File

app = FastAPI()

@app.post("/segment")
async def segment_image(file: UploadFile = File(...)):
    content = await file.read()
    return {
        "filename": file.filename,
        "size": len(content),
        "message": "model service is running"
    }

