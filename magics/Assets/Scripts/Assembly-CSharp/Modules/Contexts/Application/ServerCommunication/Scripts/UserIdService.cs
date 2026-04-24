using System;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B7F RID: 2943
	public class UserIdService
	{
		// Token: 0x06006488 RID: 25736 RVA: 0x00020ACD File Offset: 0x0001ECCD
		private static void CacheUserId()
		{
		}

		// Token: 0x06006489 RID: 25737 RVA: 0x00020ACF File Offset: 0x0001ECCF
		public static bool WasNull()
		{
			return false;
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x00020AD2 File Offset: 0x0001ECD2
		public static bool HasChanged()
		{
			return false;
		}

		// Token: 0x0600648B RID: 25739 RVA: 0x00020AD5 File Offset: 0x0001ECD5
		private static string GetUniqueDeviceIDForAndroid()
		{
			return null;
		}

		// Token: 0x0600648C RID: 25740 RVA: 0x00020AD8 File Offset: 0x0001ECD8
		public static string GetUniqueDeviceID()
		{
			return null;
		}

		// Token: 0x04003A95 RID: 14997
		private static bool _isCached;

		// Token: 0x04003A96 RID: 14998
		private static string _userId;

		// Token: 0x04003A97 RID: 14999
		private static bool _changed;

		// Token: 0x04003A98 RID: 15000
		private static bool _wasNull;
	}
}
