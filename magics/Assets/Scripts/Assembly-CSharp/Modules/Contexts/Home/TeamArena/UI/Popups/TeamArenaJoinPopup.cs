using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x02000600 RID: 1536
	public class TeamArenaJoinPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002E43 RID: 11843 RVA: 0x0000F572 File Offset: 0x0000D772
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x0000F574 File Offset: 0x0000D774
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x0000F577 File Offset: 0x0000D777
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x0000F57A File Offset: 0x0000D77A
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x0000F57D File Offset: 0x0000D77D
		private void Awake()
		{
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x0000F57F File Offset: 0x0000D77F
		private void OnDestroy()
		{
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x0000F581 File Offset: 0x0000D781
		private void OnInfoButtonSelected()
		{
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x0000F583 File Offset: 0x0000D783
		private void OnContinueButtonSelected()
		{
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x0000F585 File Offset: 0x0000D785
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x04001A04 RID: 6660
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001A05 RID: 6661
		[SerializeField]
		private Button _infoButton;

		// Token: 0x04001A06 RID: 6662
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001A07 RID: 6663
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001A08 RID: 6664
		[SerializeField]
		private GameObject _noTeamWarningContainer;

		// Token: 0x04001A09 RID: 6665
		[SerializeField]
		private GameObject _notEnoughMemberWarningContainer;

		// Token: 0x04001A0A RID: 6666
		[SerializeField]
		private GameObject _eligibleContainer;

		// Token: 0x04001A0B RID: 6667
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001A0C RID: 6668
		private IPopUpService _popUpService;

		// Token: 0x04001A0D RID: 6669
		private TeamArenaService _teamArenaService;

		// Token: 0x04001A0E RID: 6670
		private TeamsService _teamsService;

		// Token: 0x04001A0F RID: 6671
		private TeamArenaJoinPopupArguments _args;
	}
}
