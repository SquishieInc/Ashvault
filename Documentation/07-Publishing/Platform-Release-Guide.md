# Platform and Release Guide

| Field | Value |
|---|---|
| Document ID | DOC-18 |
| Document title | Platform and Release Guide |
| Project | Ashvault |
| Studio | SquishieInc (repository/development identity); Dreadkiln Games intended public brand, DEC-003 pending |
| Version | V1.0.0 |
| Status | Approved |
| Created | 2026-12-17 |
| Last reviewed | 2026-12-17 |
| Owner | Publishing Consultant |
| Approval | Formally approved — Christian Martin, 2026-12-17 (D0 documentation baseline only) |
| Dependencies | [DOC-06](../02-Technical/Save-Persistence.md) V1.0.0 Approved; [DOC-07](../02-Technical/Performance.md) V1.0.0 Approved; [DOC-12](../03-Creative/Accessibility.md) V1.0.0 Approved; [DOC-16](../06-Quality-Assurance/QA-Strategy.md) V1.0.0 Approved; [DOC-19](Legal-Privacy-Licensing.md) V1.0.0 Approved |
| Applicable milestones | P0, P4 |

> Approved V1.0.0 documentation baseline. Directed = explicit user instruction; Baseline = source-confirmed or documented prototype, not runtime acceptance; Proposed = recommendation requiring separate approval. Document approval does not approve unresolved decisions or certify runtime implementation. See [source reconciliation](../00-Project/Source-Register.md) and [decisions](../00-Project/Decision-Register.md).

## Platforms and verified constraints
User-directed Windows, macOS, Steam distribution and iOS/iPadOS, premium no IAP/ads; actual build targets, OS minimum and device specs not accepted (DEC-010/012). Root Unity 6000.6.7f1, URP, source scene; no build/profile changes now.
| Platform | Proposed build/distribution procedure | Acceptance |
|---|---|---|
| Windows | Windows x64 standalone, Steam depot; validate IL2CPP vs Mono decision, shader/DirectX, window/fullscreen, controller; installer/depot package | clean install, launch/relaunch/update, no dev files or path assumptions; representative GPU/OS |
| macOS | Apple Silicon native; Intel/universal TBD; sign/notarise appropriate distribution using current Apple guidance, validate Steam launch and permissions | actual supported Mac(s), controller/display resolution, Gatekeeper and clean uninstall/reinstall |
| Steam | create app/partner account under confirmed legal identity; app/depot IDs, store page and build separate; private beta branch, reviewed content survey, upload via SteamPipe, review & release | Steam client install, offline behaviour supported and documented, correct depot by OS, store metadata truthful |
| iOS/iPadOS | Unity iOS build export to Xcode on Mac; IL2CPP ARM64 proposal; landscape and safe areas, touch/controller, bundle ID, cert/profile, signing, archive, TestFlight and App Store Connect | physical iPhone/iPad clean install/update, resume/interruption, GPU/memory/thermal, privacy metadata and age questionnaire |

Sources reviewed 17 Dec 2026: [Apple upcoming requirements](https://developer.apple.com/support/upcoming-requirements/) currently states Xcode 26+ with iOS/iPadOS 26 SDK and deployment target iOS 13+ since September 2026; this is submission floor, not Ashvault support promise. Recheck compatibility of exact Unity editor/Xcode and SDK at build gate; use tested higher minimum if required. [App Review](https://developer.apple.com/app-store/review/guidelines/) and [age rating](https://developer.apple.com/help/app-store-connect/manage-app-information/set-an-app-age-rating) require content/privacy review. [Steam Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding) describes first-release timing including 30-day fee wait and two-week coming-soon page; [Steam Direct fee](https://partner.steamgames.com/doc/gettingstarted/appfee) lists US$100 per app credit, recoup rules; reverify before scheduling/payment. No account actions authorised.
## Build and release workflow
Record approved editor, toolchain, platform, flavour (dev/QA/release), build hash, commit and content/schema versions. Proposed SemVer game version separate from docs; increment platform-specific monotonically increasing build number; reserve unique bundle/app identifier after brand review, no signing credentials in Git/logs. Separate development instrumentation from release, no Editor QA assembly included. 
P4: smoke signed build, all regression and device evidence, actual rights and privacy audit, content rating and store screenshot/video match game. Create RC tag only after accepted evidence. Test upgrade from prior supported save and future schema protection; previous stable build kept in private depot/local archive. Rollback on crash/data loss/core regression with compatibility guard; iOS rollback may require replacement corrective submission, not instant store downgrade. No rollback that overwrites newer saves; keep backups and release support notice. 
Store price/launch timing pending. Platform-specific accessibility input labels and truthful supported systems. Checklist in Release Checklist. Release only with explicit owner authorisation, no automatic publish.

## Requirements and acceptance mapping
| Requirement ID | Classification | Milestone | Requirement | Verification / acceptance |
|---|---|---|---|---|
| PUB-REQ-001 | Directed | P4 | Build and test signed supported desktop/Steam and iOS/iPadOS deliverables on actual devices; no unsupported claim. | RC manifest, device tests, store review evidence. |
| PUB-REQ-002 | Proposed | P4 | Version/signing/release channels and rollback preserve compatible saves and prior stable build. | Install/update/recovery test and release checklist. |

Traceability: [Requirements Traceability Matrix](../06-Quality-Assurance/Traceability-Matrix.md).

## Revision history
| Version | Date | Change | Approval |
|---|---|---|---|
| V1.0.0 | 2026-12-17 | Initial Ashvault documentation baseline; reviewed existing source and roadmap; no production changes | Pending |
| V1.0.0 | 2026-12-17 | Approval recorded; reviewed content retained; individual proposals and open decisions remain subject to separate approval | Approved — Christian Martin |
