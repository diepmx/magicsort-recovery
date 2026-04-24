using System;
using Newtonsoft.Json.Linq;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A3 RID: 931
	[Serializable]
	public class SolveLevelRequestModel
	{
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00007306 File Offset: 0x00005506
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x0000730E File Offset: 0x0000550E
		public string file_name { get; set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00007317 File Offset: 0x00005517
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x0000731F File Offset: 0x0000551F
		public JRaw data { get; set; }
	}
}
