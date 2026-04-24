using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Utils.TermsAndConditionsUtils.Scripts
{
	// Token: 0x020000C2 RID: 194
	public static class IOSTermsAndConditionsCallback
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x00003257 File Offset: 0x00001457
		public static void ShowTermsAndConditionsAlert()
		{
		}

		// Token: 0x040002A0 RID: 672
		public static Action<int> OnShowMessageCallBack;

		// Token: 0x040002A1 RID: 673
		private static TaskScheduler currentSynchronizationContext;
	}
}
