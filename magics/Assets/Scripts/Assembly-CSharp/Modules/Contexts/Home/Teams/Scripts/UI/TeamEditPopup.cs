using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000574 RID: 1396
	public class TeamEditPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002A1D RID: 10781 RVA: 0x0000E1E7 File Offset: 0x0000C3E7
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x0000E1E9 File Offset: 0x0000C3E9
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x0000E1EC File Offset: 0x0000C3EC
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x0000E1EF File Offset: 0x0000C3EF
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x0000E1F2 File Offset: 0x0000C3F2
		private void Awake()
		{
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		private void OnDestroy()
		{
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x0000E1F6 File Offset: 0x0000C3F6
		private void Initialize()
		{
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
		private void OnCloseSelected()
		{
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x0000E1FA File Offset: 0x0000C3FA
		private void OnChooseBadgeSelected()
		{
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		private void OnTeamsBadgeSelected(int selectedBadgeId)
		{
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x0000E1FE File Offset: 0x0000C3FE
		private void OnMinLevelDecSelected()
		{
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x0000E200 File Offset: 0x0000C400
		private void OnMinLevelIncSelected()
		{
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x0000E202 File Offset: 0x0000C402
		private void OnBadgeSelectionViewClosed()
		{
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x0000E204 File Offset: 0x0000C404
		private void OnDescriptionChanged(string description)
		{
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x0000E206 File Offset: 0x0000C406
		private void OnSaveSelected()
		{
		}

		// Token: 0x040016CB RID: 5835
		[SerializeField]
		private Button _saveButton;

		// Token: 0x040016CC RID: 5836
		[SerializeField]
		private Button _chooseBadgeButton;

		// Token: 0x040016CD RID: 5837
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040016CE RID: 5838
		[SerializeField]
		private Button _minLevelDecButton;

		// Token: 0x040016CF RID: 5839
		[SerializeField]
		private Button _minLevelIncButton;

		// Token: 0x040016D0 RID: 5840
		[SerializeField]
		private TMP_Text _minLevelText;

		// Token: 0x040016D1 RID: 5841
		[SerializeField]
		private SpriteRenderer _selectedBadgeImage;

		// Token: 0x040016D2 RID: 5842
		[SerializeField]
		private TMP_Text _teamNameText;

		// Token: 0x040016D3 RID: 5843
		[SerializeField]
		private TMP_InputField _teamDescriptionInput;

		// Token: 0x040016D4 RID: 5844
		[SerializeField]
		private TeamTypeToggleView _toggleView;

		// Token: 0x040016D5 RID: 5845
		[SerializeField]
		private BadgeSelectionView _badgeSelectionView;

		// Token: 0x040016D6 RID: 5846
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x040016D7 RID: 5847
		[SerializeField]
		private Canvas _inputCanvas;

		// Token: 0x040016D8 RID: 5848
		private TeamViewModel _teamModel;

		// Token: 0x040016D9 RID: 5849
		private int _editedBadgeId;

		// Token: 0x040016DA RID: 5850
		private int _minLevel;

		// Token: 0x040016DB RID: 5851
		private int _levelStep;

		// Token: 0x040016DC RID: 5852
		private IPlayerService _playerService;

		// Token: 0x040016DD RID: 5853
		private TeamsService _teamsService;
	}
}
