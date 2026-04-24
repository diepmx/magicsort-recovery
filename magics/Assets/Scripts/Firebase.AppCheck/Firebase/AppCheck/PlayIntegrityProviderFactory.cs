using System.Collections.Generic;

namespace Firebase.AppCheck
{
	public sealed class PlayIntegrityProviderFactory : IAppCheckProviderFactory
	{
		private static PlayIntegrityProviderFactory s_factoryInstance;

		private PlayIntegrityProviderFactoryInternal factoryInternal;

		private Dictionary<string, BuiltInProviderWrapper> providerMap;

		public static PlayIntegrityProviderFactory Instance => null;

		private PlayIntegrityProviderFactory(PlayIntegrityProviderFactoryInternal factoryInternal)
		{
		}

		private void ThrowIfNull()
		{
		}

		public IAppCheckProvider CreateProvider(FirebaseApp app)
		{
			return null;
		}
	}
}
