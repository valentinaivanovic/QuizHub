using System;

namespace KvizWebServer.Exceptions
{
    public class NotAvailableException : Exception
    {
        public NotAvailableException(string message) : base(message) { }

        public NotAvailableException(string entityName, string conflictingIdentifier) : base($"{entityName} with identifier '{conflictingIdentifier}' is not available.") { }
    }
}
