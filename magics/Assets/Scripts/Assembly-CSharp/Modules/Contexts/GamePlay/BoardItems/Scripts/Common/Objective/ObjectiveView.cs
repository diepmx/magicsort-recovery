using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common.Objective
{
	// Token: 0x0200041C RID: 1052
	public class ObjectiveView : MonoBehaviour
	{
		// Token: 0x060019A1 RID: 6561 RVA: 0x00008C49 File Offset: 0x00006E49
		public void SetColor(Color color)
		{
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00008C4B File Offset: 0x00006E4B
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x04000DC8 RID: 3528
		[SerializeField]
		private SpriteRenderer _colorSpriteRenderer;

		// Token: 0x04000DC9 RID: 3529
		[SerializeField]
		private SpriteRenderer _iconSpriteRenderer;

		// Token: 0x04000DCA RID: 3530
		[SerializeField]
		private SpriteRenderer _iconSuccessSpriteRenderer;

		// Token: 0x04000DCB RID: 3531
		[SerializeField]
		private int _objectiveOrder;
	}
}
