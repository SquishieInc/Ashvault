# Privacy compliance
Approved baseline V1.0.0 · 2026-12-17 · pending legal review. [DOC-19](Legal-Privacy-Licensing.md) authoritative.
| Data flow | Expected/actual | Purpose and storage | Verify |
|---|---|---|---|
| Local checkpoint | proposed | run ID, class/map/health/ammo/story, local container; no real identity | save inspection and clear-data policy |
| Settings | proposed | audio/input/access preferences, local separate file | actual storage/backup behaviour |
| Runtime diagnostics | source uses logs; release behaviour TBD | map/technical error, no PII | inspect logs, disable excessive debug |
| Third-party packages | installed versions known; network behaviour not verified | no proposed analytics/ad SDK/accounts | analyse build dependencies, runtime traffic, privacy manifest/API reasons |
| Store data | store dashboards if applicable | sales/refund/support aggregate only | platform agreements |
| Support email | proposed | necessary contact/issue, access controls; retention and legal basis TBD | publish privacy notice/support rights and deletion policy |
Complete data-flow audit, privacy/permission purpose strings, GDPR obligations by territory and applicable Apple privacy labels (no "no collection" claim before audit), DSA trader status, incident handling and legal review. No opt-in telemetry before DEC-014, no children-directed targeting. Explicit safe local save reset if approved; corruption/future-schema preservation. Recheck sources in DOC-19.
