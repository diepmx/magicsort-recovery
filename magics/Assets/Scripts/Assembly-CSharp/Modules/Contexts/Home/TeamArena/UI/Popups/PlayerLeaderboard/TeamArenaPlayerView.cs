using System;
using Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard
{
	// Token: 0x02000610 RID: 1552
	public class TeamArenaPlayerView : TeamArenaLeaderboardViewBase
	{
		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x000296F4 File Offset: 0x000278F4
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x0000F6CF File Offset: 0x0000D8CF
		// (set) Token: 0x06002EAF RID: 11951 RVA: 0x0000F6D7 File Offset: 0x0000D8D7
		public override int Id { get; set; }

		// Token: 0x06002EB0 RID: 11952 RVA: 0x0000F6E0 File Offset: 0x0000D8E0
		public override void SetViewModel(ITeamArenaLeaderboardViewModel viewModel)
		{
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
		private void SetRank(int rank)
		{
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		public override void Initialize()
		{
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x0000F6E6 File Offset: 0x0000D8E6
		public override void Recycle()
		{
		}

		// Token: 0x04001A56 RID: 6742
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x04001A57 RID: 6743
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x04001A58 RID: 6744
		[SerializeField]
		private TeamArenaLeaderboardRewardView _rewardView;

		// Token: 0x04001A59 RID: 6745
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x04001A5A RID: 6746
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x04001A5B RID: 6747
		[SerializeField]
		private GameObject[] _rankBgs;

		// Token: 0x04001A5C RID: 6748
		[SerializeField]
		private GameObject _defaultBg;

		// Token: 0x04001A5D RID: 6749
		[SerializeField]
		private GameObject _myUserBg;

		// Token: 0x04001A5E RID: 6750
		[SerializeField]
		private GameObject _defaultScoreBg;

		// Token: 0x04001A5F RID: 6751
		[SerializeField]
		private GameObject _myUserScoreBg;

		// Token: 0x04001A60 RID: 6752
		[SerializeField]
		private Button _userButton;

		// Token: 0x04001A62 RID: 6754
		private TeamArenaPlayerViewModel _viewModel;
	}
}
