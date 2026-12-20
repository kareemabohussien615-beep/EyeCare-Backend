using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Appointments;

internal static class DbErrors
{
    /// <summary>A unique index rejected the row (SQL Server errors 2601 and 2627).</summary>
    public static bool IsUniqueViolation(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };

    /// <summary>A foreign key or check constraint rejected the change (SQL Server error 547).</summary>
    public static bool IsConstraintViolation(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 547 };
}
