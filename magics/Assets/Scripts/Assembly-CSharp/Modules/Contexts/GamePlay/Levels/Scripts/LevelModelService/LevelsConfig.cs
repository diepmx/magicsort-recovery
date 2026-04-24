using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003AA RID: 938
	[Serializable]
	public class LevelsConfig
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x000073BC File Offset: 0x000055BC
		// (set) Token: 0x0600148E RID: 5262 RVA: 0x000073C4 File Offset: 0x000055C4
		public List<LevelConfigModel> LevelConfigModels { get; set; }
	}
}
