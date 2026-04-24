using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000967 RID: 2407
	public class JourneyController : MonoBehaviour
	{
		// Token: 0x06005026 RID: 20518 RVA: 0x0001A20B File Offset: 0x0001840B
		[Button]
		public void Initialize()
		{
		}

		// Token: 0x06005027 RID: 20519 RVA: 0x0001A20D File Offset: 0x0001840D
		public void Dispose()
		{
		}

		// Token: 0x06005028 RID: 20520 RVA: 0x0001A20F File Offset: 0x0001840F
		private void OnPosterSelected(PosterViewModel selectedPosterViewModel)
		{
		}

		// Token: 0x06005029 RID: 20521 RVA: 0x0001A211 File Offset: 0x00018411
		private void OnNewRewardsGenerated()
		{
		}

		// Token: 0x0600502A RID: 20522 RVA: 0x0001A213 File Offset: 0x00018413
		private void OnJourneyPreProgressUpdate()
		{
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x0001A215 File Offset: 0x00018415
		private void OnJourneyProgressUpdated(bool isAnyRewardClaimed)
		{
		}

		// Token: 0x0600502C RID: 20524 RVA: 0x0001A217 File Offset: 0x00018417
		public Tween PlayRewardClaimAnimations()
		{
			return null;
		}

		// Token: 0x0600502D RID: 20525 RVA: 0x0001A21A File Offset: 0x0001841A
		public Tween PlayPosterClaimAnimations()
		{
			return null;
		}

		// Token: 0x0600502E RID: 20526 RVA: 0x0001A21D File Offset: 0x0001841D
		private void UpdateVisibleViews()
		{
		}

		// Token: 0x0600502F RID: 20527 RVA: 0x0001A21F File Offset: 0x0001841F
		private void PrepareJourneyProgressBar(float yOffset = 0f)
		{
		}

		// Token: 0x06005030 RID: 20528 RVA: 0x0001A221 File Offset: 0x00018421
		public void PrepareJourneyProgressBarForPosterClaim()
		{
		}

		// Token: 0x06005031 RID: 20529 RVA: 0x0001A223 File Offset: 0x00018423
		private void UpdateIndicatorView()
		{
		}

		// Token: 0x06005032 RID: 20530 RVA: 0x0002A1BC File Offset: 0x000283BC
		private Vector3 CalculateProgressBarPosition(JourneyController.ClaimInfo claimInfo, bool forceStartPos = false, float yOffset = 0f)
		{
			return default(Vector3);
		}

		// Token: 0x06005033 RID: 20531 RVA: 0x0002A1D4 File Offset: 0x000283D4
		private JourneyController.ClaimInfo GetClaimInfo()
		{
			return default(JourneyController.ClaimInfo);
		}

		// Token: 0x06005034 RID: 20532 RVA: 0x0001A225 File Offset: 0x00018425
		public void Show()
		{
		}

		// Token: 0x04002E13 RID: 11795
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002E14 RID: 11796
		[SerializeField]
		private BasicScrollAdapter _journeyScrollAdapter;

		// Token: 0x04002E15 RID: 11797
		[SerializeField]
		private JourneyScrollViewAdapter _journeyScrollViewAdapter;

		// Token: 0x04002E16 RID: 11798
		[SerializeField]
		private JourneyProgressBarController _journeyProgressBarController;

		// Token: 0x04002E17 RID: 11799
		[SerializeField]
		private JourneyProgressIndicatorController _journeyProgressIndicatorController;

		// Token: 0x04002E18 RID: 11800
		[SerializeField]
		private JourneyBackgroundItemLooper _journeyBackgroundItemLooper;

		// Token: 0x04002E19 RID: 11801
		private JourneyViewModel _journeyViewModel;

		// Token: 0x020010B7 RID: 4279
		public struct ClaimInfo
		{
			// Token: 0x04004DFD RID: 19965
			public int LastClaimedItemIndex;

			// Token: 0x04004DFE RID: 19966
			public int LastClaimedItemLevel;

			// Token: 0x04004DFF RID: 19967
			public int FirstNotClaimedItemLevel;

			// Token: 0x04004E00 RID: 19968
			public int FirstNotClaimedItemIndex;
		}
	}
}
