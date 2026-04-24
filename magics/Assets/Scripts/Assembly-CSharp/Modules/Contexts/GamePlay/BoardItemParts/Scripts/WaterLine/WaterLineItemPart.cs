using System;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine
{
	// Token: 0x02000423 RID: 1059
	public class WaterLineItemPart : AItemPart
	{
		// Token: 0x060019B0 RID: 6576 RVA: 0x00008C90 File Offset: 0x00006E90
		protected override void OnInitialize()
		{
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00008C92 File Offset: 0x00006E92
		protected override void OnSpawn()
		{
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00008C94 File Offset: 0x00006E94
		protected override void OnRecycle()
		{
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x00008C96 File Offset: 0x00006E96
		public void Prepare(Color color)
		{
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00008C98 File Offset: 0x00006E98
		public float GetWaterLineEndDuration()
		{
			return 0f;
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00008C9F File Offset: 0x00006E9F
		public void PlayAnimation(float distanceToWater, float duration, bool leftSide)
		{
		}

		// Token: 0x04000DFE RID: 3582
		private WaterLineView _waterLineView;
	}
}
