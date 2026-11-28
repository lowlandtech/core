namespace LowlandTech.Core.Tests.CORE0018.CapabilityEntitlement.US01.Contract;

[Trait("CORE", "0018"), Trait("US", "01"), Trait("SC", "01")]
[UserStory("01", "The capability admission distinguishes an unknown capability from an unentitled one")]
public sealed class SC01_TheAdmissionDistinguishesAnUnentitledCapability(global::LowlandTech.Core.Tests.Refinement.ScenarioFixture<UseCases.CapabilityEntitlementUseCase> fixture) : global::LowlandTech.Core.Tests.Refinement.UseCaseScenario<UseCases.CapabilityEntitlementUseCase>(fixture)
{
    [Given("the host document that declares a capability and the registration and entitlement of the host")]
    protected override Task GivenAsync() => UseCase.ArrangeAsync();

    [When("the host admits the document with its registration and its subject entitlement")]
    protected override Task WhenAsync() => UseCase.InvokeAsync();

    [Then("Result.TheCapabilityCodesAreStable should be true")]
    [Trait("UAC", "01"), Fact(DisplayName = "UAC01: the three capability codes should be stable")]
    public void UAC01_TheCapabilityCodesAreStable() => Result.TheCapabilityCodesAreStable.ShouldBe(true, Result.Diagnostic("TheCapabilityCodesAreStable"));

    [Then("Result.AnUnregisteredCapabilityIsStillUnknown should be true")]
    [Trait("UAC", "02"), Fact(DisplayName = "UAC02: an unregistered capability should still be unknown")]
    public void UAC02_AnUnregisteredCapabilityIsStillUnknown() => Result.AnUnregisteredCapabilityIsStillUnknown.ShouldBe(true, Result.Diagnostic("AnUnregisteredCapabilityIsStillUnknown"));

    [Then("Result.ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled should be true")]
    [Trait("UAC", "03"), Fact(DisplayName = "UAC03: a registered capability the subject may not use should be not entitled")]
    public void UAC03_ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled() => Result.ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled.ShouldBe(true, Result.Diagnostic("ARegisteredCapabilityTheSubjectMayNotUseIsNotEntitled"));

    [Then("Result.AnAbsentEntitlementAdmitsAsBefore should be true")]
    [Trait("UAC", "04"), Fact(DisplayName = "UAC04: an absent entitlement should admit as before")]
    public void UAC04_AnAbsentEntitlementAdmitsAsBefore() => Result.AnAbsentEntitlementAdmitsAsBefore.ShouldBe(true, Result.Diagnostic("AnAbsentEntitlementAdmitsAsBefore"));

    [Then("Result.AnEntitledCapabilityIsAdmitted should be true")]
    [Trait("UAC", "05"), Fact(DisplayName = "UAC05: an entitled capability should be admitted and misclassified should stay independent")]
    public void UAC05_AnEntitledCapabilityIsAdmitted() => Result.AnEntitledCapabilityIsAdmitted.ShouldBe(true, Result.Diagnostic("AnEntitledCapabilityIsAdmitted"));
}

