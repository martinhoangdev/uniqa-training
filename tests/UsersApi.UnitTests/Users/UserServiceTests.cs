using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Business rules of user management, without HTTP or database.</summary>
public sealed class UserServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeUserRepository _repository = new();
    private readonly FakeGroupRepository _groups = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository, _groups, new FixedTimeProvider(Now), NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Create_trims_name_and_email_and_lowercases_email()
    {
        var result = await _service.CreateAsync(new CreateUserCommand("  Eva.Kral@Example.TEST ", "  Eva Kral  ", null, "admin-1"), Ct);

        result.IsSuccess.ShouldBeTrue();
        result.Value!.Email.ShouldBe("eva.kral@example.test");
        result.Value.Name.ShouldBe("Eva Kral");
    }

    [Fact]
    public async Task Create_sets_default_role_and_creation_time_from_clock()
    {
        var result = await _service.CreateAsync(new CreateUserCommand("eva@example.test", "Eva", null, "admin-1"), Ct);

        result.Value!.Role.ShouldBe(UserRole.User);
        result.Value.CreatedAt.ShouldBe(Now);
        result.Value.JobRole.ShouldBe("tester");
    }

    [Fact]
    public async Task Create_normalizes_an_explicit_job_role()
    {
        var result = await _service.CreateAsync(
            new CreateUserCommand("eva@example.test", "Eva", null, "admin-1", "  Developer "),
            Ct);

        result.Value!.JobRole.ShouldBe("developer");
    }

    [Fact]
    public async Task Update_job_role_rejects_an_empty_value()
    {
        var result = await _service.UpdateJobRoleAsync(new UpdateJobRoleCommand(7, " "), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("jobRole");
    }

    [Fact]
    public async Task Create_keeps_requested_admin_role()
    {
        var result = await _service.CreateAsync(new CreateUserCommand("eva@example.test", "Eva", UserRole.Admin, "admin-1"), Ct);

        result.Value!.Role.ShouldBe(UserRole.Admin);
    }

    [Theory]
    [InlineData("   ")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Create_rejects_empty_name_after_trim(string? name)
    {
        var result = await _service.CreateAsync(new CreateUserCommand("eva@example.test", name, null, "admin-1"), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("name");
    }

    [Fact]
    public async Task Create_accepts_100_characters_after_trim_and_rejects_101()
    {
        var ok = await _service.CreateAsync(new CreateUserCommand("a@example.test", "  " + new string('a', 100) + "  ", null, null), Ct);
        var tooLong = await _service.CreateAsync(new CreateUserCommand("b@example.test", new string('b', 101), null, null), Ct);

        ok.IsSuccess.ShouldBeTrue();
        tooLong.Errors.Keys.ShouldContain("name");
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("two@@example.test")]
    [InlineData(null)]
    public async Task Create_rejects_invalid_email(string? email)
    {
        var result = await _service.CreateAsync(new CreateUserCommand(email, "Eva", null, null), Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldContain("email");
    }

    [Fact]
    public async Task Create_returns_conflict_for_existing_email_in_other_case()
    {
        _repository.Add("anna@example.test", "Anna");

        var result = await _service.CreateAsync(new CreateUserCommand("ANNA@example.test", "Anna Two", null, null), Ct);

        result.Status.ShouldBe(ResultStatus.Conflict);
        _repository.Users.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Update_allows_keeping_own_email()
    {
        var anna = _repository.Add("anna@example.test", "Anna");

        var result = await _service.UpdateAsync(new UpdateUserCommand(anna.Id, "anna@example.test", "Anna Renamed", null), Ct);

        result.IsSuccess.ShouldBeTrue();
        result.Value!.Name.ShouldBe("Anna Renamed");
    }

    [Fact]
    public async Task Update_returns_conflict_for_email_of_another_user()
    {
        _repository.Add("anna@example.test", "Anna");
        var peter = _repository.Add("peter@example.test", "Peter");

        var result = await _service.UpdateAsync(new UpdateUserCommand(peter.Id, "anna@example.test", "Peter", null), Ct);

        result.Status.ShouldBe(ResultStatus.Conflict);
        peter.Email.ShouldBe("peter@example.test");
    }

    [Fact]
    public async Task Update_and_delete_return_not_found_for_unknown_id()
    {
        var update = await _service.UpdateAsync(new UpdateUserCommand(42, "x@example.test", "X", null), Ct);
        var delete = await _service.DeleteAsync(42, null, Ct);

        update.Status.ShouldBe(ResultStatus.NotFound);
        delete.Status.ShouldBe(ResultStatus.NotFound);
    }
}
