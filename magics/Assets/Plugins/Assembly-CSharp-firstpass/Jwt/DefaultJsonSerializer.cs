namespace Jwt
{
	public class DefaultJsonSerializer : IJsonSerializer
	{
		public string Serialize(object value)
		{
			return null;
		}

		public T Deserialize<T>(string value)
		{
			return default(T);
		}
	}
}
