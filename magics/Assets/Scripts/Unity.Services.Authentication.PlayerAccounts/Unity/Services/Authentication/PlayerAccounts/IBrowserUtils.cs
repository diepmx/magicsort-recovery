using System.Threading.Tasks;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal interface IBrowserUtils
	{
		Task LaunchUrlAsync(string url);

		bool Bind();

		void Dismiss();

		string GetRedirectUri();
	}
}
