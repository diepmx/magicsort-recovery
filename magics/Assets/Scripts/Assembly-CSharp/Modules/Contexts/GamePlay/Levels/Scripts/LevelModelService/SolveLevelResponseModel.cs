using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A4 RID: 932
	[Serializable]
	public class SolveLevelResponseModel
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x00007330 File Offset: 0x00005530
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x00007338 File Offset: 0x00005538
		public List<string> seed_file_names { get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x00007341 File Offset: 0x00005541
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x00007349 File Offset: 0x00005549
		public List<LevelModel> seeds { get; set; }
	}
}
