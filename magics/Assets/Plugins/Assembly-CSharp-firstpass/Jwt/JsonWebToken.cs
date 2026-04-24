using System;
using System.Collections.Generic;

namespace Jwt
{
	public static class JsonWebToken
	{
		private static readonly DateTime UnixEpoch;

		private static readonly char[] Padding;

		public static IJsonSerializer JsonSerializer;

		public static string Encode(object payload, byte[] key)
		{
			return null;
		}

		public static string Encode(object payload, byte[] key, JwtHashAlgorithm algorithm)
		{
			return null;
		}

		public static string Encode(object payload, string key)
		{
			return null;
		}

		public static string Encode(object payload, string key, JwtHashAlgorithm algorithm)
		{
			return null;
		}

		public static string Encode(JwtData data)
		{
			return null;
		}

		public static string Decode(string token, string key, bool verify = true)
		{
			return null;
		}

		public static Dictionary<string, object> DecodeToObject(string token, string key, bool verify = true)
		{
			return null;
		}

		public static Dictionary<string, object> DecodeToObject(string token, byte[] key, bool verify = true)
		{
			return null;
		}

		public static T DecodeToObject<T>(string token, string key, bool verify = true)
		{
			return default(T);
		}

		public static T DecodeToObject<T>(string token, byte[] key, bool verify = true)
		{
			return default(T);
		}

		public static string Decode(string token, byte[] key, bool verify = true)
		{
			return null;
		}

		private static void Verify(string jwtSignature, string computedSignature, string payloadJson)
		{
		}

		private static byte[] ComputeHash(JwtHashAlgorithm algorithm, byte[] key, byte[] value)
		{
			return null;
		}

		private static JwtHashAlgorithm GetHashAlgorithm(string algorithm)
		{
			return default(JwtHashAlgorithm);
		}

		private static string Base64UrlEncode(byte[] input)
		{
			return null;
		}

		private static byte[] Base64UrlDecode(string input)
		{
			return null;
		}

		private static string UrlDecode(string input)
		{
			return null;
		}
	}
}
