using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A1 RID: 929
	public class LevelBatches
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x000072B3 File Offset: 0x000054B3
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x000072B6 File Offset: 0x000054B6
		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x000072B9 File Offset: 0x000054B9
		public bool IsAllDownloadedAndSaved
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x000072BC File Offset: 0x000054BC
		public bool AnyDownloading
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x000072BF File Offset: 0x000054BF
		public bool AnyFailed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x000072CA File Offset: 0x000054CA
		public void ResetFailed()
		{
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000072CC File Offset: 0x000054CC
		public void AddBatches(List<LevelBatch> listOfBatch, int toLevel)
		{
		}

		// Token: 0x04000AE8 RID: 2792
		public List<LevelBatch> BatchesToDownload;

		// Token: 0x04000AE9 RID: 2793
		public int MaxToLevel;
	}
}
