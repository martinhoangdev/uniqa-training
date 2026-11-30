using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace UsersApi.Infrastructure.Data;

/// <summary>Stores a <see cref="DateTimeOffset"/> as UTC ticks and reads it back in UTC.</summary>
internal sealed class UtcTicksConverter() : ValueConverter<DateTimeOffset, long>(
    value => value.UtcTicks,
    ticks => new DateTimeOffset(ticks, TimeSpan.Zero));
