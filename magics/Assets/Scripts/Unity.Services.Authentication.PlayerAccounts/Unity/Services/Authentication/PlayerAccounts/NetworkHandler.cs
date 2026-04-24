using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class NetworkHandler : INetworkHandler
	{
		public static class ContentType
		{
			public const string Json = "application/json";
		}

		private readonly JsonSerializerSettings m_JsonSerializerSettings;

		private INetworkConfiguration Configuration { get; }

		public Task<T> GetAsync<T>(string url, IDictionary<string, string> headers = null)
		{
			return null;
		}

		public Task<T> PostAsync<T>(string url, IDictionary<string, string> headers = null)
		{
			return null;
		}

		public Task<T> PostAsync<T>(string url, string payload, IDictionary<string, string> headers = null)
		{
			return null;
		}

		public Task<T> PutAsync<T>(string url, object payload, IDictionary<string, string> headers = null)
		{
			return null;
		}

		public Task DeleteAsync(string url, IDictionary<string, string> headers = null)
		{
			return null;
		}

		public Task<T> DeleteAsync<T>(string url, IDictionary<string, string> headers = null)
		{
			return null;
		}
	}
}
