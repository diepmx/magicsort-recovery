using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.V2
{
	// Token: 0x0200063E RID: 1598
	public class StoreScrollItemLayoutController : MonoBehaviour, IInitializable, IDisposable
	{
		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x0000FDF8 File Offset: 0x0000DFF8
		// (set) Token: 0x0600300F RID: 12303 RVA: 0x0000FE00 File Offset: 0x0000E000
		public List<StoreBaseView> StoreItems { get; private set; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x0000FE09 File Offset: 0x0000E009
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x0000FE11 File Offset: 0x0000E011
		public List<VerticalLayoutItem> LayoutItems { get; private set; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x0000FE1A File Offset: 0x0000E01A
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x0000FE22 File Offset: 0x0000E022
		public MaxMin LocalMaxMin { get; private set; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x0000FE2B File Offset: 0x0000E02B
		// (set) Token: 0x06003015 RID: 12309 RVA: 0x0000FE33 File Offset: 0x0000E033
		public MaxMin HorizontalMaxMin { get; private set; }

		// Token: 0x06003016 RID: 12310 RVA: 0x0000FE3C File Offset: 0x0000E03C
		public void Initialize()
		{
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x0000FE3E File Offset: 0x0000E03E
		public void Initialize(MaxMin horizontalMaxMin)
		{
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x0000FE40 File Offset: 0x0000E040
		public void SetFactory(StoreBaseViewFactory factory)
		{
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x0000FE42 File Offset: 0x0000E042
		public void SetModel(List<StoreViewModel> storeScrollViewModel, int raycastOrder, IAPContext iapContext)
		{
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x0000FE44 File Offset: 0x0000E044
		public void Dispose()
		{
		}

		// Token: 0x04001B2B RID: 6955
		[SerializeField]
		private CustomVerticalLayout _verticalLayout;

		// Token: 0x04001B30 RID: 6960
		private StoreBaseViewFactory _factory;
	}
}
