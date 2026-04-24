using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x0200033F RID: 831
	public class NormalSnitchMoveTarget
	{
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0000638D File Offset: 0x0000458D
		public bool IsHitTarget
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x00006390 File Offset: 0x00004590
		public AItem TargetItem
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000981 RID: 2433
		public SnitchTarget SnitchTarget;

		// Token: 0x04000982 RID: 2434
		public SnitchSpawnInfo SpawnInfo;
	}
}
