using System;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll.HorizontalOffer;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x02000642 RID: 1602
	public class StoreBaseView : BasicView
	{
		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x0000FE70 File Offset: 0x0000E070
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x0000FE78 File Offset: 0x0000E078
		public StoreViewType StoreViewType { get; private set; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x0000FE81 File Offset: 0x0000E081
		// (set) Token: 0x06003027 RID: 12327 RVA: 0x0000FE84 File Offset: 0x0000E084
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x0000FE86 File Offset: 0x0000E086
		private void OnClick()
		{
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x0000FE88 File Offset: 0x0000E088
		public void SetModel(StoreViewModel bundle)
		{
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x0000FE8A File Offset: 0x0000E08A
		public void Scale()
		{
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x0000FE8C File Offset: 0x0000E08C
		public void SetRaycastOrder(int raycastOrder)
		{
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x0000FE8E File Offset: 0x0000E08E
		public void SetOrigin(IAPOrigin iapOrigin)
		{
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x0000FE90 File Offset: 0x0000E090
		public void SetContext(IAPContext iapContext)
		{
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x0000FE92 File Offset: 0x0000E092
		public override void Initialize()
		{
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x0000FE94 File Offset: 0x0000E094
		private void Awake()
		{
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x0000FE96 File Offset: 0x0000E096
		public override void Recycle()
		{
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x0000FE98 File Offset: 0x0000E098
		private void OnDestroy()
		{
		}

		// Token: 0x04001B41 RID: 6977
		[SerializeField]
		private int _viewId;

		// Token: 0x04001B42 RID: 6978
		[SerializeField]
		private IAPPriceView _iapPriceView;

		// Token: 0x04001B43 RID: 6979
		[SerializeField]
		private StorePopularBestView _storePopularBestView;

		// Token: 0x04001B44 RID: 6980
		[SerializeField]
		private StoreDiscountTagView _storeDiscountTagView;

		// Token: 0x04001B45 RID: 6981
		[SerializeField]
		private StoreHorizontalOfferViewController _storeHorizontalOfferViewController;

		// Token: 0x04001B46 RID: 6982
		[SerializeField]
		private StorePictureView _storePictureView;

		// Token: 0x04001B47 RID: 6983
		[SerializeField]
		private TextMeshPro coinAmountText;

		// Token: 0x04001B48 RID: 6984
		[SerializeField]
		private TextMeshPro _undoAmountText;

		// Token: 0x04001B49 RID: 6985
		[SerializeField]
		private TextMeshPro _shuffleAmountText;

		// Token: 0x04001B4A RID: 6986
		[SerializeField]
		private TextMeshPro _bottleAmountText;

		// Token: 0x04001B4B RID: 6987
		[SerializeField]
		private TextMeshPro lifeDurationText;

		// Token: 0x04001B4C RID: 6988
		[SerializeField]
		private TextMeshPro headerText;

		// Token: 0x04001B4D RID: 6989
		[SerializeField]
		private Button button;

		// Token: 0x04001B4E RID: 6990
		[SerializeField]
		private UIElementScaler _scaler;

		// Token: 0x04001B4F RID: 6991
		private string _productId;

		// Token: 0x04001B50 RID: 6992
		private IAPOrigin _iapOrigin;

		// Token: 0x04001B51 RID: 6993
		private IAPContext _iapContext;
	}
}
