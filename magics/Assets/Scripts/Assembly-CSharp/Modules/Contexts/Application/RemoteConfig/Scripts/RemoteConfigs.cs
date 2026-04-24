using System;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.GrandConfig.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BE6 RID: 3046
	public class RemoteConfigs
	{
		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06006958 RID: 26968 RVA: 0x000222CC File Offset: 0x000204CC
		// (set) Token: 0x06006959 RID: 26969 RVA: 0x000222D4 File Offset: 0x000204D4
		public GrandRemoteRegularLevelsConfigs GrandRemoteRegularLevelsConfigs { get; set; }

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x0600695A RID: 26970 RVA: 0x000222DD File Offset: 0x000204DD
		// (set) Token: 0x0600695B RID: 26971 RVA: 0x000222E5 File Offset: 0x000204E5
		public FirebaseRemoteConfigs FirebaseRemoteConfigs { get; set; }

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600695C RID: 26972 RVA: 0x000222EE File Offset: 0x000204EE
		// (set) Token: 0x0600695D RID: 26973 RVA: 0x000222F6 File Offset: 0x000204F6
		public GrandRemoteDailyLevelsConfig GrandRemoteDailyLevelsConfig { get; set; }
	}
}
