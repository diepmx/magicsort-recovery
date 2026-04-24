using System;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000BFE RID: 3070
	public class AppStartCounterService
	{
		// Token: 0x06006C3B RID: 27707 RVA: 0x00022C3B File Offset: 0x00020E3B
		private static void CacheAppStartCount()
		{
		}

		// Token: 0x06006C3C RID: 27708 RVA: 0x00022C3D File Offset: 0x00020E3D
		public static int GetAppStartCount()
		{
			return 0;
		}

		// Token: 0x04003DF3 RID: 15859
		private static bool _isCached;

		// Token: 0x04003DF4 RID: 15860
		private static int _appStartCount;
	}
}
