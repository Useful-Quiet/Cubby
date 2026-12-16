"""Shared fail-closed GitHub and package verification for Cubby release operations."""
import hashlib, io, json, os, pathlib, re, subprocess, zipfile

def require(value, message):
    if not value:
        raise RuntimeError(message)

def gh(*args):
    return subprocess.check_output(["gh", *args])

def api(path):
    return json.loads(gh("api", path))

def optional(path):
    result = subprocess.run(["gh", "api", "--include", path], capture_output=True, text=True)
    status = re.match(r"HTTP/\S+\s+(\d{3})\b", result.stdout)
    require(status is not None, "No trustworthy HTTP status: " + path)
    if result.returncode == 0 and status[1] == "200":
        return api(path)
    require(result.returncode != 0 and status[1] == "404", "Lookup failed: " + path)
    return None

def identity(repo, expected_id=1495425085):
    require(repo in ("dlee0864/Cubby", "Useful-Quiet/Cubby"), "Unauthorized repository")
    data = api("repos/" + repo)
    require(data["id"] == expected_id and data["full_name"] == repo and data["default_branch"] == "main", "Repository identity mismatch")
    return "repos/" + repo

def source_tag(base, version, sha):
    ref = api(base + "/git/ref/tags/v" + version)
    require(ref["ref"] == "refs/tags/v" + version and ref["object"]["type"] == "commit" and ref["object"]["sha"] == sha, "Tag must directly match accepted source")

def digest(data):
    return "sha256:" + hashlib.sha256(data).hexdigest()

def safe_names(archive):
    require(all(i.orig_filename == i.filename for i in archive.infolist()), "Archive path was normalized or truncated")
    names = [i.filename for i in archive.infolist()]
    require(len(names) == len(set(n.casefold() for n in names)), "Duplicate archive names")
    for n in names:
        require("\\" not in n and ":" not in n and not n.startswith("/") and all(p not in ("", ".", "..") for p in n.rstrip("/").split("/")), "Unsafe archive path")
    require(sum(i.file_size for i in archive.infolist()) <= 200 * 1024 * 1024, "Oversized archive")
    require(archive.testzip() is None, "Corrupt archive")
    return names

def verify_package(archive, request):
    version, sha = request["version"], request["source_sha"]
    name = "Cubby-" + version + ".zip"
    expected = {name, "SHA256SUMS.txt"}
    require(set(request["asset_digests"]) == expected, "Expected exactly two accepted asset digests")
    with zipfile.ZipFile(io.BytesIO(archive)) as outer:
        require(set(safe_names(outer)) == expected, "Unexpected outer artifact entries")
        assets = {n: outer.read(n) for n in expected}
    for n, data in assets.items():
        require(digest(data) == request["asset_digests"][n], "Inner asset digest mismatch: " + n)
    checksum = assets["SHA256SUMS.txt"].decode("utf-8-sig").strip()
    require(checksum == digest(assets[name])[7:] + "  " + name, "Outer checksum manifest mismatch")
    root = "Cubby-" + version + "/"
    with zipfile.ZipFile(io.BytesIO(assets[name])) as inner:
        names = safe_names(inner)
        files = {n: inner.read(n) for n in names if not n.endswith("/")}
        require(all(n.startswith(root) for n in names), "Unexpected package root")
        require(files[root + "SOURCE-COMMIT.txt"].decode("utf-8-sig").strip() == sha, "Packaged source SHA mismatch")
        require(len(files[root + "Cubby.exe"]) > 0, "Missing executable")
        manifest = files[root + "SHA256SUMS.txt"].decode("utf-8-sig").splitlines()
        listed = {}
        for line in manifest:
            match = re.fullmatch(r"([a-f0-9]{64})  (.+)", line)
            require(match is not None, "Malformed internal checksum manifest")
            key = root + match[2]
            require(key not in listed and key in files and key != root + "SHA256SUMS.txt", "Unexpected manifest entry")
            listed[key] = match[1]
        require(set(listed) == set(files) - {root + "SHA256SUMS.txt"}, "Incomplete internal manifest")
        for n, checksum in listed.items():
            require(digest(files[n])[7:] == checksum, "Internal package checksum mismatch")
    return assets

def candidate(base, request):
    sha, run_id, artifact_id = request["source_sha"], request["run_id"], request["artifact_id"]
    workflow = api(base + "/actions/workflows/build.yml")
    require(workflow["id"] == request["workflow_id"], "Workflow ID mismatch")
    run = api(base + "/actions/runs/" + str(run_id))
    require(run["workflow_id"] == workflow["id"] and run["path"] == ".github/workflows/build.yml" and run["head_sha"] == sha and run["head_branch"] == "main" and run["conclusion"] == "success" and run["status"] == "completed" and run["name"] == "Build Cubby" and run["event"] in ("push", "workflow_dispatch"), "Candidate run mismatch")
    jobs = api(base + "/actions/runs/" + str(run_id) + "/jobs?per_page=100")["jobs"]
    builds = [j for j in jobs if j["name"] == "build"]
    require(len(builds) == 1 and builds[0]["conclusion"] == "success", "Build did not succeed")
    steps = {s["name"]: s["conclusion"] for s in builds[0]["steps"]}
    for step in ("Release infrastructure checks", "Compile Cubby", "Run isolated checks", "Package verified build", "Verify actual candidate package", "Upload candidate"):
        require(steps.get(step) == "success", "Required check failed: " + step)
    artifact = api(base + "/actions/artifacts/" + str(artifact_id))
    require(artifact["name"] == "Cubby-release-package" and not artifact["expired"] and artifact["workflow_run"]["id"] == run_id and artifact["workflow_run"]["head_sha"] == sha and artifact["digest"] == request["artifact_digest"], "Artifact association/digest mismatch")
    return artifact

def validate_request(request):
    require(request["repository_id"] == 1495425085 and request["accepted"] is True and bool(request["accepted_by"].strip()), "Explicit owner acceptance required")
    require(re.fullmatch(r"\d+\.\d+\.\d+", request["version"]), "Invalid version")
    require(re.fullmatch(r"[a-f0-9]{40}", request["source_sha"]), "Invalid source SHA")
    for key in ("workflow_id", "run_id", "artifact_id"):
        require(type(request[key]) is int and request[key] > 0, "Invalid identifier")
    for d in [request["artifact_digest"], *request["asset_digests"].values()]:
        require(re.fullmatch(r"sha256:[a-f0-9]{64}", d), "Invalid digest")
    require(bool(request["notes"].strip()), "Release notes required")
