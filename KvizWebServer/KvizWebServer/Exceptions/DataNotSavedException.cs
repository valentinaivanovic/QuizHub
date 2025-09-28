using System;

namespace KvizWebServer.Exceptions
{
    public class DataNotSavedException : Exception
    {
        public DataNotSavedException(string message) : base(message) { }

        public DataNotSavedException(string entityName, string identifier) : base($"Failed to save {entityName} with identifier '{identifier}'. No changes were detected.") { }
    }
}
