using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A6 RID: 934
	[Serializable]
	public class GetGivenSeedsRequestModel
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x00007373 File Offset: 0x00005573
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x0000737B File Offset: 0x0000557B
		public List<string> seed_names { get; set; }
	}
}
