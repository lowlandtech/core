using System.Text.Json.Nodes;
using LowlandTech.Core.Contracts.Plugins;
using LowlandTech.Core.Contracts.Transitions;

namespace LowlandTech.Core.Tests.CORE0018.CapabilityEntitlement.US01.Contract.UseCases;

/// <summary>
/// The acceptance inventory of CORE0018-US01-SC01. The fixture is the exact
/// serialized Backend transition definition that the lane already uses for the
/// admission family, so the observations are of a real host document.
///
/// Every observation is captured here so that every Fact of the scenario
/// asserts one of them against the production contract.
/// </summary>
public sealed class CapabilityEntitlementUseCase : global::LowlandTech.Core.Tests.Refinement.IUseCase
{
    private const string FixtureFolder = "BKPL0002.US01.SharedContracts";
    private const string FixtureName = "harness-list-main-intents.json";

    private readonly List<global::LowlandTech.Core.Tests.Refinement.ResultCase> results = [];

    /// <summary>The named result cases of this scenario.</summary>
    public IReadOnlyList<global::LowlandTech.Core.Tests.Refinement.ResultCase> ResultCases => results;

    /// <summary>The three capability codes keep their exact strings.</summary>
    public bool? TheCapabilityCodesAreStable { get; private set; }

    /// <summary>An unregistered capability is still refused as unknown, never as not entitled.</summary>
    public bool? AnUnregisteredCapabilityIsStillUnknown { get; private set; }

    /// <summary>A registered capability the subject may not use is refused as not entitled.</summary>
    public bool? ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled { get; private set; }

    /// <summary>An absent entitlement admits a registered capability exactly as before.</summary>
    public bool? AnAbsentEntitlementAdmitsAsBefore { get; private set; }

    /// <summary>An entitled capability is admitted and the misclassified refusal stays independent.</summary>
    public bool? AnEntitledCapabilityIsAdmitted { get; private set; }

    /// <summary>The diagnostic that the measurement of a named result case recorded.</summary>
    public string Diagnostic(string key)
        => results.FirstOrDefault(result => result.Key == key)?.Diagnostic ?? "no diagnostic was recorded";

    public Task ArrangeAsync() => Task.CompletedTask;

    public Task InvokeAsync()
    {
        var canonical = ReadFixtureDocument();
        var contract = TransitionContractDocument.Read(canonical);
        var scope = new PortablePluginScope("harness.local", null, null, null, null);
        var registered = new[] { contract.Capability };

        var codes = TransitionContractDiagnosticCodes.CapabilityUnknown
                    + "|" + TransitionContractDiagnosticCodes.CapabilityNotEntitled
                    + "|" + TransitionContractDiagnosticCodes.CapabilityMisclassified;
        var expected = "gs.contract.capability.unknown|gs.contract.capability.notEntitled|gs.contract.capability.misclassified";
        Record("TheCapabilityCodesAreStable", codes == expected,
            codes == expected
                ? $"The three capability codes are {codes}."
                : $"The capability codes are {codes} instead of {expected}.");

        // An unregistered capability cannot be one the subject is entitled to
        // use, so the unknown refusal is the whole answer even when the
        // entitlement set names the capability.
        var unregistered = TransitionContractValidator.Admit(new TransitionAdmissionRequest(
            contract, contract.Plugin, scope, scope, new[] { "component.other" }, null, registered));
        var unknownOnly = unregistered.Any(diagnostic => diagnostic.Code == TransitionContractDiagnosticCodes.CapabilityUnknown)
                          && unregistered.All(diagnostic => diagnostic.Code != TransitionContractDiagnosticCodes.CapabilityNotEntitled);
        Record("AnUnregisteredCapabilityIsStillUnknown", unknownOnly,
            unknownOnly
                ? $"The unregistered capability '{contract.Capability}' was refused as unknown and never as not entitled."
                : $"The unregistered admission reported: {Describe(unregistered)}");

        // The capability exists; the subject may not use it.
        var notEntitled = TransitionContractValidator.Admit(new TransitionAdmissionRequest(
            contract, contract.Plugin, scope, scope, registered, null, Array.Empty<string>()));
        var refusal = notEntitled.FirstOrDefault(
            diagnostic => diagnostic.Code == TransitionContractDiagnosticCodes.CapabilityNotEntitled);
        var named = refusal is not null && refusal.Message.Contains(contract.Capability, StringComparison.Ordinal);
        var notEntitledOnly = named
                              && notEntitled.All(diagnostic => diagnostic.Code != TransitionContractDiagnosticCodes.CapabilityUnknown);
        Record("ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled", notEntitledOnly,
            notEntitledOnly
                ? $"The registered capability '{contract.Capability}' was refused as not entitled and not as unknown."
                : $"The not-entitled admission reported: {Describe(notEntitled)}");

        // The host that passes no entitlement declines to constrain the subject,
        // so the admission is the one it had before this scope.
        var absent = TransitionContractValidator.Admit(new TransitionAdmissionRequest(
            contract, contract.Plugin, scope, scope, registered));
        var admitted = absent.Count == 0;
        Record("AnAbsentEntitlementAdmitsAsBefore", admitted,
            admitted
                ? $"The registered capability '{contract.Capability}' was admitted with no entitlement input."
                : $"The absent-entitlement admission reported: {Describe(absent)}");

        // An entitled subject is admitted. The misclassified refusal is a
        // statement about the capability name, not about the subject, so it
        // still fires for an unregistered kernel-namespace capability outside
        // the fixed set and is never replaced by the not-entitled refusal.
        var entitled = TransitionContractValidator.Admit(new TransitionAdmissionRequest(
            contract, contract.Plugin, scope, scope, registered, null, registered));
        var kernel = TransitionContractValidator.Admit(new TransitionAdmissionRequest(
            contract with { Capability = "client.unknown-step" }, contract.Plugin, scope, scope,
            new[] { "client.other" }, null, new[] { "client.unknown-step" }));
        var independent = entitled.Count == 0
                          && kernel.Any(diagnostic => diagnostic.Code == TransitionContractDiagnosticCodes.CapabilityMisclassified)
                          && kernel.All(diagnostic => diagnostic.Code != TransitionContractDiagnosticCodes.CapabilityNotEntitled);
        Record("AnEntitledCapabilityIsAdmitted", independent,
            independent
                ? $"The entitled capability was admitted, and 'client.unknown-step' was still refused as misclassified without a not-entitled refusal."
                : $"The entitled admission reported: {Describe(entitled)}; the kernel admission reported: {Describe(kernel)}");

        return Task.CompletedTask;
    }

    private void Record(string key, bool outcome, string diagnostic)
    {
        results.RemoveAll(result => result.Key == key);
        results.Add(new global::LowlandTech.Core.Tests.Refinement.ResultCase(
            key, outcome ? "Observed" : "NotObserved", diagnostic));
        switch (key)
        {
            case "TheCapabilityCodesAreStable":
                TheCapabilityCodesAreStable = outcome;
                break;
            case "AnUnregisteredCapabilityIsStillUnknown":
                AnUnregisteredCapabilityIsStillUnknown = outcome;
                break;
            case "ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled":
                ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled = outcome;
                break;
            case "AnAbsentEntitlementAdmitsAsBefore":
                AnAbsentEntitlementAdmitsAsBefore = outcome;
                break;
            case "AnEntitledCapabilityIsAdmitted":
                AnEntitledCapabilityIsAdmitted = outcome;
                break;
        }
    }

    private static string Describe(IReadOnlyList<TransitionContractDiagnostic> diagnostics)
        => diagnostics.Count == 0 ? "nothing was refused" : string.Join("; ", diagnostics);

    private static string ReadFixtureDocument()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "fixtures", FixtureFolder, FixtureName);
        if (!File.Exists(path)) throw new FileNotFoundException($"The Backend parity fixture '{FixtureName}' is missing.", path);
        var root = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        if (root["fixture"]!.GetValue<string>() != Path.GetFileNameWithoutExtension(FixtureName))
            throw new InvalidOperationException($"The fixture '{FixtureName}' does not carry its own name.");
        return root["document"]!.AsObject().ToJsonString();
    }
}
