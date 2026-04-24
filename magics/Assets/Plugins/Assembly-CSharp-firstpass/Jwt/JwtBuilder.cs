using System.Collections.Generic;

namespace Jwt
{
	public class JwtBuilder
	{
		private readonly JwtData _data;

		public JwtBuilder WithPayload(object payload)
		{
			return null;
		}

		public JwtBuilder IsSerialized()
		{
			return null;
		}

		public JwtBuilder WithKey(string key)
		{
			return null;
		}

		public JwtBuilder WithKey(byte[] keyBytes)
		{
			return null;
		}

		public JwtBuilder WithAlgorithm(JwtHashAlgorithm algorithm)
		{
			return null;
		}

		public JwtBuilder WithHeader(string key, object value)
		{
			return null;
		}

		public JwtBuilder WithHeaders(IDictionary<string, object> dict)
		{
			return null;
		}

		public JwtData Build()
		{
			return null;
		}

		public string Encode()
		{
			return null;
		}
	}
}
