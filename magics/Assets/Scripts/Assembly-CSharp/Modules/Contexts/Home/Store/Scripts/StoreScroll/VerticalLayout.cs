using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x0200064B RID: 1611
	public class VerticalLayout : MonoBehaviour
	{
		// Token: 0x06003048 RID: 12360 RVA: 0x0000FF03 File Offset: 0x0000E103
		public void Initialize()
		{
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x0000FF05 File Offset: 0x0000E105
		public void Add(VerticalLayoutItem verticalLayoutItem)
		{
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x0000FF07 File Offset: 0x0000E107
		public void ArrangeSpritesVertically()
		{
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x0002979C File Offset: 0x0002799C
		public MaxMin GetLocalLimit()
		{
			return default(MaxMin);
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x0000FF09 File Offset: 0x0000E109
		public void Dispose()
		{
		}

		// Token: 0x04001B62 RID: 7010
		private List<VerticalLayoutItem> _layoutItems;

		// Token: 0x04001B63 RID: 7011
		private MaxMin _localMaxMin;
	}
}
