namespace LocalWebServer.Extensions;

using System.Net;

public static class IpAddressExtensions
{
    public static bool IsPrivate(this IPAddress ip)
    {
        var bytes = ip.GetAddressBytes();

        return bytes[0] == 10
            || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
            || (bytes[0] == 192 && bytes[1] == 168);
    }
}

