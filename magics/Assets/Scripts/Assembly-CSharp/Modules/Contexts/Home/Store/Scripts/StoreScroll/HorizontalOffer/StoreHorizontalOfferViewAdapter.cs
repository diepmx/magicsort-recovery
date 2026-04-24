using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll.HorizontalOffer
{
	// Token: 0x02000655 RID: 1621
	public class StoreHorizontalOfferViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x0000FF9A File Offset: 0x0000E19A
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x0000FF9D File Offset: 0x0000E19D
		public override void Initialize()
		{
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x0000FF9F File Offset: 0x0000E19F
		public void Initialize(List<StoreViewModel> viewModels)
		{
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000297CC File Offset: 0x000279CC
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x0000FFA1 File Offset: 0x0000E1A1
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
		public void UpdateView(StoreHorizontalOfferModel offerModel)
		{
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x0000FFAA File Offset: 0x0000E1AA
		public override void Reverse()
		{
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x0000FFAC File Offset: 0x0000E1AC
		public void Recycle()
		{
		}

		// Token: 0x04001B82 RID: 7042
		[SerializeField]
		private StoreHorizontalOfferFactory _factory;

		// Token: 0x04001B83 RID: 7043
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001B84 RID: 7044
		[SerializeField]
		private BasicScrollAdapter _basicScrollAdapter;

		// Token: 0x04001B85 RID: 7045
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x04001B86 RID: 7046
		[SerializeField]
		private ScrollBarIndexClamper _scrollBarIndexClamper;

		// Token: 0x04001B87 RID: 7047
		private Vector3 _scaleRatio;

		// Token: 0x04001B88 RID: 7048
		private List<StoreViewModel> _viewModels;
	}
}
