using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD2 RID: 3026
	public class GrandRemoteConfigResponse
	{
		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x06006895 RID: 26773 RVA: 0x00021D99 File Offset: 0x0001FF99
		// (set) Token: 0x06006896 RID: 26774 RVA: 0x00021DA1 File Offset: 0x0001FFA1
		[JsonProperty("levels_config")]
		public LevelsConfig LevelsConfig { get; set; }

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06006897 RID: 26775 RVA: 0x00021DAA File Offset: 0x0001FFAA
		// (set) Token: 0x06006898 RID: 26776 RVA: 0x00021DB2 File Offset: 0x0001FFB2
		[JsonProperty("loop_levels_config")]
		public LevelsConfig LoopLevelsConfig { get; set; }

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06006899 RID: 26777 RVA: 0x00021DBB File Offset: 0x0001FFBB
		// (set) Token: 0x0600689A RID: 26778 RVA: 0x00021DC3 File Offset: 0x0001FFC3
		[JsonProperty("blocker_intro_levels_config")]
		public BlockerIntroConfigModel BlockerIntroLevelsConfig { get; set; }
	}
}
