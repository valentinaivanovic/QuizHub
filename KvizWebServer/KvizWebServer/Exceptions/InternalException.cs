using System;

namespace KvizWebServer.Exceptions
{
    public class InternalException : Exception
    {
        public InternalException(string message) : base(message) { }
    }
}