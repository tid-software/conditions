# Package versioning

Keep the package ID stable across framework upgrades. NuGet uses the application's target framework to select a build within the package. The [compatibility table](../README.md#packages) lists the builds we ship.

## Release versions

| Package | Version in [Versions.props](Versions.props) | Release policy |
| --- | --- | --- |
| `TIDS.Conditions` | `ConditionsVersion` | Semantic versioning independent of the .NET release calendar |
| `TIDS.Conditions.Generators` and `TIDS.Conditions.Analyzers` | `ConditionsVersion` | Ship with the core so generated code and diagnostics match its API |
| `TIDS.Conditions.Logging` | `ConditionsLoggingVersion` | Follows the core by default, can ship separately |
| `TIDS.Conditions.DependencyInjection` | `ConditionsDependencyInjectionVersion` | Follows the core by default, can ship separately |

Use a patch for compatible fixes, a minor release for compatible features and a major release for breaking changes. Adding a target is normally a minor change. Dropping a supported target is a breaking change. Document any pre-1.0 breaking changes and advance at least the minor version.

Logging and DI can support several .NET versions through the same public API. Reserve framework-aligned major versions for integrations that must track an upstream major. For example, if a future EF Core adapter requires EF Core 11, it could ship as `TIDS.Conditions.EntityFrameworkCore` 11.x while core keeps its own version. Maintain fixes for an older supported line under the same package ID.

## Preparing a change

1. Set the release versions in [Versions.props](Versions.props). To ship an adapter fix separately, set its property to the new version. When returning to the shared version, make sure it advances past the adapter's last release.
2. Keep dependency versions in [Directory.Packages.props](../Directory.Packages.props) and SDK versions in [global.json](../global.json). On .NET 10 the integrations reference the Microsoft.Extensions abstractions. On .NET 11 these come from the shared framework.
3. Run the [build and verification commands](../README.md#build-and-verify). Inspect the dependency groups in each changed package's `.nuspec`. Logging depends on core and DI depends on Logging. Project references set the minimum versions in those groups. The smoke test requests exact versions from the local feed.
4. Release only packages with new versions. For example, a Logging patch can ship on its own. If DI needs that fix as its new minimum, advance DI's version too. Never replace the contents of a published version.
