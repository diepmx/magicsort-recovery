using System;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000582 RID: 1410
	public class TeamsLobbyButtonController : MonoBehaviour
	{
		// Token: 0x06002A91 RID: 10897 RVA: 0x0000E36C File Offset: 0x0000C56C
		public void Initialize()
		{
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x0000E36E File Offset: 0x0000C56E
		public void Dispose()
		{
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x0000E370 File Offset: 0x0000C570
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x0000E372 File Offset: 0x0000C572
		private void OnTeamsLobbyButtonSelected()
		{
		}

		// Token: 0x04001745 RID: 5957
		[SerializeField]
		private TeamChatController _chatController;

		// Token: 0x04001746 RID: 5958
		[SerializeField]
		private Button _teamsLobbyButton;

		// Token: 0x04001747 RID: 5959
		private PageType _prevPageType;

		// Token: 0x04001748 RID: 5960
		private bool _canMoveScroll;
	}
}
