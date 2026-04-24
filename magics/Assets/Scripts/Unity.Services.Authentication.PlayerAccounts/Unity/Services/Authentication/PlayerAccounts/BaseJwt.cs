using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Unity.Services.Authentication.PlayerAccounts
{
	public class BaseJwt
	{
		[JsonProperty("exp")]
		public int ExpirationTimeUnix;

		[JsonProperty("iat")]
		public int IssuedAtTimeUnix;

		[JsonProperty("nbf")]
		public int NotBeforeTimeUnix;

		[JsonIgnore]
		public DateTime ExpirationTime => default(DateTime);

		[JsonIgnore]
		public DateTime IssuedAtTime => default(DateTime);

		[JsonIgnore]
		public DateTime NotBeforeTime => default(DateTime);

		[Preserve]
		internal BaseJwt()
		{
		}

		internal DateTime ConvertTimestamp(int timestamp)
		{
			return default(DateTime);
		}
	}
}
