using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B9 RID: 1209
	public class WheelOfFortuneScrollIndexClamper : MonoBehaviour
	{
		// Token: 0x06002299 RID: 8857 RVA: 0x0000BBAA File Offset: 0x00009DAA
		public void Initialize()
		{
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0000BBAC File Offset: 0x00009DAC
		private void SetInitialLocalPositions()
		{
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0000BBAE File Offset: 0x00009DAE
		private void ScrollBarOnOnDragEnd(Direction direction, float distance)
		{
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		public void ClampWithAnimation(int index)
		{
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x0000BBB2 File Offset: 0x00009DB2
		public void ClampInstant(int index)
		{
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x0000BBB4 File Offset: 0x00009DB4
		private void ClampTo(int newIndex, float duration)
		{
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x0000BBB6 File Offset: 0x00009DB6
		private void PlayClampAnimation(Vector3 localPosition, float duration)
		{
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		public void Dispose()
		{
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x0000BBBA File Offset: 0x00009DBA
		public void SubscribeToIndexChange(Action<int> onIndexChange)
		{
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x0000BBBC File Offset: 0x00009DBC
		public void UnsubscribeToIndexChange(Action<int> onIndexChange)
		{
		}

		// Token: 0x04001273 RID: 4723
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x04001274 RID: 4724
		[SerializeField]
		private WheelOfFortuneViewAdapter _viewAdapter;

		// Token: 0x04001275 RID: 4725
		[SerializeField]
		private WheelOfFortuneAnimationConfig _config;

		// Token: 0x04001276 RID: 4726
		private int _scrollElementsCount;

		// Token: 0x04001277 RID: 4727
		private int _activeScrollIndex;

		// Token: 0x04001278 RID: 4728
		private Action<int> _onSelectedIndexChanged;

		// Token: 0x04001279 RID: 4729
		private Sequence _clampSequence;

		// Token: 0x0400127A RID: 4730
		private List<Vector3> _initialLocalPositions;
	}
}
