using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Contexts.Home.Store.Scripts.V2;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200063C RID: 1596
	public class StoreScrollControllerV2 : MonoBehaviour, IStoreScrollController
	{
		// Token: 0x06003004 RID: 12292 RVA: 0x0000FDDE File Offset: 0x0000DFDE
		public void Initialize(StoreBaseViewFactory factory, IAPContext context)
		{
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		private List<StoreViewModel> GetStoreViewModels()
		{
			return null;
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x0000FDE3 File Offset: 0x0000DFE3
		public void StartAnimation()
		{
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x0000FDE5 File Offset: 0x0000DFE5
		private void CacheLastScrollPosition()
		{
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x0000FDE7 File Offset: 0x0000DFE7
		private void ApplyLastScrollPositionCaches()
		{
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x0000FDE9 File Offset: 0x0000DFE9
		public void Dispose()
		{
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x0000FDEB File Offset: 0x0000DFEB
		public void ResetCache()
		{
		}

		// Token: 0x04001B22 RID: 6946
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x04001B23 RID: 6947
		[SerializeField]
		private ScrollItemsEnterAnimatorV2 _scrollItemsEnterAnimator;

		// Token: 0x04001B24 RID: 6948
		[SerializeField]
		private StoreScrollPlace _place;

		// Token: 0x04001B25 RID: 6949
		[SerializeField]
		private int _buttonsRaycastOrder;

		// Token: 0x04001B26 RID: 6950
		private List<Transform> _animationItems;

		// Token: 0x04001B27 RID: 6951
		[SerializeField]
		private StoreScrollItemLayoutController _singleItemView;

		// Token: 0x04001B28 RID: 6952
		private bool _isInitialized;

		// Token: 0x04001B29 RID: 6953
		private bool _hasCache;

		// Token: 0x04001B2A RID: 6954
		private Vector3 _totalScrollbarDisplacement;
	}
}
