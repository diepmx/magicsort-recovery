using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003AD RID: 941
	[Serializable]
	public class GrandRemoteDailyLevelsConfig
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x00007479 File Offset: 0x00005679
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x00007481 File Offset: 0x00005681
		public int PlayOnDurationInSeconds { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0000748A File Offset: 0x0000568A
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x00007492 File Offset: 0x00005692
		[JsonProperty("tutorial_level")]
		public DailyLevelConfigModel TutorialLevel { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0000749B File Offset: 0x0000569B
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x000074A3 File Offset: 0x000056A3
		public List<DailyLevelConfigModel> CurrentMonthDailyLevels { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x000074AC File Offset: 0x000056AC
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x000074B4 File Offset: 0x000056B4
		public List<DailyLevelConfigModel> PreviousMonthDailyLevels { get; set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x000074BD File Offset: 0x000056BD
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x000074C5 File Offset: 0x000056C5
		public string ApplicationVersion { get; set; }
	}
}
