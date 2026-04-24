using System.Threading.Tasks;
using Unity.Services.Core.Configuration.Internal;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class AndroidBrowserUtils : IBrowserUtils
	{
		private readonly ICloudProjectId m_CloudProjectId;

		private readonly UnityPlayerAccountSettings m_Settings;

		public AndroidBrowserUtils(ICloudProjectId cloudProjectId, UnityPlayerAccountSettings settings)
		{
		}

		public Task LaunchUrlAsync(string url)
		{
			return null;
		}

		public bool Bind()
		{
			return false;
		}

		public void Dismiss()
		{
		}

		public string GetRedirectUri()
		{
			return null;
		}
	}
}
