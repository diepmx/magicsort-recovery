using System;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class DateTimeWrapper : IDateTimeWrapper
	{
		private static readonly DateTime k_UnixEpoch;

		public DateTime UtcNow => default(DateTime);

		public double SecondsSinceUnixEpoch()
		{
			return 0.0;
		}
	}
}
