using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000636 RID: 1590
	public class StoreScrollSingleItemView : MonoBehaviour, IInitializable, IDisposable
	{
		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002FBE RID: 12222 RVA: 0x0000FC5E File Offset: 0x0000DE5E
		// (set) Token: 0x06002FBF RID: 12223 RVA: 0x0000FC66 File Offset: 0x0000DE66
		public List<StoreBaseView> StoreItems { get; private set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x0002973C File Offset: 0x0002793C
		public MaxMin LocalMaxMin
		{
			get
			{
				return default(MaxMin);
			}
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x0000FC6F File Offset: 0x0000DE6F
		public void Initialize()
		{
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x0000FC71 File Offset: 0x0000DE71
		public void SetFactory(StoreBaseViewFactory factory)
		{
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x0000FC73 File Offset: 0x0000DE73
		public void SetModel(List<StoreViewModel> storeScrollViewModel, int raycastOrder, IAPContext context)
		{
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x0000FC75 File Offset: 0x0000DE75
		public void Dispose()
		{
		}

		// Token: 0x04001AFB RID: 6907
		[SerializeField]
		private VerticalLayout _verticalLayout;

		// Token: 0x04001AFD RID: 6909
		private StoreBaseViewFactory _factory;
	}
}
