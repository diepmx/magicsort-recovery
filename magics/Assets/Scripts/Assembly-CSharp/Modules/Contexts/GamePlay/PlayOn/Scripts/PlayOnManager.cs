using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts;

namespace Modules.Contexts.GamePlay.PlayOn.Scripts
{
	// Token: 0x02000344 RID: 836
	public class PlayOnManager
	{
		// Token: 0x06001130 RID: 4400 RVA: 0x0000640F File Offset: 0x0000460F
		public PlayOnManager(LevelStats levelStats)
		{
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00006417 File Offset: 0x00004617
		public int GetCurrentPlayOnPrice()
		{
			return 0;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0000641A File Offset: 0x0000461A
		public bool TryUse()
		{
			return false;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0000641D File Offset: 0x0000461D
		public Task<bool> TryUseWithRewarded()
		{
			return null;
		}

		// Token: 0x0400098D RID: 2445
		private readonly LevelStats _levelStats;
	}
}
