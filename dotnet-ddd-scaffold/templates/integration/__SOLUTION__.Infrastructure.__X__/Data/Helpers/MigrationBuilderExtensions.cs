using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore.Migrations;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure.__X__.Data.Helpers;

internal static class MigrationBuilderExtensions
{
    public static void SqlFromScript<T>(this MigrationBuilder builder, string scriptFileName, bool convertCreateToAlter = false) where T : IMigrationScript
    {
        var type = typeof(T)?.BaseType?.GetProperty("Type")?.GetValue(null)?.ToString();
        var domain = typeof(T)?.GetProperty("Domain")?.GetValue(null)?.ToString();

        Guard.Against.NullOrEmpty(type);
        Guard.Against.NullOrEmpty(domain);

        var resourceFilePath = $"__SOLUTION__.Infrastructure.__X__.Data.{type}.{domain}.{scriptFileName}.sql";

        try
        {
            var assembly = System.Reflection.Assembly.GetAssembly(typeof(MigrationBuilderExtensions));

            Guard.Against.Null(assembly);
            using var stream = assembly.GetManifestResourceStream(resourceFilePath);

            Guard.Against.Null(stream);
            using var reader = new StreamReader(stream);

            var sqlScript = reader
                .ReadToEnd()
                .Replace("'", "''", StringComparison.InvariantCulture);

            if (convertCreateToAlter && sqlScript.StartsWith("CREATE ", StringComparison.CurrentCultureIgnoreCase))
            {
                sqlScript = $"ALTER {sqlScript[7..]}";
            }

            builder.Sql($"EXEC(N'{sqlScript}')");
        }
        catch (ArgumentNullException ex)
        {
            if (ex.Message.Contains("Value cannot be null. (Parameter 'stream')", StringComparison.InvariantCulture))
                throw new ArgumentNullException($"Embedded resource '{resourceFilePath}' is missing", ex);

            throw;
        }
    }

    internal static void DropView(this MigrationBuilder builder, string constantName)
    {
        builder.Sql($"EXEC(N'DROP VIEW {constantName}')");
    }

    internal static void DropProcedure(this MigrationBuilder builder, string constantName)
    {
        builder.Sql($"EXEC(N'DROP PROCEDURE {constantName}')");
    }
}
