# Staged rollout plan — 1.2.0 (version code 3)

**Status: DRAFT — requires release-owner sign-off.**
Package `com.zoochaos.monkeyprank`. The build keeps **ads disabled**; this plan
does not approve ads, monetization, or a production ad configuration.

## Preconditions (all must be true before stage 1)

| Gate | Owner | State |
| --- | --- | --- |
| Signed AAB built from HEAD | Engineering | ✅ `1b86dc18…c291a2`, 43,842,159 bytes |
| AAB signature matches upload key | Engineering | ✅ `CN=taslim`, `jar verified` |
| Version `1.2.0` / code `3`, package unchanged | Engineering | ✅ `aapt2` / `dumpsys` |
| No `ZOO CHAOS` metadata strings | Engineering | ✅ 0 matches in APK/AAB |
| EditMode + PlayMode green | Engineering | ✅ 288/288, 42/42 |
| Three physical devices (low / mid / high) | QA | ⛔ **BLOCKED** — no hardware |
| Privacy URL live over HTTPS | Release owner | ⛔ Pending `main` push |
| Play Console declarations (ads, data safety, audience) | Release owner | ⛔ **BLOCKED** — no Console access |
| Ads/privacy review signed off | Release owner | ⛔ Not started |
| Rollout plan approved | Release owner | ⛔ **PENDING** |

**Do not start stage 1 while any ⛔ gate is open.** If the release owner chooses
to proceed without the physical-device gate, record that exception in writing
against this plan; it is not implied by this document.

## Stage plan

### Stage 1 — Internal testing (not a production percentage)

- Upload the AAB to **Internal testing**.
- 5–10 testers, at least one low-end and one notched phone.
- Duration: 48 hours minimum.
- Exit criteria: no P0/P1 defects, install/update works, save from 1.1.0 migrates,
  review prompt can be reached once and never repeats.

### Stage 2 — Production 5%

- Start at **5%** after internal testing is clean.
- Duration: 48–72 hours.
- Watch: crash-free sessions, ANR rate, D1 retention, store rating.
- Halt if any threshold below is crossed.

### Stage 3 — Production 20%

- Hold 48–72 hours.
- Compare crash-free sessions, ANR, and D1 against the 5% cohort.
- Review store reviews and support mail for regressions.

### Stage 4 — Production 100%

- Only after 20% holds for 72 hours with no regression.
- Keep the previous AAB (1.1.0 / code 2) available for a staged halt.

## Thresholds

| Metric | Stage 2 (5%) | Stage 3 (20%) | At 100% |
| --- | --- | --- | --- |
| Crash-free sessions | ≥ 99.0 % | ≥ 99.2 % | ≥ 99.3 % |
| ANR rate | ≤ 1.0 % | ≤ 0.8 % | ≤ 0.6 % |
| D1 retention | within 2 pts of 1.1.0 | within 2 pts | within 1 pt |
| D7 retention | baseline only | within 3 pts | within 2 pts |
| Store rating | ≥ 4.2 | ≥ 4.2 | ≥ 4.3 |
| P0/P1 defects | 0 | 0 | 0 |

Baselines must be taken from the 1.1.0 production release before stage 2 starts.
If no baseline exists, hold at 5% until one is established.

## Halt / rollback

Halt the rollout (do not advance, or pause the staged rollout in Console) if any
of the following occurs:

- crash-free sessions drop below the stage threshold for 2 consecutive hours;
- any ANR cluster above the stage threshold;
- a save-loss, purchase, or progression-blocking bug;
- a policy or privacy complaint tied to the bundled ad SDK;
- a defect that requires a new code build.

Rollback path: pause the staged rollout, keep the last good AAB live, and ship a
hotfix with a higher version code. Do not reuse code `3`.

## Monitoring queries

- Play Console → **Quality → Android vitals**: crash-free sessions, ANR rate,
  crashes by version code.
- Play Console → **Release → Staged rollout**: cohort comparison.
- `adb logcat -s Unity` during internal testing for `ZooChaos:` errors.
- Support inbox for install/update, save migration, and review-prompt reports.

## Sign-off

| Role | Name | Decision | Date |
| --- | --- | --- | --- |
| Release owner | | ☐ Approve / ☐ Hold | |
| Engineering lead | | ☐ Approve / ☐ Hold | |
| QA lead | | ☐ Approve / ☐ Hold | |
| Privacy/legal | | ☐ Approve / ☐ Hold | |

Production upload is **NOT APPROVED** until this table is complete and every ⛔
precondition is cleared.
