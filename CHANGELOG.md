# Changelog

## Unreleased

- Implement `IParsable<TSelf>` on Iban type in https://github.com/skwasjer/IbanNet/pull/138

## v6.3.1

### What's Changed

* fix: fixes IBAN generator ignoring upper bounds by @skwasjer in https://github.com/skwasjer/IbanNet/pull/487

#### Chores

* perf: add parser benchmark that compares against previous major version. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/486
* chore(deps): update STJ from 6.0.10 to 8.0.6 for .NET Standard 2 package by @skwasjer in https://github.com/skwasjer/IbanNet/pull/488

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v6.3.0...v6.3.1

## v6.3.0

### What's Changed

* feat(swift): update SWIFT registry to r103 (sept 2026): Updates BR (Brazil) IBAN/BBAN/Bank patterns. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/484

#### Chores

* docs: update SupportedCountries.md and CHANGELOG.md [skip ci] by @skwasjer in https://github.com/skwasjer/IbanNet/pull/452
* ci: revert to SDK 10.0.403 / attempt to fix build warning Mono not supported. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/459
* fix(deps): Bump AutoMapper from 12.0.1 to 15.1.4 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/458
* ci(deps): Bump github/codeql-action/analyze from 4.39.3 to 4.39.5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/465
* ci(deps): Bump github/codeql-action/init from 4.39.3 to 4.39.5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/464
* ci(deps): Bump github/codeql-action from 4.39.5 to 4.39.6 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/470
* ci: switch to Windows runner for build/pack by @skwasjer in https://github.com/skwasjer/IbanNet/pull/473
* ci(deps): Bump the codeql group across 1 directory with 2 updates by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/471
* chore(deps): Bump Microsoft.NET.Test.Sdk and Microsoft.TestPlatform.ObjectModel by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/472
* ci(sonar): add approved fork PR analysis path by @skwasjer in https://github.com/skwasjer/IbanNet/pull/474
* ci(sonar): move external approval and fix coverage report discovery by @skwasjer in https://github.com/skwasjer/IbanNet/pull/478
* ci(sonar): fixes a small bug in verifying approval was given for external environment by @skwasjer in https://github.com/skwasjer/IbanNet/pull/479
* ci(sonar): simplified sonar workflow  by @skwasjer in https://github.com/skwasjer/IbanNet/pull/480
* ci(S7630): fixes unsafe head.ref evaluation by @skwasjer in https://github.com/skwasjer/IbanNet/pull/481
* ci(deps): Bump actions/setup-java from 6.1.0 to 6.3.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/460
* example: add SRI for external CSS/JS resources (Web:S5725) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/482
* test: use localized resources in exception message assertions by @menes97 in https://github.com/skwasjer/IbanNet/pull/469
* ci(.net): `IsPackable` is opt-in, `IsTestProject` is auto-enabled based on project name by @skwasjer in https://github.com/skwasjer/IbanNet/pull/483

## New Contributors
* @menes97 made their first contribution in https://github.com/skwasjer/IbanNet/pull/469

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v6.2.1...v6.3.0


## v6.2.1

### What's Changed

* fix(registry): restore branch identifier for Portugal (PT) by @fabio-andre-rodrigues in https://github.com/skwasjer/IbanNet/pull/449. Regression introduced in v6.2.0.
* Update the link to "Swiss Implementation Guidelines for the QR-bill" by @0xced in https://github.com/skwasjer/IbanNet/pull/440

#### Chores

* test: use uninitialized object instead of parsing by @skwasjer in https://github.com/skwasjer/IbanNet/pull/422
* ci(deps): Bump actions/cache from 5 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/421
* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.7.0 to 18.8.1 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/426
* ci(deps): Bump the git-tools group with 2 updates by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/432
* ci(deps): Bump actions/setup-dotnet from 5 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/430
* ci(deps): Bump actions/setup-node from 6 to 7 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/431
* ci(deps): update to Java 25 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/433
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.15.7 to 0.15.8 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/380
* ci(deps): Bump actions/checkout from 6 to 7 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/416
* chore(deps): Bump NSubstitute from 5.3.0 to 6.2.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/436
* ci(deps): Bump actions/setup-java from 5 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/441
* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.8.1 to 18.10.1 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/445
* ci(nuget): transition to Trusted Publishing (remove API key) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/450
* ci(actions): pin all actions to commit SHA by @skwasjer in https://github.com/skwasjer/IbanNet/pull/451

## New Contributors
* @fabio-andre-rodrigues made their first contribution in https://github.com/skwasjer/IbanNet/pull/449

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v6.2.0...v6.2.1

## v6.2.0

### What's Changed

* feat(registry): update SWIFT registry to r102 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/419

#### Chores/CI

* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.0.1 to 18.3.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/398
* ci(deps): Bump gittools/actions from 4.3.3 to 4.4.2 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/401
* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.3.0 to 18.4.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/403
* ci(deps): Bump gittools/actions from 4.4.2 to 4.5.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/405
* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.4.0 to 18.6.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/410
* chore(deps): Bump Microsoft.NET.Test.Sdk from 18.6.0 to 18.7.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/417
* test: remove redundant tests by @skwasjer in https://github.com/skwasjer/IbanNet/pull/418
* chore: SWIFT code gen cleanup by @skwasjer in https://github.com/skwasjer/IbanNet/pull/420


**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v6.1.0...v6.2.0

## v6.1.0

### What's Changed

* feat: adds hidden format (****) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/377

#### Chores/CI

* test: exclude transitive build assets to get rid of 1400+ empty files in output folders by @skwasjer in https://github.com/skwasjer/IbanNet/pull/371
* chore(deps): Bump Microsoft.NET.Test.Sdk from 17.13.0 to 18.0.1 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/373
* ci(deps): Bump actions/checkout from 5 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/376
* chore(deps): Bump EmptyFiles from 8.13.0 to 8.17.1 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/375
* ci(S6573): prefix files and paths with "./" or "--" when using glob by @skwasjer in https://github.com/skwasjer/IbanNet/pull/385
* ci(deps): Bump actions/cache from 4 to 5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/382
* ci(deps): Bump actions/upload-artifact from 5 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/383
* ci(deps): Bump actions/download-artifact from 6 to 7 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/384
* fix(ci): coverlet.msbuild 8.0.0 breaks our CI, revert to 6.0.4 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/395
* ci(deps): bump actions/upload-artifact from 6 to 7 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/391
* ci(deps): bump actions/download-artifact from 7 to 8 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/392
* ci(deps): bump gittools/actions from 4.2.0 to 4.3.3 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/393


**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v6.0.0...v6.1.0

## v6.0.0

### What's Changed

For this major release the focus was on performance improvements, updating dependencies that had breaking changes themselves, and to give some API's/types better names (which was long overdue).

#### Breaking changes

The breaking changes are mostly isolated to the registry.

* chore(tfm)!: remove .NET 6 TFM (EOL) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/342
* refactor!: move `EffectiveDate` from `IbanStructure` type to `IbanCountry` type by @skwasjer in https://github.com/skwasjer/IbanNet/pull/308
* refactor(registry)!: rename `StructureSection` to `PatternDescriptor` and remove derived types by @skwasjer in https://github.com/skwasjer/IbanNet/pull/309
* refactor!: change results to record types by @skwasjer in https://github.com/skwasjer/IbanNet/pull/311
* refactor!: move token match logic to the pattern validator by @skwasjer in https://github.com/skwasjer/IbanNet/pull/312
* chore!: remove obsolete enum member `AsciiCategory.Other` by @skwasjer in https://github.com/skwasjer/IbanNet/pull/343
* perf!: change `ValidationRuleContext` to readonly struct by @skwasjer in https://github.com/skwasjer/IbanNet/pull/306
* perf!: change `ValidationResult` to readonly struct by @skwasjer in https://github.com/skwasjer/IbanNet/pull/307
* fix(S3442)!: change visibility of `LimitCountryRule` ctor to private protected by @skwasjer in https://github.com/skwasjer/IbanNet/pull/357
* chore(deps)!: update Autofac from 8.0.0 to 9.0.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/362
* perf!: use `Span<T>` (and for legacy .NET `unsafe char*`) API's to avoid heap allocation by @skwasjer in https://github.com/skwasjer/IbanNet/pull/365

#### New features/improvements

* feat(registry): reduce the `IbanRegistry` by including/excluding specific countries by @skwasjer in https://github.com/skwasjer/IbanNet/pull/341
* perf: defer initializing pattern properties by @skwasjer in https://github.com/skwasjer/IbanNet/pull/315
* perf: improve mod-97,10 by reducing the number of modulo arithmetic operations by @skwasjer in https://github.com/skwasjer/IbanNet/pull/363
* feat(net10)!: add .NET 10 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/366

#### Chores/CI

* chore(deps): bump Verify/VerifyXunit to 30.18.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/310
* refactor: remove `SwiftPattern` usage from runtime code by @skwasjer in https://github.com/skwasjer/IbanNet/pull/316
* test: verify data of generated providers by @skwasjer in https://github.com/skwasjer/IbanNet/pull/317
* fix(T4): convert position to zero-based index by @skwasjer in https://github.com/skwasjer/IbanNet/pull/319
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.15.2 to 0.15.4 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/313
* ci(deps): Bump actions/upload-artifact from 4 to 5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/351
* ci(deps): Bump actions/download-artifact from 4 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/347
* ci(deps): Bump github/codeql-action from 3 to 4 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/350
* ci(deps): Bump actions/setup-java from 4 to 5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/348
* ci(deps): Bump gittools/actions from 3.1.1 to 4.2.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/349
* ci(deps): bump actions/checkout from 4 to 5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/352
* ci(deps): bump actions/setup-dotnet from 4 to 5 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/354
* ci(deps): bump actions/setup-node from 4 to 6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/353
* ci(runners): switch to latest runners due to EOL by @skwasjer in https://github.com/skwasjer/IbanNet/pull/356
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.15.4 to 0.15.6 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/344
* refactor: use extension block to polyfill newer static char API's by @skwasjer in https://github.com/skwasjer/IbanNet/pull/360
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.15.6 to 0.15.7 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/359
* ci: only include (s)nupkg files in artifacts from /src folder by @skwasjer in https://github.com/skwasjer/IbanNet/pull/368

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.19.1...v6.0.0

## v5.19.2

### What's Changed

* chore: mark CheckDigits(.Calculators) namespace obsolete by @skwasjer in https://github.com/skwasjer/IbanNet/pull/370

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.19.1...v5.19.2

## v5.19.1

### What's Changed

* refactor!: move `EffectiveDate` from `IbanStructure` type to `IbanCountry` type by @skwasjer in https://github.com/skwasjer/IbanNet/pull/308
* test: verify data of generated providers by @skwasjer in https://github.com/skwasjer/IbanNet/pull/317

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.19.0...v5.19.1

## v5.19.0

### What's Changed

* perf(CA1859): use concrete types when possible for improved performance by @skwasjer in https://github.com/skwasjer/IbanNet/pull/288
* fix(CA2000): expand STA suppression by @skwasjer in https://github.com/skwasjer/IbanNet/pull/289
* fix(CA2263): prefer the generic overload by @skwasjer in https://github.com/skwasjer/IbanNet/pull/290
* perf: add benchmarks for registry initialization/lookup by @skwasjer in https://github.com/skwasjer/IbanNet/pull/303
* perf: add benchmark that provides comparison between providers by @skwasjer in https://github.com/skwasjer/IbanNet/pull/304
* style: use collection expression by @skwasjer in https://github.com/skwasjer/IbanNet/pull/287

#### Chores
* ci(sonar): disable JRE provisioning by @skwasjer in https://github.com/skwasjer/IbanNet/pull/292
* chore(deps): Bump FluentValidation from 11.10.0 to 11.11.0 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/296
* fix(S7636): expanding secrets in run blocks is security-sensitive by @skwasjer in https://github.com/skwasjer/IbanNet/pull/299
* fix(S7637): use full commit SHA hash for `gittools/actions/**` dependency by @skwasjer in https://github.com/skwasjer/IbanNet/pull/300
* fix(wikipedia): T4 loader code fails because a User-Agent header is now required. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/302
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.14.0 to 0.15.2 by @dependabot[bot] in https://github.com/skwasjer/IbanNet/pull/295

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.18.0...v5.19.0

## v5.18.0

### What's Changed

* feat(registry): updated registry to r99 (SWIFT) which adds Honduras (HN) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/281
* fix(registry): fixes pattern text for Pakistan (PK) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/280
* fix(CA2235): mark `IbanFormatException.Result` (backing field) as non-serializable by @skwasjer in https://github.com/skwasjer/IbanNet/pull/286

#### Chores

* chore(deps): Bump xunit and Microsoft.NETFramework.ReferenceAssemblies by @dependabot in https://github.com/skwasjer/IbanNet/pull/262
* chore(deps): Bump Microsoft.TestPlatform.ObjectModel and Microsoft.NETFramework.ReferenceAssemblies by @dependabot in https://github.com/skwasjer/IbanNet/pull/271
* chore(deps): pin FluentAssertions to v7 due to license change from Apache to a custom one by @skwasjer in https://github.com/skwasjer/IbanNet/pull/282
* chore(deps): bump PublicApiGenerator from 11.1.0 to 11.4.5. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/283
* chore(deps): bump Verify.Xunit from 28.4.0 to 29.2.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/284
* chore(deps): bump HtmlAgilityPack from 1.11.67 to 1.12.1 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/285

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.17.0...v5.18.0

## v5.17.0

### What's Changed

* fix: when enumerating registry, order by country code by @skwasjer in https://github.com/skwasjer/IbanNet/pull/240
* fix: STA warnings by @skwasjer in https://github.com/skwasjer/IbanNet/pull/229
* fix(registry): patch Finland bank code to 6 digits by @skwasjer in https://github.com/skwasjer/IbanNet/pull/257

#### Chores

* chore(deps): Bump VerifyVersion from 26.6.0 to 28.3.1 by @dependabot in https://github.com/skwasjer/IbanNet/pull/235
* chore(deps): Bump VerifyVersion from 28.3.1 to 28.3.2 by @dependabot in https://github.com/skwasjer/IbanNet/pull/237
* chore(deps): bump CsvHelper from 30.0.1 to 33.0.1 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/241
* chore(deps): Bump VerifyVersion from 28.3.2 to 28.4.0 by @dependabot in https://github.com/skwasjer/IbanNet/pull/242
* chore(deps): Bump NSubstitute and Microsoft.NETFramework.ReferenceAssemblies by @dependabot in https://github.com/skwasjer/IbanNet/pull/245
* ci(deps): bump GitVersion to v6 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/251
* ci: use pinned Ubuntu 22.04 image for tests by @skwasjer in https://github.com/skwasjer/IbanNet/pull/252
* chore(deps): bump FluentAssertions from 6.12.1 to 7.0.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/253
* chore(deps): Bump MicrosoftNetTestSdk from 17.11.1 to 17.12.0 by @dependabot in https://github.com/skwasjer/IbanNet/pull/254
* ci(deps): bump CodeQL from v2 to v3 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/255

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.16.1...v5.17.0

## v5.16.1

### What's Changed

* chore(deps): Bump System.Text.Json from 6.0.9 to 6.0.10 in /src/IbanNet by @dependabot in https://github.com/skwasjer/IbanNet/pull/227
  Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability
* chore(deps): Bump System.Text.Json from 6.0.9 to 8.0.5 by @dependabot in https://github.com/skwasjer/IbanNet/pull/226
  Microsoft Security Advisory CVE-2024-43485 | .NET Denial of Service Vulnerability
* refactor: remove benchmark validator comparison by @skwasjer in https://github.com/skwasjer/IbanNet/pull/222

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.16.0...v5.16.1

## v5.16.0

### What's Changed

* feat: updates SwiftRegistryProvider to r98 (July '24) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/220
* feat: updated WikipediaRegistryProvider by @skwasjer in https://github.com/skwasjer/IbanNet/pull/221
* feat: generate supported countries using TT/T4 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/219
* feat: add JSON conversion (STJ) support for Iban type for .NET Std 2.1 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/208
* refactor: align API of shim with the built-in API. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/209
* chore: remove .NET7 (EOL) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/205
* chore(deps): bump test dependencies by @skwasjer in https://github.com/skwasjer/IbanNet/pull/204
* ci: attempt to fix random AppDomain unloads in CI on macos/mono by @skwasjer in https://github.com/skwasjer/IbanNet/pull/206
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows by @dependabot in https://github.com/skwasjer/IbanNet/pull/207
* chore(deps): remove net5.0/netcoreapp3.1 from test libs by @skwasjer in https://github.com/skwasjer/IbanNet/pull/210
* chore(deps): bump Microsoft.Extensions to 8.0.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/211
* chore: make SwiftPattern fully internal, instead of public in DEBUG. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/213
* test: verify public API by @skwasjer in https://github.com/skwasjer/IbanNet/pull/212
* chore(deps): bump xunit.runner.visualstudio to 2.8.2. by @skwasjer in https://github.com/skwasjer/IbanNet/pull/218
* chore(deps): bump FluentValidation to 11.9.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/216

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.15.0...v5.16.0

## v5.15.0

### What's Changed

* feat: Iceland is member of SEPA (according to SWIFT registry (pdf-version) but not to processed txt-version) by @MT-private in https://github.com/skwasjer/IbanNet/pull/195
* feat: QR IBAN validation is added as a standalone rule. by @taskinkemal in https://github.com/skwasjer/IbanNet/pull/196
* chore: drop .NET Standard 1.6 support by @skwasjer in https://github.com/skwasjer/IbanNet/pull/202
* chore(deps): bump Microsoft.AspNetCore.TestHost from 8.0.0-rc.2.234802 to 8.0.6 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/198
* chore(deps): bump Microsoft.NET.Test.Sdk from 17.8.0 to 17.10.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/200
* chore(deps): bump NSubstitute.Analyzers.CSharp from 1.0.16 to 1.0.17 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/199
* chore(deps): bump Autofac from 6.4.0 to 8.0.0 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/201
* ci: change to v4 actions / upgrade to NodeJS 20 by @skwasjer in https://github.com/skwasjer/IbanNet/pull/193
* ci: macos-latest has updated to ARM-based MacOS 14 which causes pipeline fail by @skwasjer in https://github.com/skwasjer/IbanNet/pull/197

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.14.0...v5.15.0

## v5.14.0

### What's Changed

* perf: use code generation to unroll pattern match per country (SWIFT only) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/192

#### Chores

* fix(xUnit1012): address static code analysis by @skwasjer in https://github.com/skwasjer/IbanNet/pull/190
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.13.10 to 0.13.12 by @dependabot in https://github.com/skwasjer/IbanNet/pull/191

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.13.0...v5.14.0

## v5.13.0

### What's Changed

* feat(net8): add .NET 8 target framework by @skwasjer in https://github.com/skwasjer/IbanNet/pull/180

#### Chores

* ci: add NuGet packages.lock.json and cache NuGet folder by @skwasjer in https://github.com/skwasjer/IbanNet/pull/178
* ci(nuget): partially revert "ci: add NuGet packages.lock.json and cac… by @skwasjer in https://github.com/skwasjer/IbanNet/pull/179
* ci: refactor workflows by @skwasjer in https://github.com/skwasjer/IbanNet/pull/177
* chore(deps): Bump xunit from 2.4.2 to 2.6.1 by @dependabot in https://github.com/skwasjer/IbanNet/pull/176
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.13.9 to 0.13.10 by @dependabot in https://github.com/skwasjer/IbanNet/pull/175
* chore: .NET 8/CS12 style and perf by @skwasjer in https://github.com/skwasjer/IbanNet/pull/181
* chore: reduce build runtime by excluding satellite assemblies (in tests) by @skwasjer in https://github.com/skwasjer/IbanNet/pull/182
* chore(deps): Bump MicrosoftNetTestSdk from 17.7.2 to 17.8.0 by @dependabot in https://github.com/skwasjer/IbanNet/pull/183
* chore(deps): Bump xunit from 2.6.1 to 2.6.2 by @dependabot in https://github.com/skwasjer/IbanNet/pull/186
* ci: remove AppVeyor CI by @skwasjer in https://github.com/skwasjer/IbanNet/pull/189

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.12.0...v5.13.0

## v5.12.0

### What's Changed

* Add german translation by @janro1 in https://github.com/skwasjer/IbanNet/pull/172

#### Chores

* chore(deps): Bump NSubstitute from 5.0.0 to 5.1.0 by @dependabot in https://github.com/skwasjer/IbanNet/pull/171
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.13.7 to 0.13.8 by @dependabot in https://github.com/skwasjer/IbanNet/pull/170
* chore(deps): Bump BenchmarkDotNet.Diagnostics.Windows from 0.13.8 to 0.13.9 by @dependabot in https://github.com/skwasjer/IbanNet/pull/173

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.11.0...5.12.0

## v5.11.0

### What's Changed

* Generate regex pattern from IBAN pattern by @skwasjer in https://github.com/skwasjer/IbanNet/pull/157
* Add a `RejectCountryRule` as the direct counterpart of `AcceptCountryRule` by @skwasjer in https://github.com/skwasjer/IbanNet/pull/164

#### Chores

* Bump `BenchmarkDotNet.Diagnostics.Windows` from 0.13.6 to 0.13.7 by @dependabot in https://github.com/skwasjer/IbanNet/pull/151
* Replace `Moq` with `NSubstitute` by @skwasjer in https://github.com/skwasjer/IbanNet/pull/156
* Update IbanNet dependency in examples [skip ci] by @skwasjer in https://github.com/skwasjer/IbanNet/pull/159
* Create FUNDING.yml [skip ci] by @skwasjer in https://github.com/skwasjer/IbanNet/pull/160
* .NET Framework test builds fail with latest .NET SDK by @skwasjer in https://github.com/skwasjer/IbanNet/pull/154
* Remove latest .NET SDK temporarily by @skwasjer in https://github.com/skwasjer/IbanNet/pull/165
* Require approval on PR by @skwasjer in https://github.com/skwasjer/IbanNet/pull/162
* PR decoration was broken by @skwasjer in https://github.com/skwasjer/IbanNet/pull/167
* Fix warning "The property 'sonar.login' is deprecated" by @skwasjer in https://github.com/skwasjer/IbanNet/pull/168
* Bump NodeJS/Java versions to fix deprecation warning of SonarScanner by @skwasjer in https://github.com/skwasjer/IbanNet/pull/166

**Full Changelog**: https://github.com/skwasjer/IbanNet/compare/v5.10.0...v5.11.0

## v5.10.0

- Upgraded SWIFT registry provider to July '23 release 95, which adds Falkland Islands (FK).
- Upgraded Wikipedia registry provider, which adds North Macedonia (MK).
- [#144](https://github.com/skwasjer/IbanNet/pull/144) Add Catalan localization.
- In `IbanParser` internals, use `ReadOnlySpan<T>`.
- Add additional constructor overloads to `IbanValidator`, in preparation of possible deprecation of `IbanValidatorOptions`. Even if not deprecating, it is still convenient.

## v5.9.0

- Upgraded SWIFT registry to April '23 release 94, which adds Mongolia (MN) and Nicaragua (NI).
  - Importantly, the spec for Nicaragua seems to differ from what is listed on Wikipedia (28 vs 32 char length). The website of the [Central Bank of Nicaragua](https://www.bcn.gob.ni/sistemas-de-pagos/informacion_iban) confirms this.
  - Additionally the included example for Nicaragua does NOT validate and I had to resort to patching the example data.
  - the last updated timestamp of Georgia (GE) was also changed, because of an update to contact information in the spec (unused by IbanNet).

  > As with any new addition to the registry, some caution is advised and possibly changes are to be expected as I've seen such inaccuracies more often in the past.
- Refactored pattern tokenizer to support wide tokens (multi char), next to (single) char tokens. This is an internal change that can unlock some extra future functionality.
- Fix: the property `IbanRegistry.Providers` is made read-only after hydrating/using the registry to prevent it from being modified.

## v5.8.1

- Upgraded SWIFT registry to Feb '23 release 93, which adds Somalia (SO) and fixes some misconfiguration for Finland (FI) removing the need for 'some' patching (no regression).
- Updated Wikipedia provider, which updates validation patterns for Dominican Republic (DO), Georgia (GE), Ireland (IE), Jordan (JO), Pakistan (PK), Palestinian territories (PS), Turkey (TR), British Virgin Islands (VG) and Burundi (BI).

## v5.8.0

- Update `FluentValidation` to v11.3.0
- Updated Wikipedia registry provider which corrects the IBAN and BBAN pattern for Azerbaijan (AZ). The Swift registry (which is the default) was already correct, so there is no regression if you do not use the Wikipedia provider.
- [#116](https://github.com/skwasjer/IbanNet/pull/116) Added .NET 7 target framework support
- Performance improvements (10-20%):
  - Use `CollectionsMarshal.AsSpan` in some areas to improve enumeration perf
  - Use faster API's to change a `Span<char>` back to a `string`
  - Use new .NET 7 `char` API's and aggressive inline own `char` extensions
  - Rework `Pattern` lazy init to improve init time
  - When parsing, do not allocate and return a new copy of the input if no normalization was performed.

## v5.7.2

- Lazy initialization of `IbanRegistry` is now thread safe.
- Add ctor overload to `IbanGenerator` which enables specifying a seed for consistent, reproduceable generation.
- Enable deterministic build/assemblies

## v5.7.1

- [#97](https://github.com/skwasjer/IbanNet/pull/97) Add Dutch localized exception/result messages.

## v5.7.0

- Move normalization to `IbanParser` from `IbanValidator`. This means that the validator is now validating 100% strict according to character pattern rules (character class, case and whitespace, etc.). `ValidationResult.AttemptedValue` will now also have the raw input. Whitespace/casing is still ignored by the `IbanParser`.
- Add Strict-property (default true) to `IbanAttribute` and `FluentIbanValidator` extension. When Strict=true, the input must strictly match the IBAN format rules. When Strict=false, whitespace is ignored and strict character casing enforcement is disabled (meaning, the user can input in lower and uppercase). This mode is a bit more forgiving when dealing with user-input. However it does require after successful validation, that you parse the user input with `IbanParser` to normalize/sanitize the input and to be able to format the IBAN in correct electronic format.
- When normalizing, carriage return (CR) and line feed (LF) are no longer stripped.
- `IllegalCharactersResult` and `InvalidStructureResult` have a property `Position` which indicates the 0-based position at which the first invalid character was encountered.
- ~15-20% Performance improvements to pattern validator.

### IbanNet.DependencyInjection.Autofac

- Fix registration bug where if custom registry was registered, it would still additionally register IbanNet instead of ignoring.

## v5.6.2

- Regenerated Wikipedia registry which corrects IBAN pattern for Senegal (SN).
- Add code gen SWIFT CSV record patchers (so that this no longer requires manual work on each registry update)

## v5.6.1

- [#78](https://github.com/skwasjer/IbanNet/pull/78) Adds branch information to FR

## v5.6.0

- LTS: dropped support for .NET 5.0
- Updated System.ComponentModel.Annotations to v5.0.0
- Updated Autofac to 6.4.0
- Updated FluentValidation to 11.1.0

## v5.5.1

- Upgraded SWIFT registry to May '22 release 92, which adds Djibouti (DJ), fixes the bank pattern for Bahrain (BH).
- Upgraded Wikipedia registry which corrects English name for Sao Tome (ST).

## v5.5.0

- Fixed SWIFT country definitions for which the 'included country codes' contained inferred locales. The list now actually contains the expected country codes.
- LTS: dropped support for .NET 4.5.2 and .NET Standard 1.2/1.3. Added .NET 4.6.2.

## v5.4.0

- Use new `Chunk()` LINQ API for .NET 6 and change own `Partition()` method into polyfill for older framework targets.
- Added `AcceptCountryRule` to restrict validation to a specific set of countries. The rule can be added via the validator options or dependency registration extensions.

## v5.3.2

- Change `master` branch to `main`, requiring update to CI scripts, and update all external page references.

## v5.3.1

- Add package README's

## v5.3.0

- Added .NET 6 target

## v5.2.0

- Added `IbanCountry.NativeName` property which returns the country name in native language, if available.
- Changed the `IbanCountry.DisplayName` property to return the native name, if available; otherwise returns the English name.
- Regenerated `WikipediaRegistryProvider` to include Sudan (SD).
- Implemented `IEquatable<T>`.
- Implemented `IFormattable` with format strings `E`, `P` and `O` for `Electronic`, `Print` and `Obfuscated` respectively.
- Upgraded registry to October '21 release 91 (added Burundi (BI) and updated Sudan (SD))

## v5.1.0

### IbanNet

- Added JSON converter support for `System.Text.Json` to the `Iban` type (>= .NET 5 only)
- Added `iban.IsQrIban()` extension method. A Swiss or Liechtenstein QR-IBAN must have a valid QR-IID, i.e. the bank number must be within the [30000, 31999] range.

## v5.0.0

### IbanNet

- Removed deprecated contracts/code `IStructureValidationFactory`, `IStructureValidation`, `IStructureSection`. Use the `Pattern` abstraction for custom registry providers.
- Removed `Iban.Parse`, `Iban.TryParse`, use the `IbanParser` class.
- Added support for [more countries](./SupportedCountries.md) based on Wikipedia.
- Removed `ValidationMethod`, since performance in strict (= default) is now significantly faster (compared to v4.x, even in loose mode). The maintenance is not worth the little gains anymore.
- Cleaned up API surface/sealed several types.
- Added `Country`, `Bban`, `BankIdentifier` and `BranchIdentifier` properties to the `Iban` value type.
- Removed obsolete facade for `SwiftRegistryProvider`.
- Upgraded registry to June '21 release 90 (added Sudan (SD))

### IbanNet.FluentValidation

- Updated to FluentValidation v10.x, dropping .NET 4.6.1.

### IbanNet.DependencyInjection.*

- `IIbanParser` and `IIbanGenerator` are now registered as singletons.
- Added `IIbanRegistry` as resolveable service (singleton).

## v4.4.3

- Moved `SwiftRegistryProvider` to new namespace, kept facade for backwards compatibility. The facade will be removed in v5.0.

## v4.4.2

- Deprecate loose validation mode. Will be removed in v5.0.

## v4.4.1

- `IIbanRegistry.TryGetValue` now supports case insensitive country codes.

## v4.4.0

- [#21](https://github.com/skwasjer/IbanNet/issues/21) [#31](https://github.com/skwasjer/IbanNet/pull/31) Added `IbanGenerator`.
- LTS: change target frameworks .NET 4.5 and 4.7 to 4.5.2 and 4.7.2 respectively.
- Fix Iraq (IQ) and Finland (FI) patterns (does not affect validation outcome).
-  Introduce pattern abstraction for registry which encapsulates a pattern string and tokenizer. Deprecates `IStructureValidationFactory`, but keeps backwards compatible. Patterns are useful when implementing more/future providers to extend country support.

## v4.3.1

- Upgraded registry to March '21 release 89 (updated Andorra (AD) and El Salvador (SV))

## v4.3.0

- Added .NET 5.0 target framework support ([benchmark](test/IbanNet.Benchmark/BenchmarkResults.md)).
- Update several nullable reference type code contracts.

### IbanNet.FluentValidation

- Updated to FluentValidation v9.x. This also means dropping support for .NETStandard 1.1/1.6 for FluentValidation integration.

### IbanNet.DependencyInjection.Autofac

- (breaking) Updated to Autofac v6.x (one Autofac [interface changed](https://github.com/skwasjer/IbanNet/commit/3a9ec6f43fac943476124065ddbd8cf93ccaede6))

## v4.2.0

- Upgraded registry to September '20 release 88 (added Libya (LY))
- Added `IbanBuilder` and `BbanBuilder` types.

## v4.1.0

### Changes

- IBAN's are now always converted to upper case prior to validation.
- Replaced `Iban.ToString(string)` with `Iban.ToString(IbanFormat)`, and added obfuscated format.

### Fixes

- [#19](https://github.com/skwasjer/IbanNet/issues/19) Parse should only allow non-nullable string.
- [#23](https://github.com/skwasjer/IbanNet/issues/23) AttemptedValue did not match actual value used in validation.
- [#24](https://github.com/skwasjer/IbanNet/issues/24) Structure test will ignore country code casing.

## v4.0.1

- Upgraded registry to May '20 release 87 (changes to ST)

## v4.0.0

### Improvements

- Added `IbanParser` which provides equivalent non-static functionality to `Iban.Parse` and `Iban.TryParse` (which will be obsolete).
- Added .NET Standard 2.1 target
- Enabled and refactored for non-nullable reference types.
- Added abstraction to load registry from different sources.
- Added `ICheckDigitsCalculator` abstraction.
- Exposing `IIbanValidationRule` allowing custom validation rules.
- [Performance improvements](test/IbanNet.Benchmark/BenchmarkResults-v4.x.md)

### Changes

- (breaking) `Iban.Parse` and `Iban.TryParse` are obsolete, use `IIbanParser`.
- (breaking) Added IbanValidator ctor overload accepting an `IbanValidatorOptions` class, providing options with validation method (strict = default vs loose), extensibility through custom rules.
- (breaking) Refactored out enum `IbanValidationResult`, replaced with result object pattern for extensibility.
- (breaking) `ValidationResult` now contains `Error`-property containing the error that occurred.
- (breaking) Remove deprecated TypeConverter facade.
- (breaking) Remove deprecated ctor (accepting `Lazy`).
- (breaking) `IbanValidator.SupportedCountries` now is a dictionary, allowing look up by country code.
- (breaking) Renamed `CountryInfo` to `IbanCountry`.
- (breaking) Renamed `ValidationResult.Value` to `ValidationResult.AttemptedValue`.
- (breaking) Moved `Branch` and `Bank` properties from `BbanStructure` to `IbanCountry` and all offsets are now relative to entire IBAN. This makes it easier to extract this data from an IBAN.
- (breaking) `IbanAttribute` no longer uses static `Iban.Validator` as fallback since it is unclear it does so. The `IIbanValidator` will now only be resolved from IoC container and as such if not registered an exception is thrown.

## v3.2.2

- backport: Upgraded registry to May '20 release 87 (changes to ST)

## v3.2.1

- Upgraded registry to Januari '20 release 85 (improves Egypt, not effective until 2021).

## v3.2.0

- Upgraded registry to October '19 release 84 (adds Egypt).

## v3.1.2

- Enabled [SourceLink](https://github.com/dotnet/sourcelink).

## v3.1.1

- Removed ability to apply `IbanAttribute` to fields, since model validation does not occur for fields.
- Improved continuous integration, added code coverage.

## v3.1

- Deprecated `IbanNet.IbanTypeConverter`, replaced by  `IbanNet.TypeConverters.IbanTypeConverter`.
- Added [IbanNet.FluentValidation](https://github.com/skwasjer/IbanNet/wiki/IbanNet.FluentValidation)  package.
- Upgraded registry to April '19 release 83.
- Added extra target frameworks `.NET 4.7`, `.NET Standard 1.6` and `.NET Standard 2.0`

## v3.0

- Partial rewrite to support the official [Swift IBAN registry](https://www.swift.com/standards/data-standards/iban).
- Added support for 4 more countries for a total of 76.
- Added details through `CountryInfo`, including IBAN, BBAN, bank and branch structure information, whether a country is a SEPA member and more.
- (breaking) Replaced `IbanValidator.SupportedRegions` with `IbanValidator.SupportedCountries`.
- (breaking) The `IIbanValidator.Validate` method now returns a `ValidationResult` object, instead of an enum value, in order to provide more information of the validation.

## v2.1

- Added [IbanNet.DataAnnotations](https://github.com/skwasjer/IbanNet/wiki/IbanNet.DataAnnotations) for DataAnnotation support.

## v2.0

- (breaking) retarget from .NET Framework 4.5.2 to .NET 4.5.
- Added `TypeConverter` support.

## v1.2

- Expose supported regions via `IbanValidator.SupportedRegions`

## v1.1

- Convert to .NET Standard 1.2

## v1.0

- Initial release with support for 72 countries
