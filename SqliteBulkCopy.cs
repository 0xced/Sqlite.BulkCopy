using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common;

/// <summary>
/// Lets you efficiently bulk load an SQLite table with data from another source.
/// </summary>
/// <seealso href="https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/bulk-insert">Bulk insert</seealso>
/// <remarks>Loosely modeled after the <see href="https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlbulkcopy">SqlBulkCopy</see> class.</remarks>
/// <param name="connection">The already open <see cref="DbConnection" /> instance that will be used to perform the bulk copy operation.</param>
public class SqliteBulkCopy(DbConnection connection)
{
    // See https://voidstar.tech/sqlite_insert_speed/ for possible optimizations

    private readonly DbConnection _connection = connection ?? throw new ArgumentNullException(nameof(connection));

    private DbCommand? _command;
    private int[]? _ordinals;
    private SqliteBulkCopyColumnMappingCollection _localColumnMappings = [];

    public required string DestinationTableName { get; init; }

    public SqliteBulkCopyColumnMappingCollection ColumnMappings { get; } = [];

    public void WriteToServer(DbDataReader dataReader, CancellationToken cancellationToken = default)
    {
        SetupColumnMappings(dataReader.FieldCount);

        while (dataReader.Read())
        {
            cancellationToken.ThrowIfCancellationRequested();
            Insert(dataReader);
        }
    }

    /// <summary>
    /// The asynchronous version of <see cref="WriteToServer"/>, which copies all rows in the supplied <see cref="DbDataReader"/> to a destination table
    /// specified by the <see cref="DestinationTableName"/> property of the <see cref="SqliteBulkCopy"/> object.
    /// </summary>
    public async Task WriteToServerAsync(DbDataReader dataReader, CancellationToken cancellationToken = default)
    {
        // TODO: Introduce SqliteBulkCopyOptions modeled after SqlBulkCopyOptions and check for the UseInternalTransaction flag to control the transaction?
        // await using var transaction = await _connection.BeginTransactionAsync(cancellationToken);

        SetupColumnMappings(dataReader.FieldCount);

        while (await dataReader.ReadAsync(cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();
            await InsertAsync(dataReader, cancellationToken);
        }

        // await transaction.CommitAsync(cancellationToken);
    }

    private void Insert(DbDataReader dataReader)
    {
        var schema = dataReader.GetColumnSchema();
        if (_command == null || _ordinals == null)
        {
            (_command, _ordinals) = GetInsertCommandAndOrdinals(schema);
        }

        var i = 0;
        foreach (var ordinal in _ordinals)
        {
            _command.Parameters[i++].Value = dataReader.GetValue(ordinal);
        }

        _command.ExecuteNonQuery();
    }

    private async Task InsertAsync(DbDataReader dataReader, CancellationToken cancellationToken)
    {
        var schema = await dataReader.GetColumnSchemaAsync(cancellationToken);
        if (_command == null || _ordinals == null)
        {
            (_command, _ordinals) = GetInsertCommandAndOrdinals(schema);
        }

        for (var i = 0; i < _command.Parameters.Count; i++)
        {
            _command.Parameters[i].Value = dataReader.GetValue(_ordinals[i]);
        }

        await _command.ExecuteNonQueryAsync(cancellationToken);
    }

    private void SetupColumnMappings(int columnCount)
    {
        ColumnMappings.ReadOnly = true;
        _localColumnMappings = ColumnMappings;
        if (ColumnMappings.Count > 0)
        {
            _localColumnMappings.ValidateCollection();
        }
        else
        {
            _localColumnMappings = [];
            _localColumnMappings.CreateDefaultMapping(columnCount);
        }
    }

    private (DbCommand, int[]) GetInsertCommandAndOrdinals(ReadOnlyCollection<DbColumn> schema)
    {
        var columns = new List<SqliteDbColumn>();
        foreach (var columnMapping in _localColumnMappings)
        {
            if (string.IsNullOrEmpty(columnMapping.SourceColumn) || string.IsNullOrEmpty(columnMapping.DestinationColumn))
            {
                throw new NotImplementedException("Only names/names mapping is currently implemented.");
            }

            var sourceColumn = schema.Single(e => e.ColumnName == columnMapping.SourceColumn);
            columns.Add(new SqliteDbColumn(columnMapping.DestinationColumn, sourceColumn.ColumnOrdinal ?? -1));
        }

        var ordinals = columns.Select(e => e.ColumnOrdinal).ToArray();
        var command = _connection.CreateCommand();
        static string ParameterName(int i) => $"${i+1}";
        var sql = $"INSERT INTO {DestinationTableName} ({string.Join(", ", columns.Select(c => c.ColumnName))}) VALUES ({string.Join(", ", Enumerable.Range(0, columns.Count).Select(ParameterName))})";
        command.CommandText = sql;
        for (var i = 0; i < columns.Count; i++)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = ParameterName(i);
            command.Parameters.Add(parameter);
        }
        command.Prepare();
        return (command, ordinals);
    }

    private record SqliteDbColumn(string ColumnName, int ColumnOrdinal);
}