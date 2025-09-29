using System;

namespace KvizWebServer.Exceptions
{
    public class EntityIsReferencedException : Exception
    {
        public EntityIsReferencedException(string message) : base(message) { }

        public EntityIsReferencedException(string entityName, string conflictingIdentifier) : base($"{entityName} with identifier '{conflictingIdentifier}'is referenced by other entity.") { }
    }
}