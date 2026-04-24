using System;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000C01 RID: 3073
	public static class LaunchStatusDeterminer
	{
		// Token: 0x06006C64 RID: 27748 RVA: 0x0002AD44 File Offset: 0x00028F44
		public static LaunchStatus GetLaunchStatus()
		{
			return LaunchStatus.FirstTime;
		}

		// Token: 0x06006C65 RID: 27749 RVA: 0x00022C9A File Offset: 0x00020E9A
		public static void SetUserHasRemoteData()
		{
		}

		// Token: 0x06006C66 RID: 27750 RVA: 0x00022C9C File Offset: 0x00020E9C
		public static void SetUserFirstDownloadCompleted()
		{
		}

		// Token: 0x04003DFB RID: 15867
		private const string LaunchStatusKey = "LaucnStatusNumber";
	}
}
