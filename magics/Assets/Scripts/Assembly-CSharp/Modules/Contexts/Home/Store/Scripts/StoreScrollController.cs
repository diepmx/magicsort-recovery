using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000635 RID: 1589
	public class StoreScrollController : MonoBehaviour, IStoreScrollController
	{
		// Token: 0x06002FB8 RID: 12216 RVA: 0x0000FC4B File Offset: 0x0000DE4B
		public void Initialize(StoreBaseViewFactory factory, IAPContext context)
		{
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x0000FC4D File Offset: 0x0000DE4D
		private List<StoreViewModel> GetStoreViewModels()
		{
			return null;
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x0000FC50 File Offset: 0x0000DE50
		public void StartAnimation()
		{
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x0000FC52 File Offset: 0x0000DE52
		public void Dispose()
		{
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x0000FC54 File Offset: 0x0000DE54
		public void ResetCache()
		{
		}

		// Token: 0x04001AF4 RID: 6900
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x04001AF5 RID: 6901
		[SerializeField]
		private ScrollItemsEnterAnimator _scrollItemsEnterAnimator;

		// Token: 0x04001AF6 RID: 6902
		[SerializeField]
		private StoreScrollPlace _place;

		// Token: 0x04001AF7 RID: 6903
		[SerializeField]
		private int _buttonsRaycastOrder;

		// Token: 0x04001AF8 RID: 6904
		private List<Transform> _animationItems;

		// Token: 0x04001AF9 RID: 6905
		[SerializeField]
		private StoreScrollSingleItemView _singleItemView;

		// Token: 0x04001AFA RID: 6906
		private bool _isInitialized;
	}
}
