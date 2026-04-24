using System.Collections.Generic;

namespace Jwt
{
	public class JwtData
	{
		public byte[] KeyBytes { get; set; }

		public string Key { get; set; }

		public object Payload { get; set; }

		public JwtHashAlgorithm Algorithm { get; set; }

		public bool Serialized { get; set; }

		public IDictionary<string, object> ExtraHeaders { get; set; }
	}
}
