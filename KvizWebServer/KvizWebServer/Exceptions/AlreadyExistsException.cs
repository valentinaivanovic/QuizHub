using System;

namespace KvizWebServer.Exceptions
{
    public class AlreadyExistsException : Exception
    {
        public AlreadyExistsException(string message) : base(message) { }

        public AlreadyExistsException(string entityName, string conflictingIdentifier) : base($"{entityName} with identifier '{conflictingIdentifier}' already exists.") { }
    }
}
