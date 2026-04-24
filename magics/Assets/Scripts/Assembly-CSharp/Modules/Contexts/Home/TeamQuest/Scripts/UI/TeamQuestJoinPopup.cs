using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005B9 RID: 1465
	public class TeamQuestJoinPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002C44 RID: 11332 RVA: 0x0000EAF4 File Offset: 0x0000CCF4
		private void Awake()
		{
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x0000EAF6 File Offset: 0x0000CCF6
		private void OnDestroy()
		{
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x0000EAF8 File Offset: 0x0000CCF8
		private void OpenTeamQuestInfoPopUp()
		{
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x0000EAFA File Offset: 0x0000CCFA
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x0000EAFC File Offset: 0x0000CCFC
		private void JoinButtonOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x0000EAFE File Offset: 0x0000CCFE
		private void CloseButtonOnSelectSuccessEvent()
		{
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x0000EB00 File Offset: 0x0000CD00
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x0000EB03 File Offset: 0x0000CD03
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x0000EB06 File Offset: 0x0000CD06
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400184F RID: 6223
		[SerializeField]
		private Button _infoPopupButton;

		// Token: 0x04001850 RID: 6224
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001851 RID: 6225
		[SerializeField]
		private GameObject _joinATeamText;

		// Token: 0x04001852 RID: 6226
		[SerializeField]
		private GameObject _joinTeamQuestText;

		// Token: 0x04001853 RID: 6227
		[SerializeField]
		private Button _joinButton;

		// Token: 0x04001854 RID: 6228
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001855 RID: 6229
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001856 RID: 6230
		private TeamQuestService _teamQuestService;

		// Token: 0x04001857 RID: 6231
		private TeamsService _teamService;
	}
}
