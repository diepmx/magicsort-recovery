using System;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards;
using Modules.Contexts.Home.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard
{
	// Token: 0x020005CB RID: 1483
	public class TeamQuestLeaderboardElementView : LeaderboardElementView
	{
		// Token: 0x06002CE2 RID: 11490 RVA: 0x0000EE75 File Offset: 0x0000D075
		public void Awake()
		{
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x0000EE77 File Offset: 0x0000D077
		public override void Initialize()
		{
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x0000EE79 File Offset: 0x0000D079
		public override void SetModel(ITeamQuestLeaderboardItemViewModel teamQuestLeaderboardItemViewModel)
		{
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x0000EE7B File Offset: 0x0000D07B
		public void SetModelInternal(TeamQuestLeaderboardPlayerViewModel teamQuestLeaderboardViewModel)
		{
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x0000EE7D File Offset: 0x0000D07D
		public override void Recycle()
		{
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x0000EE7F File Offset: 0x0000D07F
		public void OnDestroy()
		{
		}

		// Token: 0x040018EB RID: 6379
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x040018EC RID: 6380
		[SerializeField]
		private TextMeshPro _scoreText;

		// Token: 0x040018ED RID: 6381
		[SerializeField]
		private GameObject _myPlayerBackground;

		// Token: 0x040018EE RID: 6382
		[SerializeField]
		private GameObject _otherPlayerBackground;

		// Token: 0x040018EF RID: 6383
		[SerializeField]
		private GameObject _myPlayerTextBackground;

		// Token: 0x040018F0 RID: 6384
		[SerializeField]
		private GameObject _otherPlayerTextBackground;

		// Token: 0x040018F1 RID: 6385
		[SerializeField]
		private DuckFestivalLeaderboardElementRankImageSelector _rankImageSelector;

		// Token: 0x040018F2 RID: 6386
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040018F3 RID: 6387
		[SerializeField]
		private UserProfileView _userProfileView;
	}
}
