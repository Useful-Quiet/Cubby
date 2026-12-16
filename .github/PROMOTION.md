# Cubby accepted-artifact promotion

Build once with an explicit release-request or manual dispatch. Freeze main until the build and tag-reservation jobs complete. This workflow uploads Cubby-release-package (exactly Cubby-X.Y.Z.zip and SHA256SUMS.txt), then reserves vX.Y.Z at that source. Reservation never publishes. An existing matching lightweight tag is acceptable; a conflicting tag, existing release or moved main fails. If HEAD moves during the final API race, the job fails and any newly created source tag is left for inspection, never moved/deleted.

After the owner installs and accepts that exact package, prepare a separate .github/publish-request.json commit on main with:
- repository_id: 1495425085
- accepted: true and accepted_by: owner identity (record actual approval; never infer)
- version: X.Y.Z and source_sha: exact 40-character accepted candidate SHA
- workflow_id, run_id, artifact_id: numeric expected Build Cubby workflow/run/artifact IDs
- artifact_digest: sha256:<outer artifact archive digest from GitHub>
- asset_digests: map with exactly Cubby-X.Y.Z.zip and SHA256SUMS.txt, each sha256:<digest>
- notes: version-specific release text reviewed for this version

There is deliberately no live publish request until installed acceptance. Publication does not compile or repack. It verifies the run and successful required steps, artifact metadata/expiration, outer archive digest, both asset digests, checksum consistency, exact package root and source marker, and the existing direct lightweight tag before and after uploading. Both published sizes/digests and latest stable state are verified. A failed/partial publication stops; inspect before recovery, never overwrite assets.

Tag failure recovery: inspect the exact candidate SHA, run, artifact, main HEAD and any existing tag. If the token cannot reserve a historical tag, the owner may create only the absent exact lightweight tag using authenticated gh api POST repos/OWNER/Cubby/git/refs with ref=refs/tags/vX.Y.Z and sha=accepted SHA. Verify it independently before promotion. Do not add credentials or broaden repository permissions. Rejected reserved candidates require a new version; do not move/delete tags automatically.

Shared contract: https://github.com/Useful-Quiet/Standards/blob/main/PROMOTION.md
