import json
import subprocess
import tempfile
import uuid
from pathlib import Path


def main():
    root = Path(__file__).resolve().parents[2]
    project = f"coreocr-ci-{uuid.uuid4().hex[:10]}"
    with tempfile.TemporaryDirectory(prefix="coreocr-ci-") as directory:
        override = Path(directory, "compose.yaml")
        override.write_text(
            f"""services:
  ocrwebapi:
    container_name: {project}
    image: coreocronnx-ci:smoke
    ports: !reset []
    volumes:
      - models:/app/models
volumes:
  models:
""",
            encoding="utf-8",
        )
        compose = [
            "docker", "compose", "-p", project,
            "-f", str(root / "docker" / "compose.yaml"), "-f", str(override),
        ]

        def get_json(path):
            result = subprocess.check_output([
                *compose, "exec", "-T", "ocrwebapi", "curl",
                "-fsS", "--max-time", "10", f"http://127.0.0.1:17865{path}",
            ])
            return json.loads(result)

        try:
            subprocess.run([*compose, "config", "--quiet"], check=True)
            subprocess.run([*compose, "build", "ocrwebapi"], check=True)
            subprocess.run(
                [*compose, "up", "-d", "--no-build", "--wait", "--wait-timeout", "90"],
                check=True,
            )

            openapi = get_json("/openapi/v1.json")
            if "/OCRService/GetOCRText" not in openapi.get("paths", {}):
                raise RuntimeError("OpenAPI is missing the OCR endpoint.")

            license_status = get_json("/Home/GetLicenseStatus")
            modules = (license_status.get("data") or {}).get("modules", [])
            if license_status.get("status") != 200 or not any(
                module.get("module") == "PaddleOCROnnx" and module.get("available")
                for module in modules
            ):
                raise RuntimeError("The native OCR license status API did not respond.")
            print("Docker smoke test passed.")
        except Exception:
            subprocess.run([*compose, "logs", "--no-color", "--tail", "100"], check=False)
            raise
        finally:
            subprocess.run([*compose, "down", "--volumes"], check=True)


if __name__ == "__main__":
    main()
