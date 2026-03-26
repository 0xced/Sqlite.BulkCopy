# Sqlite.BulkCopy

This project was started because I needed to bulk insert some data in SQLite for my [SwissStreetDirectory](https://github.com/0xced/SwissStreetDirectory) toy project.

Microsoft provides some documentation on how [bulk insert](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/bulk-insert) can be achieved with a 23-lines sample code. How hard would it be to turn that specific code into a full-fledged `SqliteBulkCopy` implementation, modeled after the [SqlBulkCopy](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlbulkcopy) class? Well it turns out it's a lot of work!

This is probably why Microsoft provides only this light documentation. 😄

Here it is, in case my overengineering urge resurfaces. But let's be honest, it will most probably stay in this unfinished state forever.