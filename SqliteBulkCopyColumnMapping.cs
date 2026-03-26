namespace System.Data.Common;

public sealed class SqliteBulkCopyColumnMapping
{
    internal string? _destinationColumnName;
    internal int _destinationColumnOrdinal;
    internal string? _sourceColumnName;
    internal int _sourceColumnOrdinal;

    // devnote: we don't want the user to detect the columnordinal after WriteToServer call.
    // _sourceColumnOrdinal(s) will be copied to _internalSourceColumnOrdinal when WriteToServer executes.
    internal int _internalDestinationColumnOrdinal;
    internal int _internalSourceColumnOrdinal; // -1 indicates an undetermined value

    public string DestinationColumn
    {
        get => _destinationColumnName ?? "";
        set
        {
            _destinationColumnOrdinal = _internalDestinationColumnOrdinal = -1;
            _destinationColumnName = value;
        }
    }

    public int DestinationOrdinal
    {
        get => _destinationColumnOrdinal;
        set
        {
            if (value >= 0)
            {
                _destinationColumnName = null;
                _destinationColumnOrdinal = _internalDestinationColumnOrdinal = value;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
    }

    public string SourceColumn
    {
        get => _sourceColumnName ?? "";
        set
        {
            _sourceColumnOrdinal = _internalSourceColumnOrdinal = -1;
            _sourceColumnName = value;
        }
    }

    public int SourceOrdinal
    {
        get => _sourceColumnOrdinal;
        set
        {
            if (value >= 0)
            {
                _sourceColumnName = null;
                _sourceColumnOrdinal = _internalSourceColumnOrdinal = value;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }
    }

    public SqliteBulkCopyColumnMapping()
    {
        _internalSourceColumnOrdinal = -1;
    }

    public SqliteBulkCopyColumnMapping(string sourceColumn, string destinationColumn)
    {
        SourceColumn = sourceColumn;
        DestinationColumn = destinationColumn;
    }

    public SqliteBulkCopyColumnMapping(int sourceColumnOrdinal, string destinationColumn)
    {
        SourceOrdinal = sourceColumnOrdinal;
        DestinationColumn = destinationColumn;
    }

    public SqliteBulkCopyColumnMapping(string sourceColumn, int destinationOrdinal)
    {
        SourceColumn = sourceColumn;
        DestinationOrdinal = destinationOrdinal;
    }

    public SqliteBulkCopyColumnMapping(int sourceColumnOrdinal, int destinationOrdinal)
    {
        SourceOrdinal = sourceColumnOrdinal;
        DestinationOrdinal = destinationOrdinal;
    }
}