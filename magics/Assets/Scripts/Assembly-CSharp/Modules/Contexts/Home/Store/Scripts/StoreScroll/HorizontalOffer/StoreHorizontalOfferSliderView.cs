using System;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll.HorizontalOffer
{
	// Token: 0x02000653 RID: 1619
	public class StoreHorizontalOfferSliderView : MonoBehaviour
	{
		// Token: 0x06003064 RID: 12388 RVA: 0x0000FF73 File Offset: 0x0000E173
		public void SetSelected()
		{
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x0000FF75 File Offset: 0x0000E175
		public void SetSpecial()
		{
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x0000FF77 File Offset: 0x0000E177
		public void SetEmpty()
		{
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x0000FF79 File Offset: 0x0000E179
		private void DisableSpecial()
		{
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x0000FF7B File Offset: 0x0000E17B
		public void SetPosition(float position)
		{
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x0000FF7D File Offset: 0x0000E17D
		public void Enable()
		{
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x0000FF7F File Offset: 0x0000E17F
		public void Disable()
		{
		}

		// Token: 0x04001B7B RID: 7035
		[SerializeField]
		private Animation _animation;

		// Token: 0x04001B7C RID: 7036
		[SerializeField]
		private SpriteRenderer _innerSprite;

		// Token: 0x04001B7D RID: 7037
		[SerializeField]
		private SpriteRenderer _outerSprite;

		// Token: 0x04001B7E RID: 7038
		[SerializeField]
		private Sprite _selectedSprite;

		// Token: 0x04001B7F RID: 7039
		[SerializeField]
		private Sprite _emptySprite;
	}
}
