using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.UnitTests.Users;

/// <summary>Spec: specs/001-hromadne-vytvorenie.md. Each test names the criterion it covers.</summary>
public sealed class CreateBatchTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public CreateBatchTests()
    {
        _service = new UserService(_repository, new FixedTimeProvider(Now), NullLogger<UserService>.Instance);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Valid_batch_creates_all_users_in_input_order()
    {
        // K1
        var result = await _service.CreateBatchAsync(
            [Command("zuzana@example.test", "Zuzana"), Command("adam@example.test", "Adam", UserRole.Admin)], "admin-1", Ct);

        result.IsSuccess.ShouldBeTrue();
        var created = result.Value.ShouldNotBeNull();
        created.Select(u => u.Email).ShouldBe(["zuzana@example.test", "adam@example.test"]);
        created.Select(u => u.Role).ShouldBe([UserRole.User, UserRole.Admin]);
        created.ShouldAllBe(u => u.CreatedAt == Now);
        _repository.Users.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Invalid_items_are_all_reported_by_index_and_nothing_is_created()
    {
        // K2, K3
        var result = await _service.CreateBatchAsync(
            [Command("zuzana@example.test", "  "), Command("adam@example.test", "Adam"), Command("not-an-email", "Marek")], null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldBe(["users[0].name", "users[2].email"], ignoreOrder: true);
        _repository.Users.ShouldBeEmpty();
    }

    [Fact]
    public async Task Duplicate_in_batch_names_the_second_occurrence()
    {
        // K4
        var result = await _service.CreateBatchAsync(
            [Command("anna@example.test", "Anna"), Command(" ANNA@Example.test ", "Anna Two")], null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldBe(["users[1].email"]);
        _repository.Users.ShouldBeEmpty();
    }

    [Fact]
    public async Task Format_error_and_duplicate_are_reported_together()
    {
        // K3, K4
        var result = await _service.CreateBatchAsync(
            [Command("not-an-email", "Bad"), Command("anna@example.test", "Anna"), Command("ANNA@example.test", "Anna Two")], null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldBe(["users[0].email", "users[2].email"], ignoreOrder: true);
        _repository.Users.ShouldBeEmpty();
    }

    [Fact]
    public async Task Null_item_is_reported_by_index()
    {
        // K2
        var result = await _service.CreateBatchAsync([null], null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldBe(["users[0]"]);
        _repository.Users.ShouldBeEmpty();
    }

    [Fact]
    public async Task Email_existing_in_database_is_a_conflict_and_nothing_is_created()
    {
        // K5
        _repository.Add("anna@example.test", "Anna");

        var result = await _service.CreateBatchAsync(
            [Command("zuzana@example.test", "Zuzana"), Command("ANNA@example.test", "Anna Again")], null, Ct);

        result.Status.ShouldBe(ResultStatus.Conflict);
        result.Error.ShouldNotBeNull().ShouldContain("anna@example.test");
        _repository.Users.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task Batch_must_have_1_to_100_users(int count)
    {
        // K6
        var commands = Enumerable.Range(1, count).Select(i => Command($"u{i}@example.test", $"User {i}")).ToList();

        var result = await _service.CreateBatchAsync(commands, null, Ct);

        result.Status.ShouldBe(ResultStatus.Invalid);
        result.Errors.Keys.ShouldBe(["users"]);
        _repository.Users.ShouldBeEmpty();
    }

    private static CreateUserCommand Command(string email, string name, UserRole? role = null) =>
        new(email, name, role, CallerId: null);
}
