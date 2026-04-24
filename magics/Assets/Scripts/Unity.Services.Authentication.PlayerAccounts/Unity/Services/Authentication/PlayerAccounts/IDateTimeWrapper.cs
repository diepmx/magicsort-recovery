using System;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal interface IDateTimeWrapper
	{
		DateTime UtcNow { get; }

		double SecondsSinceUnixEpoch();
	}
}
