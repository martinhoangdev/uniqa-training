using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;
using UsersApi.UnitTests.Users;

namespace UsersApi.UnitTests.Blok4;

/// <summary>
/// Hidden tests for the debugging exercise, Day 2, Block 4. Run them after the participant's fix.
/// Bug report: a user registered this morning cannot fix a typo in her name,
/// because the form sends her email as she typed it at registration (Eva.Kralova@Example.test).
/// </summary>
public sealed class Blok4EmailChangeBugTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 15, 0, 0, TimeSpan.Zero);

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

        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Králová");
    }

    [Fact]
    public async Task Same_email_with_spaces_within_24_hours_is_not_a_change()
    {
        // A case-insensitive comparison of the raw value is not enough: the email is also trimmed.
        var eva = RegisteredThisMorning();

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, " eva.kralova@example.test ", "Eva Králová", null), Ct);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Real_email_change_within_24_hours_is_still_rejected()
    {
        // Removing or skipping the rule is not a fix.
        var eva = RegisteredThisMorning();

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva Králová", null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        eva.Email.ShouldBe("eva.kralova@example.test");
    }

    [Fact]
    public async Task Email_change_exactly_24_hours_after_registration_is_allowed()
    {
        var eva = _repository.Add("eva.kralova@example.test", "Eva Kralova");
        eva.CreatedAt = Now - TimeSpan.FromHours(24);

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva", null), Ct);

        result.IsSuccess.ShouldBeTrue();
    }

    private User RegisteredThisMorning()
    {
        var eva = _repository.Add("eva.kralova@example.test", "Eva Kralova");
        eva.CreatedAt = new DateTimeOffset(2026, 11, 19, 7, 30, 0, TimeSpan.Zero);
        return eva;
    }
}
