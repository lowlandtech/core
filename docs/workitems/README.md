| Milestone | Title | Gate |
|---|---|---|
| M1 | Standalone canonical Core producer | Package/Consumer |
| M2 | Producer retirement and source-owned consumer cutover | Producer/Consumer |
| M3 | Shared graph and plugin contracts | Package/Consumer |
| M4 | Legacy Core retirement and EF-free package closure | Package/Consumer |
| M5 | Agentic-gherkin test layout and regression parity | Test/Layout |
| M6 | Graph git-flow contract for client surfaces | Contract/Consumer |
| M7 | Generic read contract semantics | Contract/Consumer |

| Work | Scope | Title | Priority | Lane | Depends on | Status | Refined | Issue |
|---|---|---|---|---|---|---|---|---|
| M1-001 | CORE0001-US01-SC01 | [Standalone source and verified package producer](done/CORE0001.US01.SC01.verified-package-producer.md) | P0 | core | None | done | true | [#4](https://github.com/lowlandtech/core/issues/4) |
| M2-001 | CORE0001-US02-SC01 | [Retire legacy producer and coordinate consumer cutover](todo/CORE0001.US02.SC01.producer-retirement-and-consumer-cutover.md) | P0 | core | M1-001 | blocked | true | [#5](https://github.com/lowlandtech/core/issues/5) |
| M2-002 | CORE0014-US01-SC01 | [Retire the last competing Core producer](todo/CORE0014.US01.SC01.retire-last-competing-producer.md) | P0 | core | None | proposal | true | [#19](https://github.com/lowlandtech/core/issues/19) |
| M3-001 | CORE0002-US01-SC01 | [Publish Backend-native graph definition contract](done/CORE0002.US01.SC01.backend-native-graph-contract.md) | P0 | core | M1-001 | done | true | [#6](https://github.com/lowlandtech/core/issues/6) |
| M3-002 | CORE0002-US02-SC01 | [Centralize portable plugin contribution contract](done/CORE0002.US02.SC01.portable-plugin-contribution-contract.md) | P0 | core | M3-001 | done | true | [#7](https://github.com/lowlandtech/core/issues/7) |
| M3-003 | CORE0006-US01-SC01 | [Own the transition projection and checkpoint seam decision](done/CORE0006.US01.SC01.transition-projection-and-checkpoint-seam.md) | P1 | core | M3-001 | done | true | [#11](https://github.com/lowlandtech/core/issues/11) |
| M3-004 | CORE0007-US01-SC01 | [Own the capability admission semantics of the canonical contract](done/CORE0007.US01.SC01.capability-admission-semantics.md) | P1 | core | M3-001 | done | true | [#12](https://github.com/lowlandtech/core/issues/12) |
| M3-005 | CORE0008-US01-SC01 | [Declare the host-owned mount entry point of an endpoint group](done/CORE0008.US01.SC01.endpoint-group-mount-entry-point.md) | P1 | core | M3-001 | done | true | [#13](https://github.com/lowlandtech/core/issues/13) |
| M3-006 | CORE0009-US01-SC01 | [Own the portable session-content descriptor and provider contract](done/CORE0009.US01.SC01.session-content-provider-contract.md) | P1 | core | M3-001 | done | true | [#14](https://github.com/lowlandtech/core/issues/14) |
| M3-007 | CORE0010-US01-SC01 | [Assess the ownership of the shared contract surface](todo/CORE0010.US01.SC01.centralisation-assessment.md) | P2 | core | None | proposal | true | [#15](https://github.com/lowlandtech/core/issues/15) |
| M3-008 | CORE0011-US01-SC01 | [Plan the consolidation of the Plugins projects into the Core repository](todo/CORE0011.US01.SC01.consolidation-migration-plan.md) | P1 | core | M3-007 | proposal | true | [#16](https://github.com/lowlandtech/core/issues/16) |
| M3-009 | CORE0018-US01-SC01 | [Distinguish an unknown capability from an unentitled one](todo/CORE0018.US01.SC01.capability-entitlement-refusal.md) | P1 | core | M3-004 | proposal | true | [#23](https://github.com/lowlandtech/core/issues/23) |
| M4-001 | CORE0003-US01-SC01 | [Retire unused legacy Core APIs and EF dependency](todo/CORE0003.US01.SC01.legacy-api-and-ef-retirement.md) | P1 | core | M2-001, M3-001, M3-002 | blocked | false | [#8](https://github.com/lowlandtech/core/issues/8) |
| M5-001 | CORE0004-US01-SC01 | [Bring Core tests into the agentic-gherkin layout](done/CORE0004.US01.SC01.agentic-gherkin-test-layout.md) | P1 | core | M1-001 | done | true | [#9](https://github.com/lowlandtech/core/issues/9) |
| M5-002 | CORE0012-US01-SC01 | [Validate UseCase result contracts and the shared grammar aliases](todo/CORE0012.US01.SC01.usecase-result-contract-validation.md) | P2 | core | M5-001 | proposal | true | [#17](https://github.com/lowlandtech/core/issues/17) |
| M5-003 | CORE0013-US01-SC01 | [Enforce the grammar aliases and the declared namespace](done/CORE0013.US01.SC01.grammar-alias-and-namespace-checks.md) | P1 | core | M5-001 | done | true | [#18](https://github.com/lowlandtech/core/issues/18) |
| M5-004 | CORE0015-US01-SC01 | [Define the browser-aware scenario contract](done/CORE0015.US01.SC01.browser-aware-scenario-contract.md) | P1 | core | M5-001 | done | true | [#20](https://github.com/lowlandtech/core/issues/20) |
| M5-005 | CORE0016-US01-SC01 | [Separate support files from scenarios in the layout gate](todo/CORE0016.US01.SC01.support-file-discovery-rule.md) | P2 | core | M5-001 | proposal | true | [#21](https://github.com/lowlandtech/core/issues/21) |
| M6-001 | CORE0005-US01-SC01 | [Publish merge-request and feature-proposal states for clients](done/CORE0005.US01.SC01.git-flow-client-contract.md) | P0 | core | M1-001 | done | true | [#10](https://github.com/lowlandtech/core/issues/10) |
| M7-001 | CORE0017-US01-SC01 | [Assess the stale-revision clause of the generic read contract](todo/CORE0017.US01.SC01.stale-read-contract-assessment.md) | P2 | core | None | proposal | true | [#22](https://github.com/lowlandtech/core/issues/22) |
