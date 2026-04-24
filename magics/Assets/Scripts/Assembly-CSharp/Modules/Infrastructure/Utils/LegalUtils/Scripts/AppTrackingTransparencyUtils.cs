using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Utils.LegalUtils.Scripts
{
	// Token: 0x020000C7 RID: 199
	public static class AppTrackingTransparencyUtils
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00027A3C File Offset: 0x00025C3C
		public static AppTrackingTransparencyUtils.AuthorizationStatus TrackingAuthorizationStatus
		{
			get
			{
				return AppTrackingTransparencyUtils.AuthorizationStatus.NOT_DETERMINED;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00003285 File Offset: 0x00001485
		public static void UpdateConversionValue(int value)
		{
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00003287 File Offset: 0x00001487
		public static void RegisterAppForAdNetworkAttribution()
		{
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00003289 File Offset: 0x00001489
		public static void RequestTrackingAuthorization()
		{
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000328B File Offset: 0x0000148B
		public static string IdentifierForAdvertising()
		{
			return null;
		}

		// Token: 0x040002A7 RID: 679
		private static TaskScheduler currentSynchronizationContext;

		// Token: 0x040002A8 RID: 680
		public static Action<AppTrackingTransparencyUtils.AuthorizationStatus> OnAuthorizationRequestDone;

		// Token: 0x02000D5F RID: 3423
		public enum AuthorizationStatus
		{
			// Token: 0x04004164 RID: 16740
			NOT_DETERMINED,
			// Token: 0x04004165 RID: 16741
			RESTRICTED,
			// Token: 0x04004166 RID: 16742
			DENIED,
			// Token: 0x04004167 RID: 16743
			AUTHORIZED
		}
	}
}
