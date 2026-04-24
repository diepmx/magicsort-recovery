namespace Firebase.AppCheck
{
	public interface IAppCheckProviderFactory
	{
		IAppCheckProvider CreateProvider(FirebaseApp app);
	}
}
