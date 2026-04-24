using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A0 RID: 928
	public class LevelBatch
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600144D RID: 5197 RVA: 0x0000726B File Offset: 0x0000546B
		// (set) Token: 0x0600144E RID: 5198 RVA: 0x00007273 File Offset: 0x00005473
		public bool IsRequestedToDownload { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x0000727C File Offset: 0x0000547C
		// (set) Token: 0x06001450 RID: 5200 RVA: 0x00007284 File Offset: 0x00005484
		public bool IsDownloadedAndSaved { get; set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x0000728D File Offset: 0x0000548D
		// (set) Token: 0x06001452 RID: 5202 RVA: 0x00007295 File Offset: 0x00005495
		public bool IsFailed { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0000729E File Offset: 0x0000549E
		public List<string> Seeds { get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x000072A6 File Offset: 0x000054A6
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x000072A9 File Offset: 0x000054A9
		public LevelBatch(int fromLevel, int toLevel)
		{
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x000072B1 File Offset: 0x000054B1
		public void AddSeed(string seed)
		{
		}

		// Token: 0x04000AE2 RID: 2786
		public int FromLevel;

		// Token: 0x04000AE3 RID: 2787
		public int ToLevel;
	}
}
