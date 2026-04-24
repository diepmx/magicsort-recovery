using System;

namespace Modules.Infrastructure.AssetManagement
{
	// Token: 0x020001A9 RID: 425
	public class DownloadRequest
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x00004440 File Offset: 0x00002640
		public DownloadRequest(string id, int priority)
		{
		}

		// Token: 0x0400057B RID: 1403
		public string Id;

		// Token: 0x0400057C RID: 1404
		public bool DidRequestSent;

		// Token: 0x0400057D RID: 1405
		public int Retries;

		// Token: 0x0400057E RID: 1406
		public bool IsSuccessful;

		// Token: 0x0400057F RID: 1407
		public bool RequestLoadOnSuccess;

		// Token: 0x04000580 RID: 1408
		public int Priority;
	}
}
