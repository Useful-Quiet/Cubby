"""Publish exactly an explicitly accepted Cubby candidate; never rebuild."""
import json, os, pathlib, subprocess, tempfile
from release_common import *

def main():
    require(os.environ["GITHUB_REF"] == "refs/heads/main", "Publication must run on main")
    request = json.loads(pathlib.Path(".github/publish-request.json").read_text(encoding="utf-8-sig"))
    validate_request(request)
    base = identity(os.environ["GH_REPO"], request["repository_id"])
    candidate(base, request)
    version, sha = request["version"], request["source_sha"]
    tag = "v" + version
    require(optional(base + "/releases/tags/" + tag) is None, "Existing or partial release; stop and inspect")
    source_tag(base, version, sha)
    archive = gh("api", base + "/actions/artifacts/" + str(request["artifact_id"]) + "/zip")
    require(digest(archive) == request["artifact_digest"], "Outer artifact digest mismatch")
    assets = verify_package(archive, request)
    with tempfile.TemporaryDirectory() as temp:
        paths = []
        for name, data in sorted(assets.items()):
            path = pathlib.Path(temp) / name
            path.write_bytes(data)
            paths.append(str(path))
        source_tag(base, version, sha)
        subprocess.run(["gh", "release", "create", tag, *paths, "--verify-tag", "--title", "Cubby " + version, "--notes", request["notes"], "--latest"], check=True)
        release = api(base + "/releases/tags/" + tag)
        require(not release["draft"] and not release["prerelease"] and release["tag_name"] == tag, "Unexpected release state")
        require({a["name"] for a in release["assets"]} == set(assets) and len(release["assets"]) == 2, "Unexpected published assets")
        for asset in release["assets"]:
            require(asset["size"] == len(assets[asset["name"]]) and asset["digest"] == request["asset_digests"][asset["name"]], "Published asset mismatch")
        source_tag(base, version, sha)
        require(api(base + "/releases/latest")["id"] == release["id"], "Release is not latest stable")
        print("Published verified accepted artifact", release["html_url"])

if __name__ == "__main__":
    main()
