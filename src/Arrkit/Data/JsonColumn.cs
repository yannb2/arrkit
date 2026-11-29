using System.Data;
using System.Text.Json;
using Dapper;

namespace Arrkit.Data;

/// <summary>
/// Stores a C# object as JSON in a TEXT column and reads it back, for the flexible parts of a row
/// (a profile's track rules, a job's options). Register each type once at start-up:
/// <c>JsonColumn.Register&lt;TrackRules&gt;();</c> then Dapper maps that property both ways.
/// </summary>
public static class JsonColumn
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false,
    };

    public static void Register<T>() => SqlMapper.AddTypeHandler(new Handler<T>());

    private sealed class Handler<T> : SqlMapper.TypeHandler<T>
    {
        public override void SetValue(IDbDataParameter parameter, T? value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value is null ? DBNull.Value : JsonSerializer.Serialize(value, Options);
        }

        public override T? Parse(object value) => value switch
        {
            string text when !string.IsNullOrWhiteSpace(text) => JsonSerializer.Deserialize<T>(text, Options),
            _ => default,
        };
    }
}
