using Microsoft.Data.SqlClient;

namespace desktop.DataBase;

internal static class Database
{
    // Update Server name if your SQL Server instance is different (e.g. .\\SQLEXPRESS or localhost).
    public const string ConnectionString =
        "Server=localhost\\SQLEXPRESS;Database=StudentFeeDb;Integrated Security=True;TrustServerCertificate=True;";

    private static readonly object SchemaLock = new();
    private static bool _schemaReady;

    public static SqlConnection CreateConnection()
    {
        EnsureSchema();
        return new SqlConnection(ConnectionString);
    }

    public static void EnsureSchema()
    {
        if (_schemaReady)
        {
            return;
        }

        lock (SchemaLock)
        {
            if (_schemaReady)
            {
                return;
            }

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            // Run each DDL check in its own command batch so SQL Server compiles newly added columns cleanly.
            ExecuteNonQuery(conn, @"
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id         INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        Name       NVARCHAR(100) NOT NULL,
        RollNo     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Students_RollNo UNIQUE,
        TotalFee   INT           NOT NULL,
        PaidFee    INT           NOT NULL,
        PendingFee INT           NOT NULL,
        Username   NVARCHAR(50)  NULL,
        Password   NVARCHAR(100) NULL,
        CONSTRAINT CK_Students_Fees CHECK (
            TotalFee >= 0 AND PaidFee >= 0 AND PendingFee >= 0 AND PaidFee + PendingFee = TotalFee
        )
    );
END");

            ExecuteNonQuery(conn, @"
IF COL_LENGTH('dbo.Students', 'Username') IS NULL
    ALTER TABLE dbo.Students ADD Username NVARCHAR(50) NULL;");

            ExecuteNonQuery(conn, @"
IF COL_LENGTH('dbo.Students', 'Password') IS NULL
    ALTER TABLE dbo.Students ADD Password NVARCHAR(100) NULL;");

            ExecuteNonQuery(conn, @"
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_Students_Username' AND object_id = OBJECT_ID('dbo.Students')
)
BEGIN
    CREATE UNIQUE INDEX UX_Students_Username
    ON dbo.Students(Username)
    WHERE Username IS NOT NULL;
END");

            _schemaReady = true;
        }
    }

    private static void ExecuteNonQuery(SqlConnection conn, string sql)
    {
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
