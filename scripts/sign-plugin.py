import os
import sys
import json
import hashlib
import jwt
from pathlib import Path
from time import time

def sign_plugin_manifest(manifest_path: str):
    manifest_file = Path(manifest_path)
    if not manifest_file.exists():
        print(f"Error: Manifest file not found at '{manifest_path}'")
        sys.exit(1)

    signing_key = os.getenv("PLUGIN_SIGNING_KEY")
    if not signing_key:
        print("Error: PLUGIN_SIGNING_KEY environment variable is not set.")
        print("Please provide the secret key to sign the plugin manifest.")
        sys.exit(1)

    try:
        manifest_content = manifest_file.read_text(encoding="utf-8")

        # 1. Calculate the SHA256 hash of the manifest content
        hash_bytes = hashlib.sha256(manifest_content.encode("utf-8")).digest()
        hash_b64 = hashlib.sha256(manifest_content.encode("utf-8")).digest()
        import base64
        hash_b64 = base64.b64encode(hash_bytes).decode("utf-8")

        # 2. Create the JWT payload with the hash as a claim
        payload = {
            "data_hash": hash_b64,
            "iat": int(time()),
        }

        # 3. Sign the JWT
        signature = jwt.encode(payload, signing_key, algorithm="HS256")

        # 4. Save the signature to plugin.sig
        signature_path = manifest_file.parent / "plugin.sig"
        signature_path.write_text(signature, encoding="utf-8")

        print(f"Successfully signed manifest: {manifest_path}")
        print(f"Signature saved to: {signature_path}")

    except Exception as e:
        print(f"An error occurred during signing: {e}")
        sys.exit(1)


# --- Main execution ---
if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Usage: python sign_plugin.py <path_to_plugin.json>")
        sys.exit(1)

    manifest_full_path = str(Path(sys.argv[1]).resolve())
    sign_plugin_manifest(manifest_full_path)
