using System;

namespace KvizWebServer.Exceptions
{
    public class MissingValuesException : Exception
    {
        public MissingValuesException(string message) : base(message) { }

        public MissingValuesException(string entityName, string identifier) : base($"Missing values from {entityName} with identifier '{identifier}'.") { }
    }
}
