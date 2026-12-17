# Architecture decision records
Approved baseline · 2026-12-17 · approved by Christian Martin; open decisions remain pending; [Decision Register](../../00-Project/Decision-Register.md) governs approval.
## ADR-001 — Incremental separation
Proposed (DEC-008). Option A extract pure Domain/Application and ports in small slices while retaining Monobehaviour adapters; option B keep monolith, option C big rewrite. Recommend A: test inventory, progression and damage outside Unity, preserve source scenes and avoid large migration. Constraints: dependency direction in TDD; no new package; verify asmdefs and Unity build, no Editor refs in Player. Approval pending. 
## ADR-002 — Geometry navigation model
Proposed (DEC-009/016). Compare existing BFS + cached graph/explicit portals against runtime NavMesh and restrictive grid; recommend fixture-driven hybrid graph before selecting alternative. Moving platforms, actual aperture policies, step/headroom, LOS and traps must align with colliders. No dependence on optional package or full Doom renderer. Acceptance: old maps load, greybox path and collision/door timing and profile; owner approval pending.
ADR template: ID, date/status, context, constraints, options/trade-offs, recommendation, dependencies/requirements, migration/tests, approval and supersession history.
