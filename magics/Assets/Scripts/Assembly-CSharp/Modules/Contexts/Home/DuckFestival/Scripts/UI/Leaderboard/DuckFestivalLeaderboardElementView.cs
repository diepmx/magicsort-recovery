using System;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A3F RID: 2623
	public class DuckFestivalLeaderboardElementView : BasicView
	{
		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060058F8 RID: 22776 RVA: 0x0001D1F6 File Offset: 0x0001B3F6
		// (set) Token: 0x060058F9 RID: 22777 RVA: 0x0001D1FE File Offset: 0x0001B3FE
		public override int Id { get; set; }

		// Token: 0x060058FA RID: 22778 RVA: 0x0001D207 File Offset: 0x0001B407
		public void Awake()
		{
		}

		// Token: 0x060058FB RID: 22779 RVA: 0x0001D209 File Offset: 0x0001B409
		public override void Initialize()
		{
		}

		// Token: 0x060058FC RID: 22780 RVA: 0x0001D20B File Offset: 0x0001B40B
		public void SetRankDisplay(int newRankNumber)
		{
		}

		// Token: 0x060058FD RID: 22781 RVA: 0x0001D20D File Offset: 0x0001B40D
		public void SetHatCountForRankUpAnim(int oldHatCount)
		{
		}

		// Token: 0x060058FE RID: 22782 RVA: 0x0001D20F File Offset: 0x0001B40F
		public void UpdateHatCountTween(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x060058FF RID: 22783 RVA: 0x0001D211 File Offset: 0x0001B411
		public void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x06005900 RID: 22784 RVA: 0x0001D213 File Offset: 0x0001B413
		public void SetModel(DuckFestivalLeaderboardViewModel duckLeaderboardViewModel)
		{
		}

		// Token: 0x06005901 RID: 22785 RVA: 0x0001D215 File Offset: 0x0001B415
		public override void Recycle()
		{
		}

		// Token: 0x06005902 RID: 22786 RVA: 0x0001D217 File Offset: 0x0001B417
		public void AddSortingGroup(string popup, int i)
		{
		}

		// Token: 0x06005903 RID: 22787 RVA: 0x0001D219 File Offset: 0x0001B419
		public void RemoveSortingGroup()
		{
		}

		// Token: 0x06005904 RID: 22788 RVA: 0x0001D21B File Offset: 0x0001B41B
		public void OnDestroy()
		{
		}

		// Token: 0x0400331B RID: 13083
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x0400331C RID: 13084
		[SerializeField]
		private TextMeshPro _scoreText;

		// Token: 0x0400331D RID: 13085
		[SerializeField]
		private GameObject _myPlayerBackground;

		// Token: 0x0400331E RID: 13086
		[SerializeField]
		private GameObject _otherPlayerBackground;

		// Token: 0x0400331F RID: 13087
		[SerializeField]
		private GameObject _myPlayerTextBackground;

		// Token: 0x04003320 RID: 13088
		[SerializeField]
		private GameObject _otherPlayerTextBackground;

		// Token: 0x04003321 RID: 13089
		[SerializeField]
		private DuckFestivalLeaderboardElementRewardView _rewardView;

		// Token: 0x04003322 RID: 13090
		[SerializeField]
		private DuckFestivalLeaderboardElementRankImageSelector _rankImageSelector;

		// Token: 0x04003323 RID: 13091
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04003324 RID: 13092
		[SerializeField]
		private UserProfileView _userProfileView;
	}
}
