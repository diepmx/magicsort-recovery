using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000576 RID: 1398
	public class TeamInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A32 RID: 10802 RVA: 0x0000E23A File Offset: 0x0000C43A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x0000E23C File Offset: 0x0000C43C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x0000E23F File Offset: 0x0000C43F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x0000E242 File Offset: 0x0000C442
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x0000E245 File Offset: 0x0000C445
		public void UpdateTeamData(TeamDetailsViewModel teamDetails)
		{
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x0000E247 File Offset: 0x0000C447
		private void RefreshUserInfo()
		{
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x0000E249 File Offset: 0x0000C449
		private void Awake()
		{
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x0000E24B File Offset: 0x0000C44B
		private void OnDestroy()
		{
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x0000E24D File Offset: 0x0000C44D
		private void OnEditButtonSelected()
		{
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x0000E24F File Offset: 0x0000C44F
		private void OnRequestsButtonSelected()
		{
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x0000E251 File Offset: 0x0000C451
		private void OnLeaveButtonSelected()
		{
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x0000E253 File Offset: 0x0000C453
		private void OnJoinButtonSelected()
		{
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x0000E255 File Offset: 0x0000C455
		private void UpdateViews()
		{
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x0000E257 File Offset: 0x0000C457
		public void UpdateTeamData(EditTeamRequestModel teamDetails)
		{
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x0000E259 File Offset: 0x0000C459
		private void SetActivityText(long activity)
		{
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x0000E25B File Offset: 0x0000C45B
		private void InitializeButtons()
		{
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x0000E25D File Offset: 0x0000C45D
		private void OnShowToolTip(TeamMemberViewModel userData, Transform tooltipHolder)
		{
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x0000E25F File Offset: 0x0000C45F
		private bool ShouldReversedTooltip(TeamMemberViewModel userData)
		{
			return false;
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x0000E262 File Offset: 0x0000C462
		private void RemoveJoinRequest(string requestId)
		{
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x0000E264 File Offset: 0x0000C464
		private void UserRoleUpdated(string userId, MemberRole newRole)
		{
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x0000E266 File Offset: 0x0000C466
		private int GetColeaderCountInCurrentTeam()
		{
			return 0;
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x0000E269 File Offset: 0x0000C469
		public void ShowPendingButton()
		{
		}

		// Token: 0x040016E0 RID: 5856
		[SerializeField]
		private TMP_Text _nameText;

		// Token: 0x040016E1 RID: 5857
		[SerializeField]
		private TMP_Text _descriptionText;

		// Token: 0x040016E2 RID: 5858
		[SerializeField]
		private TMP_Text _activityText;

		// Token: 0x040016E3 RID: 5859
		[SerializeField]
		private TMP_Text _scoreText;

		// Token: 0x040016E4 RID: 5860
		[SerializeField]
		private TMP_Text _requiredLevelText;

		// Token: 0x040016E5 RID: 5861
		[SerializeField]
		private TMP_Text _capacityText;

		// Token: 0x040016E6 RID: 5862
		[SerializeField]
		private TMP_Text _typeText;

		// Token: 0x040016E7 RID: 5863
		[SerializeField]
		private SpriteRenderer _activityIcon;

		// Token: 0x040016E8 RID: 5864
		[SerializeField]
		private SpriteRenderer _teamBadge;

		// Token: 0x040016E9 RID: 5865
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040016EA RID: 5866
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040016EB RID: 5867
		[SerializeField]
		private UserSummaryViewAdapter _userViewAdapter;

		// Token: 0x040016EC RID: 5868
		[SerializeField]
		private GameObject _pendingContainer;

		// Token: 0x040016ED RID: 5869
		[SerializeField]
		private Button _joinButton;

		// Token: 0x040016EE RID: 5870
		[SerializeField]
		private Button _editButon;

		// Token: 0x040016EF RID: 5871
		[SerializeField]
		private Button _requestsButton;

		// Token: 0x040016F0 RID: 5872
		[SerializeField]
		private Button _leaveButton;

		// Token: 0x040016F1 RID: 5873
		[SerializeField]
		private GameObject _joinButtonHolder;

		// Token: 0x040016F2 RID: 5874
		[SerializeField]
		private GameObject _editButtonHolder;

		// Token: 0x040016F3 RID: 5875
		[SerializeField]
		private GameObject _requestsButtonHolder;

		// Token: 0x040016F4 RID: 5876
		[SerializeField]
		private GameObject _leaveButtonHolder;

		// Token: 0x040016F5 RID: 5877
		[SerializeField]
		private TeamInfoTooltip _tooltip;

		// Token: 0x040016F6 RID: 5878
		[SerializeField]
		private TeamInfoPopup.TeamActivitySettings[] _activitySettings;

		// Token: 0x040016F7 RID: 5879
		[SerializeField]
		private TeamsBadgeConfig _teamsBadgeConfig;

		// Token: 0x040016F8 RID: 5880
		[SerializeField]
		private TeamJoinRequestsView _view;

		// Token: 0x040016F9 RID: 5881
		[SerializeField]
		private GameObject _requestCountHolder;

		// Token: 0x040016FA RID: 5882
		[SerializeField]
		private TMP_Text _requestCountText;

		// Token: 0x040016FB RID: 5883
		private TeamInfoPopupArguments _arguments;

		// Token: 0x040016FC RID: 5884
		private TeamsService _teamsService;

		// Token: 0x040016FD RID: 5885
		private TeamViewModel _team;

		// Token: 0x040016FE RID: 5886
		private List<TeamMemberViewModel> _members;

		// Token: 0x040016FF RID: 5887
		private bool _userBelongTeam;

		// Token: 0x04001700 RID: 5888
		private MemberRole _userRole;

		// Token: 0x02000EF3 RID: 3827
		[Serializable]
		private struct TeamActivitySettings
		{
			// Token: 0x04004747 RID: 18247
			public long Activity;

			// Token: 0x04004748 RID: 18248
			public string LocalizationKey;

			// Token: 0x04004749 RID: 18249
			public Color Color;

			// Token: 0x0400474A RID: 18250
			public Sprite ActivityIcon;
		}
	}
}
