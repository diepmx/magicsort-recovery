using System;
using Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.StepRewardsScrollBar
{
	// Token: 0x02000607 RID: 1543
	public class TeamArenaStepRewardView : BasicView
	{
		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00029664 File Offset: 0x00027864
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x0000F613 File Offset: 0x0000D813
		// (set) Token: 0x06002E7A RID: 11898 RVA: 0x0000F61B File Offset: 0x0000D81B
		public override int Id { get; set; }

		// Token: 0x06002E7B RID: 11899 RVA: 0x0000F624 File Offset: 0x0000D824
		public override void Initialize()
		{
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x0000F626 File Offset: 0x0000D826
		public override void Recycle()
		{
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x0000F628 File Offset: 0x0000D828
		public void SetViewModel(TeamArenaStepRewardViewModel viewModel)
		{
		}

		// Token: 0x04001A39 RID: 6713
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x04001A3A RID: 6714
		[SerializeField]
		private TeamArenaLeaderboardRewardView _rewardView;

		// Token: 0x04001A3B RID: 6715
		[SerializeField]
		private GameObject _finalRewardContainer;

		// Token: 0x04001A3C RID: 6716
		[SerializeField]
		private GameObject _claimedRewardContainer;

		// Token: 0x04001A3D RID: 6717
		[SerializeField]
		private GameObject _defaultRewardContainer;

		// Token: 0x04001A3E RID: 6718
		[SerializeField]
		private GameObject _tickContainer;

		// Token: 0x04001A3F RID: 6719
		[SerializeField]
		private GameObject _lockContainer;

		// Token: 0x04001A40 RID: 6720
		[SerializeField]
		private GameObject _shineVfxContainer;

		// Token: 0x04001A41 RID: 6721
		[SerializeField]
		private GameObject _bottomStick;

		// Token: 0x04001A42 RID: 6722
		[SerializeField]
		private GameObject _topStick;

		// Token: 0x04001A43 RID: 6723
		[SerializeField]
		private GameObject _rankBgDefault;

		// Token: 0x04001A44 RID: 6724
		[SerializeField]
		private GameObject _rankBgLocked;

		// Token: 0x04001A45 RID: 6725
		[SerializeField]
		private GameObject _rewardContainer;

		// Token: 0x04001A46 RID: 6726
		[SerializeField]
		private TMP_Text _rankText;
	}
}
