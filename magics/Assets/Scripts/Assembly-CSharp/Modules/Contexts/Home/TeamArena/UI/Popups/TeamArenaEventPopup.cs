using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005FA RID: 1530
	public class TeamArenaEventPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002E15 RID: 11797 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x0000F4E6 File Offset: 0x0000D6E6
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x0000F4E9 File Offset: 0x0000D6E9
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x0000F4EF File Offset: 0x0000D6EF
		private void UpdateView(TeamArenaEventPopupArgs args)
		{
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x0000F4F1 File Offset: 0x0000D6F1
		private void Awake()
		{
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x0000F4F3 File Offset: 0x0000D6F3
		private void OnDestroy()
		{
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x0000F4F5 File Offset: 0x0000D6F5
		private void OnInfoButtonSelected()
		{
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x0000F4F7 File Offset: 0x0000D6F7
		private void Dispose()
		{
		}

		// Token: 0x040019DC RID: 6620
		[SerializeField]
		private Button _infoButton;

		// Token: 0x040019DD RID: 6621
		[SerializeField]
		private Timer _timer;

		// Token: 0x040019DE RID: 6622
		[SerializeField]
		private TeamArenaEventInProgressController _inProgressController;

		// Token: 0x040019DF RID: 6623
		[SerializeField]
		private TeamArenaEventResultController _resultController;

		// Token: 0x040019E0 RID: 6624
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040019E1 RID: 6625
		private IPopUpService _popUpService;

		// Token: 0x040019E2 RID: 6626
		private TeamArenaService _teamArenaService;
	}
}
