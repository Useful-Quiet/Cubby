"""Offline regression checks: no network, tag creation or publication."""
import copy, hashlib, importlib.util, io, json, pathlib, unittest, zipfile
from unittest.mock import patch
import release_common as c
spec = importlib.util.spec_from_file_location("reservation", pathlib.Path(__file__).with_name("reserve-tag.py"))
r = importlib.util.module_from_spec(spec)
spec.loader.exec_module(r)

SHA = "a" * 40
def archive(entries):
    stream = io.BytesIO()
    with zipfile.ZipFile(stream, "w") as z:
        for key, data in entries.items():
            info = zipfile.ZipInfo()
            info.filename = key  # Preserve unsafe test names even on Windows.
            z.writestr(info, data)
    return stream.getvalue()

def fixture(source=SHA, bad_manifest=False):
    root = "Cubby-0.5.5/"
    files = {root+"Cubby.exe": b"fixture", root+"SOURCE-COMMIT.txt": source.encode(), root+"Icons/test.ico": b"icon"}
    files[root+"SHA256SUMS.txt"] = ("\n".join(hashlib.sha256(data).hexdigest()+"  "+key[len(root):] for key,data in files.items()) + ("\ninvalid" if bad_manifest else "")).encode()
    package = archive(files)
    manifest = (hashlib.sha256(package).hexdigest()+"  Cubby-0.5.5.zip\n").encode()
    assets = {"Cubby-0.5.5.zip": package, "SHA256SUMS.txt": manifest}
    req = {"version":"0.5.5", "source_sha":SHA, "asset_digests":{n:c.digest(b) for n,b in assets.items()}}
    return archive(assets), req

class Checks(unittest.TestCase):
    def test_valid_two_assets_and_manifest(self):
        data, req = fixture()
        self.assertEqual(set(c.verify_package(data,req)), {"Cubby-0.5.5.zip","SHA256SUMS.txt"})
    def test_inner_digest(self):
        data, req = fixture()
        req["asset_digests"]["SHA256SUMS.txt"] = "sha256:"+"0"*64
        with self.assertRaises(RuntimeError): c.verify_package(data,req)
    def test_source_mismatch(self):
        data, req = fixture("b"*40)
        with self.assertRaises(RuntimeError): c.verify_package(data,req)
    def test_internal_manifest(self):
        data, req = fixture(bad_manifest=True)
        with self.assertRaises(RuntimeError): c.verify_package(data,req)
    def test_outer_manifest(self):
        data, req = fixture()
        with zipfile.ZipFile(io.BytesIO(data)) as z: assets = {n:z.read(n) for n in z.namelist()}
        assets["SHA256SUMS.txt"] = b"bad"
        req["asset_digests"]["SHA256SUMS.txt"] = c.digest(b"bad")
        with self.assertRaises(RuntimeError): c.verify_package(archive(assets),req)
    def test_unexpected_outer(self):
        data, req = fixture()
        with self.assertRaises(RuntimeError): c.verify_package(archive({"../bad":b"x"}),req)
    def test_safe_paths(self):
        for name in ("../bad", "/absolute", "a\\b", "a/./b", "C:/bad"):
            with self.subTest(name=name), zipfile.ZipFile(io.BytesIO(archive({name:b"x"}))) as z:
                with self.assertRaises(RuntimeError): c.safe_names(z)
    def test_duplicate_names(self):
        with zipfile.ZipFile(io.BytesIO(archive({"A":b"1","a":b"2"}))) as z:
            with self.assertRaises(RuntimeError): c.safe_names(z)
    def test_reserve_absent_tag(self):
        with patch.object(r,"api",return_value={"object":{"sha":SHA}}), patch.object(r,"optional",return_value=None), patch.object(r,"source_tag") as verify, patch.object(r,"gh") as post:
            r.reserve("repos/test","0.5.5",SHA)
            post.assert_called_once()
            verify.assert_called_once_with("repos/test","0.5.5",SHA)
    def test_existing_matching_tag(self):
        with patch.object(r,"api",return_value={"object":{"sha":SHA}}), patch.object(r,"optional",side_effect=[None,{"exists":True}]), patch.object(r,"source_tag"), patch.object(r,"gh") as post:
            r.reserve("repos/test","0.5.5",SHA)
            post.assert_not_called()
    def test_main_moved(self):
        with patch.object(r,"api",return_value={"object":{"sha":"b"*40}}), patch.object(r,"gh") as post:
            with self.assertRaises(RuntimeError): r.reserve("repos/test","0.5.5",SHA)
            post.assert_not_called()
    def test_conflicting_tag(self):
        with patch.object(r,"api",return_value={"object":{"sha":SHA}}), patch.object(r,"optional",side_effect=[None,{"exists":True}]), patch.object(r,"source_tag",side_effect=RuntimeError("mismatch")), patch.object(r,"gh") as post:
            with self.assertRaises(RuntimeError): r.reserve("repos/test","0.5.5",SHA)
            post.assert_not_called()
    def test_released_version(self):
        with patch.object(r,"api",return_value={"object":{"sha":SHA}}), patch.object(r,"optional",return_value={"exists":True}), patch.object(r,"gh") as post:
            with self.assertRaises(RuntimeError): r.reserve("repos/test","0.5.5",SHA)
            post.assert_not_called()
    def test_tag_direct_source(self):
        for kind,sha in (("tag",SHA),("commit","b"*40)):
            with patch.object(c,"api",return_value={"ref":"refs/tags/v0.5.5","object":{"type":kind,"sha":sha}}):
                with self.assertRaises(RuntimeError): c.source_tag("repos/test","0.5.5",SHA)
    def test_lookup_errors_closed(self):
        import subprocess
        for code,out in ((1,"HTTP/2.0 403 Forbidden"),(1,"HTTP/2.0 500 Error"),(1,""),(0,"HTTP/2.0 404 Not Found")):
            with patch.object(c.subprocess,"run",return_value=subprocess.CompletedProcess([],code,out,"")):
                with self.assertRaises(RuntimeError): c.optional("anything")
    def test_explicit_404(self):
        import subprocess
        with patch.object(c.subprocess,"run",return_value=subprocess.CompletedProcess([],1,"HTTP/2.0 404 Not Found","")):
            self.assertIsNone(c.optional("anything"))
    def test_acceptance_required(self):
        with self.assertRaises(RuntimeError): c.validate_request({"repository_id":1495425085,"accepted":False})
    def test_candidate_metadata(self):
        req = {"source_sha":SHA,"run_id":1,"artifact_id":2,"workflow_id":3,"artifact_digest":"sha256:"+"0"*64}
        run = {"workflow_id":3,"path":".github/workflows/build.yml","head_sha":SHA,"head_branch":"main","conclusion":"success","status":"completed","name":"Build Cubby","event":"push"}
        names = ("Release infrastructure checks","Compile Cubby","Run isolated checks","Package verified build","Verify actual candidate package","Upload candidate")
        jobs = {"jobs":[{"name":"build","conclusion":"success","steps":[{"name":n,"conclusion":"success"} for n in names]}]}
        art = {"name":"Cubby-release-package","expired":False,"workflow_run":{"id":1,"head_sha":SHA},"digest":req["artifact_digest"]}
        def call(run_data=run, jobs_data=jobs, artifact_data=art):
            with patch.object(c,"api",side_effect=[{"id":3},run_data,jobs_data,artifact_data]):
                return c.candidate("repos/test",req)
        self.assertEqual(call(),art)
        for key,value in (("workflow_id",4),("head_sha","b"*40),("head_branch","other"),("conclusion","failure"),("event","pull_request"),("path",".github/workflows/other.yml")):
            with self.subTest(key=key), self.assertRaises(RuntimeError): call({**run,key:value})
        for key,value in (("expired",True),("digest","sha256:"+"1"*64),("workflow_run",{"id":9,"head_sha":SHA})):
            with self.subTest(key=key), self.assertRaises(RuntimeError): call(artifact_data={**art,key:value})
        broken=copy.deepcopy(jobs)
        broken["jobs"][0]["steps"][2]["conclusion"]="skipped"
        with self.assertRaises(RuntimeError): call(jobs_data=broken)
    def test_repository_identity(self):
        with patch.object(c,"api",return_value={"id":1,"full_name":"dlee0864/Cubby","default_branch":"main"}):
            with self.assertRaises(RuntimeError): c.identity("dlee0864/Cubby")

if __name__ == "__main__":
    unittest.main()
