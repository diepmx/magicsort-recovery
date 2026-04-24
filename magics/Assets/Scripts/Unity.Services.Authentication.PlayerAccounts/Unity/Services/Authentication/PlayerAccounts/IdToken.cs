using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Unity.Services.Authentication.PlayerAccounts
{
	public class IdToken : BaseJwt
	{
		[JsonProperty("aud")]
		public string[] Audience;

		[JsonProperty("iss")]
		public string Issuer;

		[JsonProperty("jti")]
		public string JwtId;

		[JsonProperty("sub")]
		public string Subject;

		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("email_verified")]
		public bool EmailVerified { get; set; }

		[JsonProperty("is_private_email")]
		public bool IsPrivateEmail { get; set; }

		[JsonProperty("nonce")]
		public string Nonce { get; set; }

		[Preserve]
		internal IdToken()
		{
		}
	}
}
