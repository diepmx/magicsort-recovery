using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x0200033E RID: 830
	public class RedSnitchMoveTarget
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0000637F File Offset: 0x0000457F
		public bool IsHitTarget
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x00006382 File Offset: 0x00004582
		public AItem TargetMoveItem
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400097F RID: 2431
		public AItem TargetItem;

		// Token: 0x04000980 RID: 2432
		public SnitchSpawnInfo SpawnInfo;
	}
}
