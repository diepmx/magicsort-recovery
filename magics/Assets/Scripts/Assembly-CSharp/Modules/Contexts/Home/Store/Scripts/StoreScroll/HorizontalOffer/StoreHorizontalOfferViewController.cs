using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll.HorizontalOffer
{
	// Token: 0x02000657 RID: 1623
	public class StoreHorizontalOfferViewController : MonoBehaviour
	{
		// Token: 0x0600307B RID: 12411 RVA: 0x0000FFBE File Offset: 0x0000E1BE
		public void Initialize(List<StoreViewModel> storeViewModels)
		{
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x0000FFC0 File Offset: 0x0000E1C0
		private void OnSelectedIndexChanged(int index)
		{
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x0000FFC2 File Offset: 0x0000E1C2
		private void UpdateColliderSize(int viewModelCount)
		{
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		private void InitializeSpecialRewardData(List<StoreViewModel> storeViewModels)
		{
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x0000FFC6 File Offset: 0x0000E1C6
		private void UpdateViews(int newIndex, bool shouldResetScroll)
		{
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		public void Recycle()
		{
		}

		// Token: 0x04001B8E RID: 7054
		[SerializeField]
		private StoreHorizontalOfferViewAdapter _storeHorizontalOfferViewAdapter;

		// Token: 0x04001B8F RID: 7055
		[SerializeField]
		private StoreHorizontalOfferSliderViewController _storeHorizontalOfferSliderViewController;

		// Token: 0x04001B90 RID: 7056
		[SerializeField]
		private ScrollBarIndexClamper _scrollBarIndexClamper;

		// Token: 0x04001B91 RID: 7057
		[SerializeField]
		private BoxCollider2D _boxCollider2D;

		// Token: 0x04001B92 RID: 7058
		[SerializeField]
		private Vector2 _extendedBoxOffset;

		// Token: 0x04001B93 RID: 7059
		[SerializeField]
		private Vector2 _extendedBoxSize;

		// Token: 0x04001B94 RID: 7060
		[SerializeField]
		private Vector2 _boxOffset;

		// Token: 0x04001B95 RID: 7061
		[SerializeField]
		private Vector2 _boxSize;

		// Token: 0x04001B96 RID: 7062
		private int _activeViewModelCount;

		// Token: 0x04001B97 RID: 7063
		private int _specialRewardIndex;
	}
}
