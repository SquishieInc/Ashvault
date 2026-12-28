# Requirements traceability matrix

V1.0.0 · Approved baseline · 2026-12-17 · owner QA · approved by Christian Martin (2026-12-17); individual design/implementation decisions remain pending. IDs permanent. Each row links the authoritative requirement and anticipated implementation location (not claims of completion), verification test ID and acceptance evidence path. All production Unity/manual tests NOT RUN; P0 source-only subtests recorded below; D0 structural checks separately recorded; no accepted implementation inferred. Approved explicit user scope remains directed; engineering proposals require approval. Update row with exact file/test method and evidence commit as implemented. Evidence folder [Test-Evidence](Test-Evidence/README.md).

| Requirement ID | Authority | Classification | Gate | Implementation location/status | Test ID | Evidence / status |
|---|---|---|---|---|---|---|
| CON-REQ-001 | [DOC-01](../00-Project/Game-Concept.md) | Directed | P0–P4 | Project scope and store positioning; verify/plan | T-CON-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| CON-REQ-002 | [DOC-01](../00-Project/Game-Concept.md) | Directed | P4 | Project scope and store positioning; verify/plan | T-CON-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-001 | [DOC-02](../01-Design/GDD.md) | Directed | P1–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-002 | [DOC-02](../01-Design/GDD.md) | Baseline + directed | P1–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-003 | [DOC-02](../01-Design/GDD.md) | Directed | P1–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-004 | [DOC-02](../01-Design/GDD.md) | Directed | P1–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-005 | [DOC-02](../01-Design/GDD.md) | Directed | P1 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-005 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-006 | [DOC-02](../01-Design/GDD.md) | Directed | P2–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-006 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-007 | [DOC-02](../01-Design/GDD.md) | Directed | P2 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-007 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GDD-REQ-008 | [DOC-02](../01-Design/GDD.md) | Proposed | P1–P4 | GameTypes/AshPlayer/AshGame/EnemyAI/Projectile + maps; proposed expansion; verify/plan | T-GDD-REQ-008 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MKT-REQ-001 | [DOC-03](../00-Project/Market-Research.md) | Proposed | P3–P4 | Market research / store materials (planned); verify/plan | T-MKT-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| TDD-REQ-001 | [DOC-04](../02-Technical/TDD.md) | Baseline | P0 | Root project/Assets/Ashvault/Scripts; proposed adapters; verify/plan | T-TDD-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| TDD-REQ-002 | [DOC-04](../02-Technical/TDD.md) | Directed | P0 | Root project/Assets/Ashvault/Scripts; proposed adapters; verify/plan | T-TDD-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| TDD-REQ-003 | [DOC-04](../02-Technical/TDD.md) | Proposed | P1 | Root project/Assets/Ashvault/Scripts; proposed adapters; verify/plan | T-TDD-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| TDD-REQ-004 | [DOC-04](../02-Technical/TDD.md) | Proposed | P2 | Root project/Assets/Ashvault/Scripts; proposed adapters; verify/plan | T-TDD-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| TDD-REQ-005 | [DOC-04](../02-Technical/TDD.md) | Directed | P1–P4 | Root project/Assets/Ashvault/Scripts; proposed adapters; verify/plan | T-TDD-REQ-005 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| CODE-REQ-001 | [DOC-05](../02-Technical/Coding-Standards.md) | Directed | P0–P4 | PR review / planned assemblies; verify/plan | T-CODE-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| CODE-REQ-002 | [DOC-05](../02-Technical/Coding-Standards.md) | Proposed | P1 | PR review / planned assemblies; verify/plan | T-CODE-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| SAV-REQ-001 | [DOC-06](../02-Technical/Save-Persistence.md) | Proposed | P1 | HeroCarry (source); persistent adapter planned; verify/plan | T-SAV-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| SAV-REQ-002 | [DOC-06](../02-Technical/Save-Persistence.md) | Proposed | P1 | HeroCarry (source); persistent adapter planned; verify/plan | T-SAV-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| SAV-REQ-003 | [DOC-06](../02-Technical/Save-Persistence.md) | Proposed | P1–P4 | HeroCarry (source); persistent adapter planned; verify/plan | T-SAV-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| SAV-REQ-004 | [DOC-06](../02-Technical/Save-Persistence.md) | Directed | P1–P4 | HeroCarry (source); persistent adapter planned; verify/plan | T-SAV-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PERF-REQ-001 | [DOC-07](../02-Technical/Performance.md) | Proposed | P3–P4 | RetroScreen/VisualFactory/ImpactDecal; profiles planned; verify/plan | T-PERF-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PERF-REQ-002 | [DOC-07](../02-Technical/Performance.md) | Proposed | P0–P4 | RetroScreen/VisualFactory/ImpactDecal; profiles planned; verify/plan | T-PERF-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PERF-REQ-003 | [DOC-07](../02-Technical/Performance.md) | Proposed | P3–P4 | RetroScreen/VisualFactory/ImpactDecal; profiles planned; verify/plan | T-PERF-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ART-REQ-001 | [DOC-08](../03-Creative/Art-Direction.md) | Directed | P1–P4 | Textures/Directional and map resources; production assets planned; verify/plan | T-ART-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ART-REQ-002 | [DOC-08](../03-Creative/Art-Direction.md) | Directed | P2–P4 | Textures/Directional and map resources; production assets planned; verify/plan | T-ART-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ART-REQ-003 | [DOC-08](../03-Creative/Art-Direction.md) | Proposed | P3–P4 | Textures/Directional and map resources; production assets planned; verify/plan | T-ART-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| UX-REQ-001 | [DOC-09](../03-Creative/UI-UX.md) | Directed | P1–P4 | RetroScreen/PlayerInput; uGUI proposed; verify/plan | T-UX-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| UX-REQ-002 | [DOC-09](../03-Creative/UI-UX.md) | Directed | P3 | RetroScreen/PlayerInput; uGUI proposed; verify/plan | T-UX-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| UX-REQ-003 | [DOC-09](../03-Creative/UI-UX.md) | Proposed | P1–P4 | RetroScreen/PlayerInput; uGUI proposed; verify/plan | T-UX-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| UX-REQ-004 | [DOC-09](../03-Creative/UI-UX.md) | Directed | P1 | RetroScreen/PlayerInput; uGUI proposed; verify/plan | T-UX-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MOT-REQ-001 | [DOC-10](../03-Creative/Motion-Design.md) | Directed | P3 | DirectionalSpriteAnimator / planned transition coordinator; verify/plan | T-MOT-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MOT-REQ-002 | [DOC-10](../03-Creative/Motion-Design.md) | Directed | P1 | DirectionalSpriteAnimator / planned transition coordinator; verify/plan | T-MOT-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MOT-REQ-003 | [DOC-10](../03-Creative/Motion-Design.md) | Proposed | P3 | DirectionalSpriteAnimator / planned transition coordinator; verify/plan | T-MOT-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| AUD-REQ-001 | [DOC-11](../03-Creative/Audio-Design.md) | Directed | P0–P3 | AshAudio / proposed mixer; verify/plan | T-AUD-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| AUD-REQ-002 | [DOC-11](../03-Creative/Audio-Design.md) | Directed | P3 | AshAudio / proposed mixer; verify/plan | T-AUD-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| AUD-REQ-003 | [DOC-11](../03-Creative/Audio-Design.md) | Proposed | P3–P4 | AshAudio / proposed mixer; verify/plan | T-AUD-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ACC-REQ-001 | [DOC-12](../03-Creative/Accessibility.md) | Directed | P1–P4 | PlayerInput/RetroScreen; accessibility options planned; verify/plan | T-ACC-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ACC-REQ-002 | [DOC-12](../03-Creative/Accessibility.md) | Proposed | P3–P4 | PlayerInput/RetroScreen; accessibility options planned; verify/plan | T-ACC-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ACC-REQ-003 | [DOC-12](../03-Creative/Accessibility.md) | Directed | P3–P4 | PlayerInput/RetroScreen; accessibility options planned; verify/plan | T-ACC-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| ACC-REQ-004 | [DOC-12](../03-Creative/Accessibility.md) | Proposed | P3–P4 | PlayerInput/RetroScreen; accessibility options planned; verify/plan | T-ACC-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| AST-REQ-001 | [DOC-13](../03-Creative/Asset-Production.md) | Directed | P1–P4 | Assets/Ashvault/Textures and Editor validators; inventory planned; verify/plan | T-AST-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| AST-REQ-002 | [DOC-13](../03-Creative/Asset-Production.md) | Proposed | P0–P4 | Assets/Ashvault/Textures and Editor validators; inventory planned; verify/plan | T-AST-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PROD-REQ-001 | [DOC-14](../04-Production/Roadmap.md) | Directed | D0–P4 | Roadmap, plans and acceptance records; verify/plan | T-PROD-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PROD-REQ-002 | [DOC-14](../04-Production/Roadmap.md) | Directed | P0–P4 | Roadmap, plans and acceptance records; verify/plan | T-PROD-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| QA-REQ-001 | [DOC-15](../04-Production/Milestone-Planning-Acceptance.md) | Directed | D0–P4 | Tools/check_unity_project.py and planned Unity tests; verify/plan | T-QA-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| QA-REQ-002 | [DOC-16](QA-Strategy.md) | Directed | P0–P4 | Tools/check_unity_project.py and planned Unity tests; verify/plan | T-QA-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| QA-REQ-003 | [DOC-16](QA-Strategy.md) | Proposed | P1–P4 | Tools/check_unity_project.py and planned Unity tests; verify/plan | T-QA-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| QA-REQ-004 | [DOC-16](QA-Strategy.md) | Directed | P4 | Tools/check_unity_project.py and planned Unity tests; verify/plan | T-QA-REQ-004 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| GOV-REQ-001 | [DOC-17](../00-Project/Decision-Register.md) | Directed | D0–P4 | Decision register + revision history; verify/plan | T-GOV-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PUB-REQ-001 | [DOC-18](../07-Publishing/Platform-Release-Guide.md) | Directed | P4 | Build/release pipeline (planned); verify/plan | T-PUB-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| PUB-REQ-002 | [DOC-18](../07-Publishing/Platform-Release-Guide.md) | Proposed | P4 | Build/release pipeline (planned); verify/plan | T-PUB-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| LEG-REQ-001 | [DOC-19](../07-Publishing/Legal-Privacy-Licensing.md) | Directed | P0–P4 | Licensing/Privacy registers (pending verification); verify/plan | T-LEG-REQ-001 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| LEG-REQ-002 | [DOC-19](../07-Publishing/Legal-Privacy-Licensing.md) | Directed | P4 | Licensing/Privacy registers (pending verification); verify/plan | T-LEG-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MKT-REQ-002 | [DOC-20](../07-Publishing/Marketing-Strategy.md) | Directed | P3–P4 | Market research / store materials (planned); verify/plan | T-MKT-REQ-002 | [Evidence](Test-Evidence/README.md) — NOT RUN |
| MKT-REQ-003 | [DOC-20](../07-Publishing/Marketing-Strategy.md) | Proposed | P4 | Market research / store materials (planned); verify/plan | T-MKT-REQ-003 | [Evidence](Test-Evidence/README.md) — NOT RUN |


## Environmental traceability addendum (2026-12-28)
New stable IDs supplement existing ART/PERF/ACC/TDD/QA requirements; no prior requirement changed or accepted. [Test plan](../09-Specialist/Environment/Environmental-QA.md).

| Requirement | Authority | Classification | Gate | Test | Evidence/status |
|---|---|---|---|---|---|
| ENV-REQ-01 | [ENV index](../09-Specialist/Environment/README.md) | Directed | E0–E1 | ENV-QA-01 | Source review complete; runtime NOT RUN |
| ENV-REQ-02 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E2 | ENV-QA-02 | NOT RUN |
| ENV-REQ-03 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E3 | ENV-QA-03 | NOT RUN |
| ENV-REQ-04 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E4 | ENV-QA-04 | NOT RUN |
| ENV-REQ-05 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E5 | ENV-QA-05 | NOT RUN |
| ENV-REQ-06 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E6 | ENV-QA-06 | NOT RUN |
| ENV-REQ-07 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E7 | ENV-QA-07 | NOT RUN |
| ENV-REQ-08 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E8 | ENV-QA-08 | NOT RUN |
| ENV-REQ-09 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E9 | ENV-QA-09 | NOT RUN |
| ENV-REQ-10 | [ENV index](../09-Specialist/Environment/README.md) | Proposed | E10 | ENV-QA-10 | NOT RUN |

## P0 supplemental evidence mapping (2026-12-17)
This table maps the actual candidate implementation and evidence to the permanent requirement/test IDs above; partial prototype coverage does not close full production requirements.

| Authority requirement | Existing test ID | Candidate source / new test IDs | Evidence |
|---|---|---|---|
| TDD-REQ-001 | T-TDD-REQ-001 | Root scene, packages, pinned baseline; P0-SRC-01, P0-UNI-01 | Source PASS; import pending |
| TDD-REQ-002 | T-TDD-REQ-002 | AshGame, AshPlayer, RetroScreen, OwnedRuntimeMesh; P0-UNI-02/03/04 | NOT RUN |
| AUD-REQ-001 | T-AUD-REQ-001 | AshGame, AshPlayer (listener ownership); P0-UNI-02/03/05 | NOT RUN |
| PERF-REQ-002 | T-PERF-REQ-002 | OwnedRuntimeMesh, VisualFactory, DirectionalSpriteAnimator, EnvironmentSpriteAnimator, ImpactDecal, RetroScreen; P0-UNI-03 | NOT RUN |
| ART-REQ-001 / MOT-REQ-002 | T-ART-REQ-001 / T-MOT-REQ-002 | Existing directional animator; P0-UNI-04 baseline | NOT RUN |
| GDD-REQ-002 / GDD-REQ-003 | T-GDD-REQ-002 / T-GDD-REQ-003 | Original maps and state-space fixture; P0-SRC-02, P0-UNI-05/06 (baseline) | Source PASS; live pending |
| QA-REQ-002 | T-QA-REQ-002 | Original checker + Tools/check_p0_regressions.py, CI and Editor smoke; P0-SRC-01/02, P0-UNI-06 | Source PASS; Unity pending |
| PROD-REQ-001/002; QA-REQ-001; GOV-REQ-001 | T-PROD-REQ-001/002; T-QA-REQ-001; T-GOV-REQ-001 | P0-GATE-01, P0 plan | Conditional owner acceptance — EX-P0-001; local verification carried |

[Source evidence](Test-Evidence/P0/Source-Validation.md) · [Local acceptance checklist](Test-Evidence/P0/Local-Unity-Checklist.md) · [P0 report](Acceptance-Reports/P0-Stabilisation-Report.md).
