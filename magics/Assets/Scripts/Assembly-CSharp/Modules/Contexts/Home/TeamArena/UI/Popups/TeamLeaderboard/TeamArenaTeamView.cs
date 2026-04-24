using System;
using Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard
{
	// Token: 0x02000605 RID: 1541
	public class TeamArenaTeamView : TeamArenaLeaderboardViewBase
	{
		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x0002964C File Offset: 0x0002784C
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		public override int Id { get; set; }

		// Token: 0x06002E6F RID: 11887 RVA: 0x0000F5F5 File Offset: 0x0000D7F5
		public override void Initialize()
		{
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x0000F5F7 File Offset: 0x0000D7F7
		public override void Recycle()
		{
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x0000F5F9 File Offset: 0x0000D7F9
		public override void SetViewModel(ITeamArenaLeaderboardViewModel viewModel)
		{
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x0000F5FB File Offset: 0x0000D7FB
		private void ShowRank(int rank)
		{
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x0000F5FD File Offset: 0x0000D7FD
		private void OnEnable()
		{
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x0000F5FF File Offset: 0x0000D7FF
		private void OnDisable()
		{
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x0000F601 File Offset: 0x0000D801
		private void OnTeamButtonSelected()
		{
		}

		// Token: 0x04001A29 RID: 6697
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x04001A2A RID: 6698
		[SerializeField]
		private Button _teamButton;

		// Token: 0x04001A2B RID: 6699
		[SerializeField]
		private TeamArenaLeaderboardRewardView _rewardView;

		// Token: 0x04001A2C RID: 6700
		[SerializeField]
		private TMP_Text _nameText;

		// Token: 0x04001A2D RID: 6701
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x04001A2E RID: 6702
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x04001A2F RID: 6703
		[SerializeField]
		private SpriteRenderer _badgeRenderer;

		// Token: 0x04001A30 RID: 6704
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x04001A31 RID: 6705
		[SerializeField]
		private GameObject[] _rankBgs;

		// Token: 0x04001A32 RID: 6706
		[SerializeField]
		private GameObject _myTeamBg;

		// Token: 0x04001A33 RID: 6707
		[SerializeField]
		private GameObject _defaultBg;

		// Token: 0x04001A34 RID: 6708
		[SerializeField]
		private GameObject _defaultScoreBg;

		// Token: 0x04001A35 RID: 6709
		[SerializeField]
		private GameObject _myTeamScoreBg;

		// Token: 0x04001A36 RID: 6710
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04001A38 RID: 6712
		private TeamArenaTeamViewModel _viewModel;
	}
}
