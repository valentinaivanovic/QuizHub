using System;

namespace KvizWebServer.Exceptions
{
    public class DataNotDeletedException : Exception
    {
        public DataNotDeletedException(string message) : base(message) { }

        public DataNotDeletedException(string entityName, string identifier) : base($"Failed to delete {entityName} with identifier '{identifier}'. No changes were detected.") { }
    }
}
