using System;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D5 RID: 213
	public class AppleLoginResponseModel
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00003376 File Offset: 0x00001576
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0000337E File Offset: 0x0000157E
		public AppleLoginResult Result { get; private set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00003387 File Offset: 0x00001587
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0000338F File Offset: 0x0000158F
		public string Id { get; private set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00003398 File Offset: 0x00001598
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x000033A0 File Offset: 0x000015A0
		public string Name { get; private set; }

		// Token: 0x0600055D RID: 1373 RVA: 0x000033A9 File Offset: 0x000015A9
		public AppleLoginResponseModel(AppleLoginResult result, string id, string name)
		{
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000033B1 File Offset: 0x000015B1
		public static AppleLoginResponseModel CreateFailResponseModel()
		{
			return null;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000033B4 File Offset: 0x000015B4
		public static AppleLoginResponseModel CreateCancelResponseModel()
		{
			return null;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000033B7 File Offset: 0x000015B7
		public static AppleLoginResponseModel CreateSuccessResponseModel(string id, string name)
		{
			return null;
		}
	}
}
