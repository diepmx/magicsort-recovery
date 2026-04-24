namespace GoogleMobileAds.Ump.Api
{
	public class FormError
	{
		public int ErrorCode { get; private set; }

		public string Message { get; private set; }

		internal FormError(int errorCode, string message)
		{
		}
	}
}
