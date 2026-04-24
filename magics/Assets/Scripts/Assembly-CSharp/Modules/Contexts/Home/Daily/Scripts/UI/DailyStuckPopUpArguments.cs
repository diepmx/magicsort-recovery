using System;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B37 RID: 2871
	public class DailyStuckPopUpArguments : PopUpArguments
	{
		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06006324 RID: 25380 RVA: 0x000204E6 File Offset: 0x0001E6E6
		// (set) Token: 0x06006325 RID: 25381 RVA: 0x000204EE File Offset: 0x0001E6EE
		public StuckType StuckType { get; private set; }

		// Token: 0x06006326 RID: 25382 RVA: 0x000204F7 File Offset: 0x0001E6F7
		public DailyStuckPopUpArguments(StuckType stuckType)
		{
		}
	}
}
