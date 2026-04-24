using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SwipeMenu.Scripts
{
	// Token: 0x020006ED RID: 1773
	public class SwipeMenuScaleHandler : MonoBehaviour
	{
		// Token: 0x060037C2 RID: 14274 RVA: 0x00012860 File Offset: 0x00010A60
		public void Scale(Vector3 scaleRatio, List<SwipePageController> swipePageControllers)
		{
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x00012862 File Offset: 0x00010A62
		private float CalculateShiftAmount(SwipePageController originPage, Vector3 scaleRatio)
		{
			return 0f;
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x00012869 File Offset: 0x00010A69
		private void ShiftPagePositions(List<SwipePageController> swipePageControllers, int originIndex, float originShiftAmount)
		{
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x0001286B File Offset: 0x00010A6B
		private int GetOriginPageIndex(List<SwipePageController> swipePageControllers)
		{
			return 0;
		}

		// Token: 0x04001F6E RID: 8046
		[SerializeField]
		private SwipePageController _originPage;
	}
}
