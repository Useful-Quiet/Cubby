"""Validate the real packaged files before uploading a candidate."""
import io, os, pathlib, sys, zipfile
from release_common import digest, verify_package
version = sys.argv[1]
paths = [pathlib.Path("dist") / ("Cubby-" + version + ".zip"), pathlib.Path("dist/SHA256SUMS.txt")]
data = {p.name:p.read_bytes() for p in paths}
request = {"version":version, "source_sha":os.environ["GITHUB_SHA"], "asset_digests":{n:digest(b) for n,b in data.items()}}
stream = io.BytesIO()
with zipfile.ZipFile(stream,"w") as z:
    for n,b in data.items():
        z.writestr(n,b)
verify_package(stream.getvalue(),request)
print("Verified actual candidate package, complete manifest and source:", request["source_sha"])
for name, checksum in request["asset_digests"].items():
    print(name, checksum)
