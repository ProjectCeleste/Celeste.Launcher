#region Using directives

using System;

#endregion

namespace Celeste_Public_Api.WebSocket_Api.WebSocket
{
    /// <summary>
    ///     Thrown when the secure connection to the server cannot be established because
    ///     neither TLS 1.2 nor TLS 1.3 is available on the user's system.
    /// </summary>
    public class TlsNotSupportedException : Exception
    {
        public TlsNotSupportedException(Exception innerException)
            : base("Unable to establish a secure connection: TLS 1.2 or TLS 1.3 is not enabled on this system.",
                innerException)
        {
        }
    }
}
