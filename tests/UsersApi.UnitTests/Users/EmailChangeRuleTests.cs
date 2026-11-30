using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Email can be changed at the earliest 24 hours after registration.</summary>
public sealed class EmailChangeRuleTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public EmailChangeRuleTests()
    {
        _service = new UserService(_repository, new FixedTimeProvider(Now), NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Email_change_one_hour_after_registration_is_rejected()
    {
        var eva = Registered(TimeSpan.FromHours(1));

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva", null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("email");
        eva.Email.ShouldBe("eva@example.test");
    }

    [Fact]
    public async Task Email_change_25_hours_after_registration_is_allowed()
    {
        var eva = Registered(TimeSpan.FromHours(25));

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva.new@example.test", "Eva", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        eva.Email.ShouldBe("eva.new@example.test");
    }

    [Fact]
    public async Task Name_change_one_hour_after_registration_is_allowed()
    {
        var eva = Registered(TimeSpan.FromHours(1));

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, "eva@example.test", "Eva Renamed", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Renamed");
    }

    [Theory]
    [InlineData("EVA@Example.test")]
    [InlineData(" eva@example.test ")]
    public async Task Same_email_in_other_form_is_not_a_change(string sameEmail)
    {
        // Bug report from support: the form sends the email as typed at registration.
        var eva = Registered(TimeSpan.FromHours(1));

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, sameEmail, "Eva Renamed", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Renamed");
    }

    private User Registered(TimeSpan ago)
    {
        var user = _repository.Add("eva@example.test", "Eva");
        user.CreatedAt = Now - ago;
        return user;
    }
}
