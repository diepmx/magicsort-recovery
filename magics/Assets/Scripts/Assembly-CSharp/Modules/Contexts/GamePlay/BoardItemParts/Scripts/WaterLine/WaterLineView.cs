using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine
{
	// Token: 0x02000425 RID: 1061
	public class WaterLineView : AItemPartView
	{
		// Token: 0x060019B9 RID: 6585 RVA: 0x00008CB3 File Offset: 0x00006EB3
		public override void Initialize()
		{
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x00008CB5 File Offset: 0x00006EB5
		public override void Spawn()
		{
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x00008CB7 File Offset: 0x00006EB7
		public void Prepare(Color color, int sortOrder)
		{
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00008CB9 File Offset: 0x00006EB9
		public override void Recycle()
		{
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x00008CBB File Offset: 0x00006EBB
		public void PlayAnimation(float distanceToWater, float duration, bool leftSide)
		{
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00008CBD File Offset: 0x00006EBD
		public float GetWaterLineEndDuration()
		{
			return 0f;
		}

		// Token: 0x04000E00 RID: 3584
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000E01 RID: 3585
		[SerializeField]
		private WaterLineAnimationConfig _waterLineAnimationConfig;
	}
}
