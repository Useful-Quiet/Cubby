# Cubby — current project context

Current checkpoint: step 16 PASSED and closed on 2026-12-16 Central. Owner confirms a real updater-driven 0.5.6-to-0.5.7 upgrade, running version 0.5.7, everything preserved and a subsequent Check for updates reporting latest. Destination build/reservation/promotion evidence is recorded below. No further migration-validation release needed. Ready for framework-chat step 17; unrelated feature work requires its normal scope approval.

GitHub is the persistent source of truth. Start each cycle with [AGENTS.md](AGENTS.md) and the [shared instructions](https://github.com/Useful-Quiet/Standards/blob/main/AGENTS.md); retrieve other guidance and source selectively. Maintain this document and CHANGELOG.md with each cycle. Do not store chat transcripts or personal data.

## Repository migration — 2026-12-16 Central
Owner confirmed installed 0.5.5 Check for updates reported latest before transfer, then manually transferred ownership to **[Useful-Quiet/Cubby](https://github.com/Useful-Quiet/Cubby)**. Coordinator verified unchanged public repository ID 1495425085, pre-transfer main 78fd498aa391d61f404663f930e99279abcbb8e3, all 6 release IDs/12 asset fingerprints and 6 lightweight tag targets against private Standards inventory. Legacy repository/release lookups return permanent redirects by stable ID; canonical latest stable [v0.5.5](https://github.com/Useful-Quiet/Cubby/releases/tag/v0.5.5) retains both asset IDs, sizes and digests. Admin/push access retained, both Actions workflows active, all 8 historical runs completed, accepted candidate artifact 16965094329 unexpired. No application rebuild, binary rehash or post-transfer Windows test performed in this coordinator review.

**Historical step 16 handoff (completed; see closure below).** Verify installed 0.5.5 after transfer (displayed version, settings, folders, shortcut preservation/restoration, safe recovery and updater check). Cubby 0.5.5 sets User-Agent/Accept once on reused WebClient; source-side check worked per owner, but Tempo 0.2.5 showed HTTP 403 with a similar pattern. Evaluate per-request header correction and regression tests for successive requests under a narrowly scoped owner-approved newer migration-validation candidate, e.g. 0.5.6; preserve security/data/recovery contracts. Verify actual destination Actions build/tests/package/reservation, explicit installed acceptance and exact artifact promotion; then demonstrate real newer-version upgrade from 0.5.5 with settings, Cubbies, shortcuts and recovery records preserved, and verify latest check. If 0.5.5 update fails, use approved verified manual upgrade without uninstalling, then validate the corrected updater with a subsequent minimal release, as in Tempo. Do not claim same-version check proves download/install. Report evidence in PROJECT.md and CHANGELOG.md to framework chat. Defer unrelated features until step 16 passes.

## Step 16 — 0.5.6 migration-validation candidate

Scope: apply Tempo's proven per-request User-Agent/Accept correction to Cubby's actual HttpWebRequest creation; retain 20-second timeout and all existing identity, authorized-path, digest, size, executable-version, confirmation and staging checks. Add successive-request regression probes for identity, release metadata and package URLs, plus newer-version selection from 0.5.5. No installer, shortcut/recovery, data-path, UI or unrelated feature changes. Proposed/implemented under the owner's instruction to proceed with step 16; installed acceptance is required separately before publication.

Baseline: canonical main 3c2d8cc58505299e78fe74ded8c7f107a7d7ad94, latest stable/installed baseline 0.5.5. Tempo review: current GitHubUpdater.Client applies UserAgent and Accept inside GetWebRequest rather than assigning WebClient.Headers once; tests probe successive actual HttpWebRequest objects. Cubby had the older once-per-client pattern. This establishes a relevant correction, not an observed Cubby 403. Owner subsequently supplied a screenshot of installed 0.5.5 returning HTTP (403) Forbidden after transfer (the accompanying text called it 404; the screenshot is authoritative for the displayed error). Do not claim 0.5.5 completed an update. Data retention/restoration observations remain to be confirmed during candidate acceptance.

Preparation validation: source review only. Local command execution failed at process startup (CreateProcessWithLogonW error 1920); no local compilation/tests or desktop inspection claimed. One explicit candidate-only release-request on main successfully exercised destination Windows compilation, existing and new regression tests, actual package/manifest/source verification, immutable artifact upload and guarded source-tag reservation. No publish request change; latest release remains 0.5.5. Exact candidate installed acceptance remains pending.

Owner has accepted the installed 0.5.6 recovery. Publish its exact artifact, then use corrected 0.5.6 to install the subsequent accepted/published 0.5.7 and verify version, preserved data and latest check. Do not retry broken 0.5.5 as the successful updater baseline. 0.5.5 failed with observed 403; owner explicitly approved verified manual 0.5.6 recovery without uninstalling, then a minimal 0.5.7 to prove the corrected updater. Installed acceptance is still required before publishing each artifact. Same-version checks and fixture tests do not close step 16. Defer unrelated work.


### Step 16 candidate evidence — 2026-12-16 Central

| Evidence | Result |
| --- | --- |
| Source / reserved lightweight tag | `3f084fe339723a050c412c1d1d07315851bdd60e`; v0.5.6 independently verified at that exact commit |
| Destination Actions | [Run 49941744184](https://github.com/Useful-Quiet/Cubby/actions/runs/49941744184): build and reserve-tag jobs succeeded |
| Automated checks | Compilation; 19 release infrastructure tests, 36 shortcut/recovery checks and 160 folder/updater checks (215 total), including nine successive-request header/timeout probes and newer-than-0.5.5 metadata selection |
| Real package validation | Complete checksum manifest, source marker and archive shape verified before upload |
| Candidate artifact | [17065930345](https://github.com/Useful-Quiet/Cubby/actions/runs/49941744184/artifacts/17065930345), Cubby-release-package; 9,677,209 bytes; unexpired, expires 2027-03-17 UTC |
| Outer artifact SHA-256 | `7bc45f41e0a83a58dfe64bfbde1066deaaf59278188ef48b834a04e260d47992` |
| Cubby-0.5.6.zip SHA-256 | `a3c17d7b584af8c5c1ff31902141b6cc521c72965eaa2d6239cced540c09ad8c` |
| SHA256SUMS.txt SHA-256 | `f221392110df570ced1df4e529c8a82d277d688e56a81e3523e3619b164195a8` |
| Acceptance / publication | 0.5.6 installed recovery confirmed and published; 0.5.7 built and reserved, installed acceptance/publication pending |

Verified changed paths are only updater header application, version metadata, focused tests, release request/notes and documentation. No installer, managed shortcut, recovery or data implementation changes. Automated HTTP probes inspect actual request objects without sending external network traffic; they do not establish installed updater success.

Historical next action at the 0.5.6 candidate checkpoint: install that exact verified 0.5.6 candidate without uninstalling, confirm running 0.5.6, successful Check for updates, retained settings/Cubbies/shortcuts/recovery, and explicitly accept publication. Then execute the already-approved sequence: exact-artifact 0.5.6 promotion; minimal 0.5.7 candidate and separate installed acceptance; publish its exact artifact; prove 0.5.6-to-0.5.7 download/install and subsequent latest check with preservation of application data and recovery. Keep a verified 0.5.6 installer for switching back before the final updater test. No extra scope approvals needed for that defined sequence; publication still requires acceptance. Step 16 remains open; unrelated features deferred.

## Verified pre-transfer state — 2026-12-15

| Item | Evidence / status |
| --- | --- |
| Application source | 0.5.5 candidate at `b787566d42e5b7eeb24269bf91c730c7616ca41d`; reserved lightweight tag v0.5.5. Latest published release is 0.5.5. Application baseline: [5a7f3c1](https://github.com/dlee0864/Cubby/commit/5a7f3c10eccbde00c23bcb5c15f20ae3956f336c). Subsequent framework integration is documentation only. |
| Published release | [v0.5.5](https://github.com/dlee0864/Cubby/releases/tag/v0.5.5), latest stable; exact accepted ZIP and SHA256SUMS.txt verified after publication. |
| Compilation and automated checks | [Candidate run 49724693903](https://github.com/dlee0864/Cubby/actions/runs/49724693903) passed compilation, 19 release infrastructure tests, 36 shortcut/recovery and 150 folder/updater checks (205 total), real package verification, upload and tag reservation. |
| Installed version | David reports 0.5.5 installed. Installation is owner-reported; installed binary hash and individual acceptance observations have not been independently verified. |
| Owner acceptance | David explicitly approved 0.5.4 on 2026-12-15. Individual observations were not supplied. David reports installed 0.5.5 settings, folders, shortcut moves and recovery working correctly, and explicitly approves publication. |

Current 0.5.5 release ZIP SHA-256: `c1a0c343552cf74f1c6ca4e4ebf0da36c9a6cc1ac4046c8bb7c8b1804e3f96ee`. The 0.5.4 ZIP remains unchanged: `b7535d2acc9ad58ccf8c431bfbdb42e08c1dfd1f0d69a9daa8d7ea794f626cd9`.
Published history includes 0.1.0, 0.2.0, 0.3.0, 0.5.3, 0.5.4 and 0.5.5. Intermediate changelog versions describe development stages, not necessarily separate published releases. The 0.5.3 ZIP digest remains unchanged from its original publication.

## Product and preserved decisions

Windows 11 desktop app folders derived from Prysm Folder by Peteboii (MIT). Preserve both Peteboii and David Lee copyright notices, upstream attribution and compatibility. [README.md](README.md) contains installation/data/recovery/update contracts; [CHANGELOG.md](CHANGELOG.md) contains feature history; [NOTICE.md](NOTICE.md) records provenance (supplied upstream source identified as 1.3.3; exact upstream commit not established).

- Managed shortcuts, verified desktop drag/move and restoration, durable deletion recovery, per-folder resizing, independent tile/grid controls, embedded custom/category artwork, manual verified updates, running-version indicator and Move to Desktop remain in scope.
- Shortcut preservation is critical: verify independent copies and persisted state before consuming desktop originals; retain backups and conflicting files. Removing a folder entry is distinct from deleting its target. Uninstall restoration must verify success before cleanup.
- 0.5.4 temporarily supports solid appearance only. `Theme.GlassAvailable = false` gates the retained glass renderer. `Settings.ResolveGlass` writes Glass=0 and retains an existing previous choice once in GlassBeforeSolidMigration. Other preferences are not reset. Do not re-enable glass without approval and light/dark wallpaper validation.
- Approved category artwork uses matte Deep Olive with Sage, Ochre, Rust and Sand. Preserve assets and verify their exact colors before reuse. Runtime UI still follows Windows light/dark palettes with its existing blue accent; the shared brand palette is not authorization to recolor existing UI.
- Migration initiative authorizes compatibility with `dlee0864/Cubby` and `Useful-Quiet/Cubby` only; no ownership transfer. Preserve public releases, settings/data locations and recovery contracts.

## Development and release contract

Candidate builds and publication are separate. Build Cubby runs only for an explicit .github/release-request.txt change on main or manual dispatch, with read-only build permissions. It runs the existing Windows compilation and shortcut/folder/updater tests plus offline release infrastructure tests, then uploads Cubby-release-package with exactly Cubby-X.Y.Z.zip and SHA256SUMS.txt. It never publishes.

After successful packaging/upload, the separate reservation job uses contents:write only to reserve an absent lightweight version tag at the exact candidate SHA, requiring repository ID 1495425085 and unchanged main HEAD before and after reservation. Existing matching tags are accepted; conflicts, existing releases or lookup failures stop. No tag-triggered build, overwrite or automatic deletion. A reserved tag is a public source reference, not installed acceptance or a release. If a candidate is rejected after reservation, increment its version; never move the tag.

Publication requires explicit owner acceptance and a separate .github/publish-request.json commit on main. Only the publisher gets contents:write/actions:read; it uses the existing GITHUB_TOKEN, no additional credentials. The request records repository ID, accepted source SHA, workflow/run/artifact IDs, outer archive digest, both asset digests, version, acceptance and release notes. It verifies the successful expected main-branch workflow and required checks, artifact association/expiration, exact tag, outer and inner digests, package root, full internal manifest and SOURCE-COMMIT.txt. It publishes those bytes with --verify-tag without rebuilding, then verifies both release assets, latest-stable state and tag. Lookup failures fail closed except explicit 404; partial/existing releases stop for inspection.

Documentation-only changes do not change build/publish requests, versions or tags. Preserve existing releases, attribution, recovery and all data paths. Unsigned packages and fixture checks do not establish installed Windows acceptance. See .github/PROMOTION.md for request fields and recovery.

## Migration compatibility cycle — 2026-12-15

0.5.4 acceptance gate completed by explicit owner approval. No independent installed observations were available in this Linux workspace. Candidate 0.5.5 changes only updater routing/validation, regression fixtures, version-specific release notes and supporting workflow/docs. No installer, data, managed shortcut or recovery implementation changes.

Reference audit at baseline `975ec4f54984bdfdf2e396fe6f62bb3ca1d4965e` (all tracked files including hidden workflow files):

| Reference | Disposition |
| --- | --- |
| GitHubUpdater.cs old API and download prefix | Resolve stable repository ID 1495425085; require matching ID and one of the two exact authorized full names. Use current owner's endpoint and accept only the two authorized HTTPS asset prefixes. |
| FolderFeatureTests.cs old-owner fixtures | Retain legacy fixtures and add destination, identity mismatch, URL authority/path, malformed digest/size/version and executable-version mismatch cases. Existing staging/checksum and recovery tests retained. |
| README.md update contract | Document both authorized locations and manual-upgrade limitation. |
| PROJECT.md release/commit/run links; CHANGELOG.md and NOTICE.md historical owner | Retain historical evidence and attribution. |
| AGENTS.md/shared standards URLs; README.md/NOTICE.md upstream URLs | Retain Useful Quiet standards and Peteboii upstream links. |
| Cubby.cs generic github.com sample shortcuts | Retain sample website references; no repository dependency. |
| build.yml publication repository | Already uses github.repository; release notes now selected by version, missing notes fail closed. |

Validation: [candidate run 49486395356](https://github.com/dlee0864/Cubby/actions/runs/49486395356) succeeded for source `763f1e4634a93c51f49f50d4975c371ca37073d9`: Windows compilation, 36 shortcut/recovery checks and 150 folder/updater checks (186 total), packaging and artifact upload passed; release job skipped. [Candidate artifact](https://github.com/dlee0864/Cubby/actions/runs/49486395356/artifacts/16853648489) is Cubby-release-package (artifact ZIP SHA-256 `40afe8273d35e02b9e45735b0daa03a627695d8652630cb9e2167e268dc10965`). Initial run 49486232809 failed compilation because numeric-to-string concatenation cannot initialize a C# const; fixed with static readonly before the successful run. Tests were skipped on that failed run. Source diff checks passed. No local Windows execution was possible in Linux. Independently downloaded and hashed the existing 0.5.4 ZIP: size 9,663,953, SHA-256 matches the recorded digest; no asset replaced. Latest published baseline remains unchanged.

Owner approval covers 0.5.4. David now reports 0.5.5 installed; installed-app acceptance and publication approval are now explicit. Candidate tests use fixtures and do not establish settings preservation or live Explorer recovery. PR #1 subsequently merged for this infrastructure cycle; the candidate below supersedes its earlier artifact. This evidence-only update does not trigger another build.

Historical next action at that checkpoint was 0.5.5 publication; publication and installed acceptance completed below. Destination collision, organization Actions policy/access and transfer checkpoints remain coordinator gates; actual post-transfer newer-version installation is mandatory. No ownership transfer performed.

## Artifact promotion infrastructure validation — 2026-12-15

Adapted Tempo's validated promotion implementation to Cubby's two-asset package and complete internal checksum manifest. [PR #1](https://github.com/dlee0864/Cubby/pull/1) merged. No application version bump beyond the already authorized 0.5.5 candidate; updater/security, installation, shortcut/recovery code and storage are unchanged by the infrastructure work.

| Evidence | Result |
| --- | --- |
| Exact candidate source / source tag | `b787566d42e5b7eeb24269bf91c730c7616ca41d`; lightweight `v0.5.5` independently verified pointing directly to that commit |
| Expected workflow / successful run | Build Cubby, workflow ID 454467826; [run 49724693903](https://github.com/dlee0864/Cubby/actions/runs/49724693903), main push |
| Windows validation | Compilation; 19 offline infrastructure tests; 36 shortcut/recovery checks; 150 folder/updater checks: 205 total passed |
| Actual package validation | Complete internal manifest, outer checksum file, safe archive names/root and SOURCE-COMMIT.txt verified before upload |
| Artifact | [Cubby-release-package, ID 16965094329](https://github.com/dlee0864/Cubby/actions/runs/49724693903/artifacts/16965094329), 9,672,767 bytes; expires 2027-03-16 UTC |
| Outer artifact SHA-256 | `63880f6e19558c97a5363820bc6e62adb04d8e310b993debf420902caf086768` |
| Cubby-0.5.5.zip SHA-256 | `c1a0c343552cf74f1c6ca4e4ebf0da36c9a6cc1ac4046c8bb7c8b1804e3f96ee` |
| SHA256SUMS.txt SHA-256 | `a862bb5076f688123d3c9b20e33b0211bdc97cdebac6ea38f6007a33343e0a13` |
| Automatic tag reservation | Succeeded in job 153176646414 after build/package/upload. Repository identity and unchanged main HEAD checked; tag verified independently via GitHub API before this documentation update |
| Publication | [Run 49726746495](https://github.com/dlee0864/Cubby/actions/runs/49726746495) succeeded; latest stable v0.5.5 contains the exact two accepted assets. No recompilation, tag movement or existing-release replacement. |
| Installed acceptance | 0.5.4 approval retained. David reports 0.5.5 installed; installed behavior confirmed working and publication explicitly approved; exact artifact published successfully |

Initial runs 49724389725 and 49724515461 stopped at an unsafe-path regression fixture on Windows: Python normalized names while writing and reading ZIP metadata. Strengthened verification to reject original names that were normalized or truncated, preserved raw fixture paths, and added verification of the actual package before upload. Compilation, packaging and reservation were skipped on both failed runs; no tags/releases created by those runs. The corrected run succeeded without suppressing failures. Before reservation there was no v0.5.5 tag; no existing tag or release was moved/replaced.

Automatic tag reservation is now live-validated for this approved real Cubby candidate. Offline tests cover missing/matching/conflicting tags, released versions, moved HEAD, unauthorized identity, failed/skipped/mismatched workflow metadata, expired/mismatched artifact metadata, non-404 lookup failures, unsafe/duplicate paths, wrong digests/manifests/source and missing acceptance. Publication code is adapted and regression-checked; Installed acceptance and live exact-artifact publication are complete. Preserve the exact reserved source and candidate artifact: if rejected, use a new version rather than moving the tag.

No repository settings/permissions changed, no additional credentials, no ownership transfer or agent-performed app installation/private data changes. Only the reservation job gets contents:write; only publication gets contents:write/actions:read; build/default permissions stay read-only. Final evidence/README edits do not touch any request or trigger another build.

## 0.5.5 publication request

David confirmed the installed candidate is working correctly and explicitly approved 0.5.5 publication. The request identifies source b787566d42e5b7eeb24269bf91c730c7616ca41d, successful candidate run 49724693903, artifact 16965094329 and the previously verified outer/both inner digests. Prepublication checks reconfirmed the exact lightweight tag, successful required candidate checks, unexpired associated artifact and absence of an existing 0.5.5 release. Publication completed through the separate publisher without rebuilding; evidence follows. No repository transfer.

## 0.5.5 verified publication

[Publication run 49726746495](https://github.com/dlee0864/Cubby/actions/runs/49726746495), workflow Publish accepted Cubby artifact, completed successfully from request commit `f42c1652b75100a745d8dbd1eab05030585ab27c`. Job 153183005973 verified the successful candidate, artifact association/expiration, outer digest, both asset digests, internal checksum manifest/source marker, exact source tag and published release. Its steps contain no compilation or packaging.

Independent GitHub API verification confirmed release ID 484309840 is latest stable v0.5.5 (not draft/prerelease), containing exactly:
- Cubby-0.5.5.zip: 9,672,025 bytes, SHA-256 `c1a0c343552cf74f1c6ca4e4ebf0da36c9a6cc1ac4046c8bb7c8b1804e3f96ee`.
- SHA256SUMS.txt: 83 bytes, SHA-256 `a862bb5076f688123d3c9b20e33b0211bdc97cdebac6ea38f6007a33343e0a13`.

Both digests match the explicitly accepted artifact's assets. Lightweight v0.5.5 still points directly to accepted source `b787566d42e5b7eeb24269bf91c730c7616ca41d`. Existing v0.5.4 release assets retain their original sizes/digests. Owner-reported settings, folders, shortcut moves and recovery work correctly. No repository ownership, permissions, credentials or application data changed.

At the publication checkpoint the compatibility-release gate was complete. The subsequent owner transfer and coordinator verification are recorded above; actual newer-version update validation remains pending.

## 0.5.6 acceptance and publication request

Owner reports installed 0.5.6 resolved HTTP 403 and instructed proceeding in response to the candidate acceptance/publication handoff. Treat this as installed acceptance and publication authorization, without inventing separate settings/recovery observations. Request promotes exact source 3f084fe339723a050c412c1d1d07315851bdd60e from run 49941744184/artifact 17065930345 with recorded outer and both asset digests. No rebuild. Proceed next with the approved minimal 0.5.7 candidate; obtain its installed acceptance before publication, then test a real 0.5.6-to-0.5.7 update and explicit preservation/latest checks. Step 16 remains open.

## 0.5.6 verified publication / 0.5.7 candidate

[Publication run 49942463966](https://github.com/Useful-Quiet/Cubby/actions/runs/49942463966) succeeded without recompilation. Independent API verification: latest stable v0.5.6, release ID 485655339; Cubby-0.5.6.zip 9,676,385 bytes, SHA-256 a3c17d7b584af8c5c1ff31902141b6cc521c72965eaa2d6239cced540c09ad8c; SHA256SUMS.txt 83 bytes, SHA-256 f221392110df570ced1df4e529c8a82d277d688e56a81e3523e3619b164195a8. Both match accepted artifact 17065930345. Exact lightweight tag remains at accepted source 3f084fe339723a050c412c1d1d07315851bdd60e. Owner confirms 403 resolved; no separate data/recovery observations asserted.

0.5.7 is the already-approved minimal final migration candidate: application change is assembly/file version only; retain 0.5.6 per-request headers, updater security, installer, data, shortcuts and recovery. Add an explicit newer-than-0.5.6 metadata regression case. One explicit candidate-only request exercises destination build/tests/package/reservation. No publication request change; 0.5.7 requires installed acceptance before promotion. After that acceptance/publication, return to verified 0.5.6 without uninstalling, then use Check for updates to install 0.5.7. Confirm running version, settings/Cubbies/managed shortcuts/recovery and subsequent latest result. Step 16 remains open; unrelated features deferred.

## 0.5.7 candidate validation — 2026-12-16 Central

[Destination run 49942692480](https://github.com/Useful-Quiet/Cubby/actions/runs/49942692480) passed compilation, 19 release infrastructure tests, 36 shortcut/recovery checks and 161 folder/updater checks (216 total). Real package verification, source manifest, artifact upload and guarded reservation succeeded. Independently verified lightweight v0.5.7 points directly to candidate source 1fe014985f9b627320ad0a184bc6cb5751326510. Compared changed paths: application code differs from 0.5.6 only in two assembly/file version attributes, with one added metadata regression and supporting release/docs changes. Updater/installer/data/recovery behavior unchanged.

| Accepted-artifact promotion field | Candidate evidence (not yet accepted) |
| --- | --- |
| Repository / workflow IDs | 1495425085 / 454467826 |
| Run / artifact IDs | 49942692480 / 17064894189 |
| Source SHA | 1fe014985f9b627320ad0a184bc6cb5751326510 |
| Artifact | [Cubby-release-package](https://github.com/Useful-Quiet/Cubby/actions/runs/49942692480/artifacts/17064894189), 9,679,054 bytes; unexpired, expires 2027-03-17 UTC |
| Outer artifact SHA-256 | 5585d85019ffd24947734e26f530f382844936c56c72e8c7541a7a615303db8b |
| Cubby-0.5.7.zip SHA-256 | f2891ff5b77e32d1ea3075b1bddc494b1ec9ff92f6aaa1b3a8fa95b8f59f63b8 |
| SHA256SUMS.txt SHA-256 | 52312c17c92f9b318fe7da353435dd28e5af1f98c74a4b94a0fe38d60f4b4719 |

Next: owner manually installs this 0.5.7 candidate without uninstalling, verifies displayed version, update check, retained settings/Cubbies/shortcuts/recovery and gives installed acceptance/publication approval. After exact-artifact publication, use the retained verified 0.5.6 installer to return to the corrected older version without uninstalling, then run Check for updates to install 0.5.7 and explicitly confirm data/recovery preservation and subsequent latest check. These owner observations are still pending. Same-version checks do not close migration. No further build, credentials, access changes, ownership operations or unrelated features.

## 0.5.7 owner acceptance / publication request

Owner reports installed candidate 0.5.7 looks good and instructs proceeding in response to the installed-acceptance/publication handoff. This is installed acceptance and publication approval; separate preservation and real updater-path observations remain pending. Request promotes exact source 1fe014985f9b627320ad0a184bc6cb5751326510 from run 49942692480 and unexpired artifact 17064894189 with recorded outer/both asset digests. Exact direct lightweight tag and absence of existing release rechecked. No rebuild. After publication, owner returns to verified 0.5.6 without uninstalling and uses Check for updates to install 0.5.7; obtain explicit displayed-version, settings/Cubbies/shortcuts/recovery and subsequent latest-check results before closing step 16.

## 0.5.7 exact-artifact publication — 2026-12-16 Central

[Publication run 49943537013](https://github.com/Useful-Quiet/Cubby/actions/runs/49943537013) succeeded from request commit 5f26ef64d8060b2cf449508e9f58cc0d547cbe6b. Job 153937387835 verified the accepted candidate and published unchanged assets; no compilation or packaging steps. Independent GitHub API verification confirmed latest stable release v0.5.7, ID 485660286, not draft/prerelease, exactly two assets:

- Cubby-0.5.7.zip: 9,678,224 bytes; SHA-256 f2891ff5b77e32d1ea3075b1bddc494b1ec9ff92f6aaa1b3a8fa95b8f59f63b8.
- SHA256SUMS.txt: 83 bytes; SHA-256 52312c17c92f9b318fe7da353435dd28e5af1f98c74a4b94a0fe38d60f4b4719.

Both match accepted artifact 17064894189. Lightweight v0.5.7 still directly references source 1fe014985f9b627320ad0a184bc6cb5751326510. Existing v0.5.6 assets retain their verified sizes/digests and remain available as the corrected older test baseline. No credentials/permissions/data changes or ownership operations. Final real update remains pending: install verified 0.5.6 without uninstalling, invoke Check for updates to install published 0.5.7, then explicitly verify running version, preserved settings/Cubbies/managed shortcuts/recovery records and subsequent latest check. Do not close step 16 on the manual installation or same-version result. No further release/build is needed if this test passes.

## Step 16 closed — 2026-12-16 Central

**Passed.** David explicitly confirms the update from installed 0.5.6 to published 0.5.7 worked, Cubby displays 0.5.7, everything was preserved, and a subsequent Check for updates reports the latest version. This answers the requested settings, Cubbies, managed-shortcut and recovery-record preservation checks. Evidence is owner-reported installed Windows validation, not independent desktop observation. It establishes a real newer-version download/install path, rather than only a manual install or same-version check.

Completed evidence:
- 0.5.5 produced observed HTTP 403 after transfer. Approved verified manual 0.5.6 recovery resolved it. Retain this limitation: affected 0.5.5 clients need the verified manual upgrade without uninstalling; do not claim 0.5.5 updated successfully.
- Destination 0.5.6 candidate run 49941744184 passed compilation, 215 checks, actual package verification/upload and exact-source reservation. Accepted exact-artifact promotion run 49942463966 succeeded.
- Destination 0.5.7 candidate run 49942692480 passed compilation, 216 checks, actual package verification/upload and exact-source reservation. Accepted exact-artifact promotion run 49943537013 succeeded without recompilation. Published digests and source tag match accepted evidence above.
- Corrected installed 0.5.6 updater successfully installed 0.5.7, retaining application data and reporting latest afterward.

Earlier pending/next-action language records historical checkpoints and is superseded by this closure. PROJECT.md, CHANGELOG.md and shared MIGRATION.md now report step 16 passed. No new build, release, version, tag, permission change or ownership action for closure. No further migration-validation release is required. Framework chat may proceed with step 17 final initiative review using this evidence; new features remain subject to normal scope approval.
