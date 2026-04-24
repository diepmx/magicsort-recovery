namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class NetworkConfiguration : INetworkConfiguration
	{
		private const int k_DefaultRetries = 2;

		private const int k_DefaultTimeout = 5;

		public int Retries { get; set; }

		public int Timeout { get; set; }
	}
}
