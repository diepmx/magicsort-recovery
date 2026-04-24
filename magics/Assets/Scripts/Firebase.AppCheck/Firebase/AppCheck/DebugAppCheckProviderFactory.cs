using System.Collections.Generic;

namespace Firebase.AppCheck
{
	public sealed class DebugAppCheckProviderFactory : IAppCheckProviderFactory
	{
		private static DebugAppCheckProviderFactory s_factoryInstance;

		private DebugAppCheckProviderFactoryInternal factoryInternal;

		private Dictionary<string, BuiltInProviderWrapper> providerMap;

		public static DebugAppCheckProviderFactory Instance => null;

		private DebugAppCheckProviderFactory(DebugAppCheckProviderFactoryInternal factoryInternal)
		{
		}

		private void ThrowIfNull()
		{
		}

		public IAppCheckProvider CreateProvider(FirebaseApp app)
		{
			return null;
		}

		public void SetDebugToken(string token)
		{
		}
	}
}
