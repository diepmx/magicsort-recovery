using System;
using System.Collections.Generic;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007AA RID: 1962
	public class TreasureDrillScrollController : MonoBehaviour
	{
		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x00014887 File Offset: 0x00012A87
		// (set) Token: 0x06003E69 RID: 15977 RVA: 0x0001488F File Offset: 0x00012A8F
		public List<TreasureDrillStepElementView> StepViews { get; private set; }

		// Token: 0x06003E6A RID: 15978 RVA: 0x00014898 File Offset: 0x00012A98
		public void Initialize(TreasureDrillViewModel viewModel)
		{
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x0001489A File Offset: 0x00012A9A
		private int GetIndexToScroll(int index)
		{
			return 0;
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x0001489D File Offset: 0x00012A9D
		private void ScrollToDrillStep(TreasureDrillViewModel viewModel)
		{
		}

		// Token: 0x06003E6D RID: 15981 RVA: 0x0001489F File Offset: 0x00012A9F
		public void OnClaimStep(List<TreasureDrillStepViewModel> stepViewModels)
		{
		}

		// Token: 0x06003E6E RID: 15982 RVA: 0x000148A1 File Offset: 0x00012AA1
		public void OnUnlocked(List<TreasureDrillStepViewModel> stepViewModels)
		{
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x000148A3 File Offset: 0x00012AA3
		public void OnProgressbarAnimation(List<TreasureDrillStepViewModel> stepViewModels)
		{
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x000148A5 File Offset: 0x00012AA5
		private void CreateStepViews(List<TreasureDrillStepViewModel> stepViewModels)
		{
		}

		// Token: 0x06003E71 RID: 15985 RVA: 0x000148A7 File Offset: 0x00012AA7
		public void Dispose()
		{
		}

		// Token: 0x040023A4 RID: 9124
		[SerializeField]
		private VerticalLayout _verticalLayout;

		// Token: 0x040023A5 RID: 9125
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x040023A6 RID: 9126
		[SerializeField]
		private TreasureDrillStepFactory _factory;

		// Token: 0x040023A8 RID: 9128
		private const int VisibleStepsOnScroll = 5;

		// Token: 0x040023A9 RID: 9129
		private const int ScrollOffsetStepAmount = 2;

		// Token: 0x040023AA RID: 9130
		private const float ScrollOffset = 0.5f;
	}
}
