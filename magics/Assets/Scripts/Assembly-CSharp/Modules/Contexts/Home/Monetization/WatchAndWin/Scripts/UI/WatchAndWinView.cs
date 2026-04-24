using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000787 RID: 1927
	public class WatchAndWinView : MonoBehaviour
	{
		// Token: 0x06003CD5 RID: 15573 RVA: 0x0001405C File Offset: 0x0001225C
		public void Show(List<RewardModel> rewardModels, int progress, int maxProgress, int stepProgress, List<int> requiredAdCountsToWatch)
		{
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x0001405E File Offset: 0x0001225E
		public void Hide()
		{
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x00014060 File Offset: 0x00012260
		public Sequence IncreaseProgressAnimation(int progress, List<int> requiredAdCountsToWatch, int stepProgress)
		{
			return null;
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x00014063 File Offset: 0x00012263
		private void SetRequiredAdCountsTexts(List<int> requiredAdCountsToWatch)
		{
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x00014065 File Offset: 0x00012265
		private void SetPivot(int progress, List<int> requiredAdCountsToWatch)
		{
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x00014067 File Offset: 0x00012267
		public void SetSeparatorSprites(int stepProgress)
		{
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x00014069 File Offset: 0x00012269
		public void SetCoins(List<RewardModel> rewardModels, int stepProgress)
		{
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x0001406B File Offset: 0x0001226B
		public void SetGreenTicks(int stepProgress)
		{
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x0001406D File Offset: 0x0001226D
		public void SetProgressBar(int progress, List<int> requiredAdCountsToWatch)
		{
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x0001406F File Offset: 0x0001226F
		private Tween PlayProgressBarSize(float targetBarSizeX)
		{
			return null;
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x00014072 File Offset: 0x00012272
		private Tween PlayProgressBarPivot(float targetPivotXPosition)
		{
			return null;
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x00014075 File Offset: 0x00012275
		private Tween PlayGreenTickAt(int progress)
		{
			return null;
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x00014078 File Offset: 0x00012278
		private Tween PlayPivotText(int from, int to)
		{
			return null;
		}

		// Token: 0x040022E0 RID: 8928
		[SerializeField]
		private List<TextMeshPro> _coinTexts;

		// Token: 0x040022E1 RID: 8929
		[SerializeField]
		private List<TextMeshPro> _requiredAdCountsToWatchTexts;

		// Token: 0x040022E2 RID: 8930
		[SerializeField]
		private List<GameObject> _greenTicks;

		// Token: 0x040022E3 RID: 8931
		[SerializeField]
		private List<SpriteRenderer> _progressSeparators;

		// Token: 0x040022E4 RID: 8932
		[SerializeField]
		private Sprite _blueSeparator;

		// Token: 0x040022E5 RID: 8933
		[SerializeField]
		private Sprite _brownSeparator;

		// Token: 0x040022E6 RID: 8934
		[SerializeField]
		private SpriteRenderer _progressBarSprite;

		// Token: 0x040022E7 RID: 8935
		[SerializeField]
		private Transform _pivot;

		// Token: 0x040022E8 RID: 8936
		[SerializeField]
		private TextMeshPro _pivotText;

		// Token: 0x040022E9 RID: 8937
		[SerializeField]
		private WatchAndWinAnimationConfig _config;
	}
}
