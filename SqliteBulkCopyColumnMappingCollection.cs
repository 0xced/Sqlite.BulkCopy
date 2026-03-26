using System.Collections.ObjectModel;
using System.Diagnostics;

namespace System.Data.Common;

public class SqliteBulkCopyColumnMappingCollection : Collection<SqliteBulkCopyColumnMapping>
{
    private enum MappingSchema
    {
        Undefined = 0,
        NamesNames = 1,
        NamesOrdinals = 2,
        OrdinalsNames = 3,
        OrdinalsOrdinals = 4,
    }

    private MappingSchema _mappingSchema = MappingSchema.Undefined;

    internal SqliteBulkCopyColumnMappingCollection()
    {
    }

    internal bool ReadOnly { get; set; }

    public new SqliteBulkCopyColumnMapping Add(SqliteBulkCopyColumnMapping bulkCopyColumnMapping)
    {
        AssertWriteAccess();
        Debug.Assert(string.IsNullOrEmpty(bulkCopyColumnMapping.SourceColumn) || bulkCopyColumnMapping._internalSourceColumnOrdinal == -1, "BulkLoadAmbiguousSourceColumn");
        if ((string.IsNullOrEmpty(bulkCopyColumnMapping.SourceColumn) && bulkCopyColumnMapping.SourceOrdinal == -1)
            || (string.IsNullOrEmpty(bulkCopyColumnMapping.DestinationColumn) && bulkCopyColumnMapping.DestinationOrdinal == -1))
        {
            throw new InvalidOperationException("The given ColumnMapping does not match up with any column in the source or destination.");
        }

        base.Add(bulkCopyColumnMapping);
        return bulkCopyColumnMapping;
    }

    public SqliteBulkCopyColumnMapping Add(string sourceColumn, string destinationColumn)
    {
        AssertWriteAccess();
        return Add(new SqliteBulkCopyColumnMapping(sourceColumn, destinationColumn));
    }

    public SqliteBulkCopyColumnMapping Add(int sourceColumnIndex, string destinationColumn)
    {
        AssertWriteAccess();
        return Add(new SqliteBulkCopyColumnMapping(sourceColumnIndex, destinationColumn));
    }

    public SqliteBulkCopyColumnMapping Add(string sourceColumn, int destinationColumnIndex)
    {
        AssertWriteAccess();
        return Add(new SqliteBulkCopyColumnMapping(sourceColumn, destinationColumnIndex));
    }

    public SqliteBulkCopyColumnMapping Add(int sourceColumnIndex, int destinationColumnIndex)
    {
        AssertWriteAccess();
        return Add(new SqliteBulkCopyColumnMapping(sourceColumnIndex, destinationColumnIndex));
    }

    private void AssertWriteAccess()
    {
        if (ReadOnly)
        {
            throw new InvalidOperationException("The mapped collection is in use and cannot be accessed at this time.");
        }
    }

    public new void Clear()
    {
        AssertWriteAccess();
        base.Clear();
    }

    internal void CreateDefaultMapping(int columnCount)
    {
        for (var i = 0; i < columnCount; i++)
        {
            base.Add(new SqliteBulkCopyColumnMapping(i, i));
        }
    }

    public new void Insert(int index, SqliteBulkCopyColumnMapping value)
    {
        AssertWriteAccess();
        base.Insert(index, value);
    }

    public new void Remove(SqliteBulkCopyColumnMapping value)
    {
        AssertWriteAccess();
        base.Remove(value);
    }

    public new void RemoveAt(int index)
    {
        AssertWriteAccess();
        base.RemoveAt(index);
    }

    internal void ValidateCollection()
    {
        foreach (var a in Items)
        {
            var mappingSchema = a.SourceOrdinal != -1
                ? a.DestinationOrdinal != -1 ? MappingSchema.OrdinalsOrdinals : MappingSchema.OrdinalsNames
                : a.DestinationOrdinal != -1 ? MappingSchema.NamesOrdinals : MappingSchema.NamesNames;

            if (_mappingSchema == MappingSchema.Undefined)
            {
                _mappingSchema = mappingSchema;
            }
            else if (_mappingSchema != mappingSchema)
            {
                throw new InvalidOperationException("Mappings must be either all name or all ordinal based.");
            }
        }
    }
}