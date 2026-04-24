using System;
using Newtonsoft.Json;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class JwtDecoder : IJwtDecoder
	{
		private static readonly DateTime k_UnixEpoch;

		private static readonly char[] k_JwtSeparator;

		private readonly JsonSerializerSettings m_JsonSerializerSettings;

		private readonly IDateTimeWrapper m_DateTime;

		internal JwtDecoder(IDateTimeWrapper dateTime)
		{
		}

		public T Decode<T>(string token) where T : BaseJwt
		{
			return null;
		}

		private static byte[] Base64UrlDecode(string input)
		{
			return null;
		}
	}
}
