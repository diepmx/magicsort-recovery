using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD4 RID: 3028
	public class GrandRemoteDailyLevelsConfigResponse
	{
		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x0600689F RID: 26783 RVA: 0x00021DED File Offset: 0x0001FFED
		// (set) Token: 0x060068A0 RID: 26784 RVA: 0x00021DF5 File Offset: 0x0001FFF5
		[JsonProperty("levels_config")]
		public GrandRemoteDailyLevelsConfig LevelsConfig { get; set; }
	}
}
