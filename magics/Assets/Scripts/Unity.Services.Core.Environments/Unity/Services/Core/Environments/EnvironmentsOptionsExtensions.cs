namespace Unity.Services.Core.Environments
{
	public static class EnvironmentsOptionsExtensions
	{
		internal const string EnvironmentNameKey = "com.unity.services.core.environment-name";

		internal const string EnvironmentDefaultNameValue = "production";

		public static InitializationOptions SetEnvironmentName(this InitializationOptions self, string environmentName)
		{
			return null;
		}
	}
}
