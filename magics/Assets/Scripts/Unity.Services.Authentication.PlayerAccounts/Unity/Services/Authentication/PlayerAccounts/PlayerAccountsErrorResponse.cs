using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Unity.Services.Authentication.PlayerAccounts
{
	[Serializable]
	internal class PlayerAccountsErrorResponse
	{
		[JsonProperty("error")]
		public string Error;

		[JsonProperty("error_description")]
		public string Description;

		[Preserve]
		public PlayerAccountsErrorResponse()
		{
		}
	}
}
