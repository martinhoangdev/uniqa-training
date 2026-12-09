using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Bug report from support: HR admin cannot fix a typo in the name of a user created this morning.</summary>
public sealed class EmailChangeBugReportTests
{
    private static readonly DateTimeOffset ThisAfternoon = new(2026, 11, 19, 14, 0, 0, TimeSpan.FromHours(1));
    private static readonly DateTimeOffset ThisMorning = new(2026, 11, 19, 7, 30, 0, TimeSpan.FromHours(1));

    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public EmailChangeBugReportTests()
    {
        _service = new UserService(_repository, new FixedTimeProvider(ThisAfternoon), NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("Eva.Kralova@Example.test")]
    [InlineData(" eva.kralova@example.test ")]
    public async Task Name_fix_with_the_same_email_in_other_form_on_registration_day_is_allowed(string sameEmail)
    {
        var eva = _repository.Add("eva.kralova@example.test", "Eva Kralova");
        eva.CreatedAt = ThisMorning;

        var result = await _service.UpdateAsync(new UpdateUserCommand(eva.Id, sameEmail, "Eva Králová", null), Ct);

        result.Errors.ShouldBeEmpty();
        result.IsSuccess.ShouldBeTrue();
        eva.Name.ShouldBe("Eva Králová");
    }
}
