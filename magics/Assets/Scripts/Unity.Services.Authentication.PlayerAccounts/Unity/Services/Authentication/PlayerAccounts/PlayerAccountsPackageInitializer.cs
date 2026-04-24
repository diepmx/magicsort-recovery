using System.Threading.Tasks;
using Unity.Services.Core.Internal;
using UnityEngine;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class PlayerAccountsPackageInitializer : IInitializablePackageV2, IInitializablePackage
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void InitializeOnLoad()
		{
		}

		public void Register(CorePackageRegistry registry)
		{
		}

		public Task Initialize(CoreRegistry registry)
		{
			return null;
		}

		public Task InitializeInstanceAsync(CoreRegistry registry)
		{
			return null;
		}

		private PlayerAccountServiceInternal InitializeService(CoreRegistry registry)
		{
			return null;
		}
	}
}
