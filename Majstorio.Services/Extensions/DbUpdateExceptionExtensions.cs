using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Majstorio.Services.Extensions;

public static class DbUpdateExceptionExtensions
{
    public static bool IsUniqueViolation(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };
}
