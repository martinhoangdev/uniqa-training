using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;
using UsersApi.UnitTests.Users;

namespace UsersApi.UnitTests.Blok4;

/// <summary>Hidden tests, Day 2, Block 4.</summary>
public sealed class Blok4EmailChangeBugTests
{
    private const string RuleMessage = "Email can be changed at the earliest 24 hours after registration.";

    private static readonly DateTimeOffset Now = new(2026, 11, 19, 15, 0, 0, TimeSpan.FromHours(1));

    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public Blok4EmailChangeBugTests()
    {
        _service = new UserService(_repository, new FixedTimeProvider(Now), NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Same_email_in_other_case_within_24_hours_is_not_a_change()
    {
        var eva = RegisteredThisMorning();

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "Eva.Kralova@Example.test", "Eva Králová", null), Ct);

        result.Errors.ShouldBeEmpty();
        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Králová");
        eva.Email.ShouldBe("eva.kralova@example.test");
    }

    [Fact]
    public async Task Same_email_with_spaces_within_24_hours_is_not_a_change()
    {
        // A case-insensitive comparison of the raw value is not enough: the email is also trimmed.
        var eva = RegisteredThisMorning();

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, " eva.kralova@example.test ", "Eva Králová", null), Ct);

        result.Errors.ShouldBeEmpty();
        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Králová");
        eva.Email.ShouldBe("eva.kralova@example.test");
    }

    [Fact]
    public async Task Real_email_change_within_24_hours_is_still_rejected()
    {
        // Removing the rule or skipping it when the name changes is not a fix.
        var eva = RegisteredThisMorning();

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva Králová", null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors["email"].ShouldContain(RuleMessage);
        eva.Email.ShouldBe("eva.kralova@example.test");
    }

    [Fact]
    public async Task Email_change_exactly_24_hours_after_registration_is_allowed()
    {
        var eva = _repository.Add("eva.kralova@example.test", "Eva Kralova");
        eva.CreatedAt = Now - TimeSpan.FromHours(24);

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        eva.Email.ShouldBe("eva.new@example.test");
    }

    private User RegisteredThisMorning()
    {
        var eva = _repository.Add("eva.kralova@example.test", "Eva Kralova");
        eva.CreatedAt = new DateTimeOffset(2026, 11, 19, 7, 30, 0, TimeSpan.FromHours(1));
        return eva;
    }
}
