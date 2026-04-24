using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD8 RID: 3032
	public class GrandRemoteRegularLevelsConfigs
	{
		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x060068AB RID: 26795 RVA: 0x00021E2E File Offset: 0x0002002E
		// (set) Token: 0x060068AC RID: 26796 RVA: 0x00021E36 File Offset: 0x00020036
		public LevelsConfig LevelsConfig { get; set; }

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x060068AD RID: 26797 RVA: 0x00021E3F File Offset: 0x0002003F
		// (set) Token: 0x060068AE RID: 26798 RVA: 0x00021E47 File Offset: 0x00020047
		public LevelsConfig LoopLevelsConfig { get; set; }

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x060068AF RID: 26799 RVA: 0x00021E50 File Offset: 0x00020050
		// (set) Token: 0x060068B0 RID: 26800 RVA: 0x00021E58 File Offset: 0x00020058
		public BlockerIntroConfigModel BlockerIntroConfigModel { get; set; }

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x060068B1 RID: 26801 RVA: 0x00021E61 File Offset: 0x00020061
		// (set) Token: 0x060068B2 RID: 26802 RVA: 0x00021E69 File Offset: 0x00020069
		public string ApplicationVersion { get; set; }
	}
}
