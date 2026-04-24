using System.Collections.Generic;

namespace Firebase.AppCheck
{
	public sealed class AppAttestProviderFactory : IAppCheckProviderFactory
	{
		private static AppAttestProviderFactory s_factoryInstance;

		private AppAttestProviderFactoryInternal factoryInternal;

		private Dictionary<string, BuiltInProviderWrapper> providerMap;

		public static AppAttestProviderFactory Instance => null;

		private AppAttestProviderFactory(AppAttestProviderFactoryInternal factoryInternal)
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
