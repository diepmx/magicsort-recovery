using System.Threading.Tasks;

namespace Firebase.AppCheck
{
	public interface IAppCheckProvider
	{
		Task<AppCheckToken> GetTokenAsync();
	}
}
