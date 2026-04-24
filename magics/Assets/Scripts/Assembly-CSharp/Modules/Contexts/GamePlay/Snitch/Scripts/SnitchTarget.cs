using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x02000341 RID: 833
	public class SnitchTarget : IEquatable<SnitchTarget>
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x000063AE File Offset: 0x000045AE
		public Cell Cell { get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x000063B6 File Offset: 0x000045B6
		public BottleItem BottleItem { get; }

		// Token: 0x06001116 RID: 4374 RVA: 0x000063BE File Offset: 0x000045BE
		public SnitchTarget(Cell cell, BottleItem bottleItem)
		{
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000063C6 File Offset: 0x000045C6
		public bool Equals(SnitchTarget other)
		{
			return false;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000063C9 File Offset: 0x000045C9
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000063CC File Offset: 0x000045CC
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
