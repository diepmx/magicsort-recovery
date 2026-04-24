using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x0200064D RID: 1613
	public class CustomVerticalLayout : MonoBehaviour
	{
		// Token: 0x06003054 RID: 12372 RVA: 0x0000FF31 File Offset: 0x0000E131
		public void ArrangeSpritesVertically(MaxMin horizontalMaxMin, List<VerticalLayoutItem> items)
		{
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x000297B4 File Offset: 0x000279B4
		public MaxMin GetLocalLimit()
		{
			return default(MaxMin);
		}

		// Token: 0x04001B68 RID: 7016
		[SerializeField]
		private float _bottomMargin;

		// Token: 0x04001B69 RID: 7017
		private List<VerticalLayoutItem> _layoutItems;

		// Token: 0x04001B6A RID: 7018
		private MaxMin _localMaxMin;
	}
}
