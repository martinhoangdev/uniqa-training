using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Spec: specs/001-blokovane-domeny.md. Each test names the criterion it covers.</summary>
public sealed class BlockedEmailDomainTests
{
    private readonly FakeUserRepository _repository = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("eva@burner.test")]
    [InlineData("eva@BURNER.Test")]
    public async Task Create_with_blocked_domain_is_invalid(string email)
    {
        // K1, K3: the list itself is written in upper case on purpose.
        var result = await Service("Burner.TEST").CreateAsync(new CreateUserCommand(email, "Eva", null, null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("email");
        _repository.Users.ShouldBeEmpty();
    }

    [Fact]
    public async Task Subdomain_is_blocked()
    {
        // K2
        var result = await Service("burner.test").CreateAsync(new CreateUserCommand("eva@mail.burner.test", "Eva", null, null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
    }

    [Theory]
    [InlineData("eva@notburner.test")]
    [InlineData("eva@burner.test.example.test")]
    public async Task Domain_that_only_resembles_a_blocked_one_is_allowed(string email)
    {
        // K2
        var result = await Service("burner.test").CreateAsync(new CreateUserCommand(email, "Eva", null, null), Ct);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Update_to_blocked_domain_is_invalid()
    {
        // K4
        var anna = _repository.Add("anna@example.test", "Anna");

        var result = await Service("burner.test").UpdateAsync(new UpdateUserCommand(anna.Id, "anna@burner.test", "Anna", null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        anna.Email.ShouldBe("anna@example.test");
    }

    [Fact]
    public async Task Existing_blocked_email_can_be_kept_in_other_case()
    {
        // K5
        var old = _repository.Add("old@burner.test", "Old");

        var result = await Service("burner.test").UpdateAsync(new UpdateUserCommand(old.Id, " OLD@Burner.test ", "Renamed", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        old.Name.ShouldBe("Renamed");
    }

    [Fact]
    public async Task Move_to_another_blocked_domain_is_invalid()
    {
        // K6
        var old = _repository.Add("old@burner.test", "Old");

        var result = await Service("burner.test", "trash-mail.test")
            .UpdateAsync(new UpdateUserCommand(old.Id, "old@trash-mail.test", "Old", null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
    }

    [Fact]
    public async Task Without_a_list_nothing_is_blocked()
    {
        // K7: the service created the old way, with three parameters.
        var service = new UserService(_repository, TimeProvider.System, NullLogger<UserService>.Instance);

        var result = await service.CreateAsync(new CreateUserCommand("eva@burner.test", "Eva", null, null), Ct);

        result.IsSuccess.ShouldBeTrue();
    }

    private UserService Service(params string[] blockedDomains) =>
        new(_repository, TimeProvider.System, NullLogger<UserService>.Instance, new EmailDomainPolicy(blockedDomains));
}
