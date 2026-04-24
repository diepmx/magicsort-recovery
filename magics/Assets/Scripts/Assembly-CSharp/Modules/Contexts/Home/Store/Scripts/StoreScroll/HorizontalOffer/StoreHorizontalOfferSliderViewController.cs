using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll.HorizontalOffer
{
	// Token: 0x02000654 RID: 1620
	public class StoreHorizontalOfferSliderViewController : MonoBehaviour
	{
		// Token: 0x0600306C RID: 12396 RVA: 0x0000FF89 File Offset: 0x0000E189
		public void UpdateView(StoreHorizontalOfferModel model)
		{
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x0000FF8B File Offset: 0x0000E18B
		private float GetDotPositionX(int index, int totalDotCount)
		{
			return 0f;
		}

		// Token: 0x04001B80 RID: 7040
		[SerializeField]
		private List<StoreHorizontalOfferSliderView> _storeHorizontalOfferDotViews;

		// Token: 0x04001B81 RID: 7041
		[SerializeField]
		private float _dotSpacing;
	}
}
