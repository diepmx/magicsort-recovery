using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000965 RID: 2405
	public class JourneyBackgroundItemLooper : MonoBehaviour
	{
		// Token: 0x0600501D RID: 20509 RVA: 0x0001A1ED File Offset: 0x000183ED
		public void Initialize()
		{
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x0001A1EF File Offset: 0x000183EF
		private void SetItemsToScrollPositionInstant()
		{
		}

		// Token: 0x0600501F RID: 20511 RVA: 0x0001A1F1 File Offset: 0x000183F1
		private void LateUpdate()
		{
		}

		// Token: 0x06005020 RID: 20512 RVA: 0x0001A1F3 File Offset: 0x000183F3
		private void UpdateBackgroundItems()
		{
		}

		// Token: 0x04002E0C RID: 11788
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002E0D RID: 11789
		[SerializeField]
		private List<GameObject> _backgroundItems;

		// Token: 0x04002E0E RID: 11790
		[SerializeField]
		private float _distanceBetweenItems;

		// Token: 0x04002E0F RID: 11791
		[SerializeField]
		private float _pointBuffer;

		// Token: 0x04002E10 RID: 11792
		private Vector3 _lastUpdatedPosition;

		// Token: 0x04002E11 RID: 11793
		private float _previousDisplacementY;
	}
}
