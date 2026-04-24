using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC2 RID: 2754
	public class ChampionsLeagueLeaderboardPlayerElementView : ChampionsLeagueLeaderboardElementView
	{
		// Token: 0x06005D40 RID: 23872 RVA: 0x0001E59B File Offset: 0x0001C79B
		public override void Initialize()
		{
		}

		// Token: 0x06005D41 RID: 23873 RVA: 0x0001E59D File Offset: 0x0001C79D
		public override void SetRankDisplay(int newRankNumber)
		{
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x0001E59F File Offset: 0x0001C79F
		public override void SetHatCountForRankUpAnim(int oldHatCount)
		{
		}

		// Token: 0x06005D43 RID: 23875 RVA: 0x0001E5A1 File Offset: 0x0001C7A1
		public override void UpdateHatCountTween(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x06005D44 RID: 23876 RVA: 0x0001E5A3 File Offset: 0x0001C7A3
		public override void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x06005D45 RID: 23877 RVA: 0x0001E5A5 File Offset: 0x0001C7A5
		public override void SetModel(IChampionsLeagueLeaderboardViewModel championsLeagueLeaderboardViewModel)
		{
		}

		// Token: 0x06005D46 RID: 23878 RVA: 0x0001E5A7 File Offset: 0x0001C7A7
		public override void Recycle()
		{
		}

		// Token: 0x04003645 RID: 13893
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x04003646 RID: 13894
		[SerializeField]
		private TextMeshPro _teamText;

		// Token: 0x04003647 RID: 13895
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04003648 RID: 13896
		[SerializeField]
		private TextMeshPro _scoreText;

		// Token: 0x04003649 RID: 13897
		[SerializeField]
		private GameObject _myPlayerBackground;

		// Token: 0x0400364A RID: 13898
		[SerializeField]
		private GameObject _otherPlayerBackground;

		// Token: 0x0400364B RID: 13899
		[SerializeField]
		private ChampionsLeagueLeaderboardElementRewardView _rewardView;

		// Token: 0x0400364C RID: 13900
		[SerializeField]
		private ChampionsLeagueLeaderboardElementRankImageSelector _rankImageSelector;

		// Token: 0x0400364D RID: 13901
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400364E RID: 13902
		[SerializeField]
		private UserProfileView _userProfileView;
	}
}
