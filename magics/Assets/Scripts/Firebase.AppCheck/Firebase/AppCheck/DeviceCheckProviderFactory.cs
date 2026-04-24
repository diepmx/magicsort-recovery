using System.Collections.Generic;

namespace Firebase.AppCheck
{
	public sealed class DeviceCheckProviderFactory : IAppCheckProviderFactory
	{
		private static DeviceCheckProviderFactory s_factoryInstance;

		private DeviceCheckProviderFactoryInternal factoryInternal;

		private Dictionary<string, BuiltInProviderWrapper> providerMap;

		public static DeviceCheckProviderFactory Instance => null;

		private DeviceCheckProviderFactory(DeviceCheckProviderFactoryInternal factoryInternal)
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
