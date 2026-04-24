using System;

namespace Firebase.AppCheck
{
	public struct AppCheckToken
	{
		internal static readonly DateTime s_unixEpoch;

		public string Token { get; set; }

		public DateTime ExpireTime { get; set; }

		internal long ExpireTimeMs => 0L;

		internal static AppCheckToken FromAppCheckTokenInternal(AppCheckTokenInternal tokenInternal)
		{
			return default(AppCheckToken);
		}
	}
}
