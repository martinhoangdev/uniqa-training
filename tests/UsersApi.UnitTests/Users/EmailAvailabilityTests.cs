using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Spec: specs/001-dostupnost-emailu.md. Each test names the criterion it covers.</summary>
public sealed class EmailAvailabilityTests
{
    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public EmailAvailabilityTests()
    {
        _service = new UserService(_repository, TimeProvider.System, NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Unused_email_is_available_and_normalized()
    {
        // K1, K2
        var result = await _service.CheckEmailAvailabilityAsync(" New.Person@Example.TEST ", excludeId: null, Ct);

        result.Value.ShouldBe(new EmailAvailability("new.person@example.test", Available: true));
    }

    [Fact]
    public async Task Taken_email_in_other_case_is_not_available()
    {
        // K2
        _repository.Add("anna@example.test", "Anna");

        var result = await _service.CheckEmailAvailabilityAsync("ANNA@Example.test", excludeId: null, Ct);

        result.Value!.Available.ShouldBeFalse();
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Invalid_or_missing_email_is_invalid(string? email)
    {
        // K3
        var result = await _service.CheckEmailAvailabilityAsync(email, excludeId: null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("email");
    }

    [Fact]
    public async Task Own_email_is_available_when_excluded()
    {
        // K4
        var anna = _repository.Add("anna@example.test", "Anna");

        var result = await _service.CheckEmailAvailabilityAsync("anna@example.test", anna.Id, Ct);

        result.Value!.Available.ShouldBeTrue();
    }

    [Fact]
    public async Task Email_of_another_user_stays_taken_with_exclusion()
    {
        // K4
        _repository.Add("anna@example.test", "Anna");
        var peter = _repository.Add("peter@example.test", "Peter");

        var result = await _service.CheckEmailAvailabilityAsync("anna@example.test", peter.Id, Ct);

        result.Value!.Available.ShouldBeFalse();
    }

    [Fact]
    public async Task Unknown_excluded_user_is_not_found()
    {
        // K5
        var result = await _service.CheckEmailAvailabilityAsync("anna@example.test", excludeId: 42, Ct);

        result.Status.ShouldBe(ResultStatus.NotFound);
    }
}
