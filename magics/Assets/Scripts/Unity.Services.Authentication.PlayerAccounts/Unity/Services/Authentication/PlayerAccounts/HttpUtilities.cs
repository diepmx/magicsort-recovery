using System.Collections.Generic;
using System.Net;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal static class HttpUtilities
	{
		private const int k_MinPort = 49215;

		private const int k_MaxPort = 65535;

		public static IDictionary<string, string> ParseQueryString(string queryString)
		{
			return null;
		}

		public static string EncodeQueryString(IDictionary<string, string> queryParams)
		{
			return null;
		}

		public static bool TryBindListenerOnFreePort(out HttpListener httpListener, out int port)
		{
			httpListener = null;
			port = default(int);
			return false;
		}

		private static string EscapeUrlString(string rawString)
		{
			return null;
		}

		private static string UnescapeUrlString(string urlString)
		{
			return null;
		}
	}
}
