using System;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200057E RID: 1406
	public class TeamNotificationController : MonoBehaviour
	{
		// Token: 0x06002A75 RID: 10869 RVA: 0x0000E316 File Offset: 0x0000C516
		private void Awake()
		{
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x0000E318 File Offset: 0x0000C518
		private void OnDestroy()
		{
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x0000E31A File Offset: 0x0000C51A
		private void OnUserTeamDataUpdated()
		{
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0000E31C File Offset: 0x0000C51C
		private void TeamChatUpdated()
		{
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x0000E31E File Offset: 0x0000C51E
		private void OnMessageReceived(TeamsChatMessageViewModel _)
		{
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x0000E320 File Offset: 0x0000C520
		private void OnMessageRemoved(TeamsChatMessageViewModel _)
		{
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x0000E322 File Offset: 0x0000C522
		private void OnMessageSent(TeamsChatMessageViewModel _)
		{
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x0000E324 File Offset: 0x0000C524
		private void HelpMessageUpdated(TeamsChatMessageViewModel _)
		{
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x0000E326 File Offset: 0x0000C526
		private void UpdateView()
		{
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x0000E328 File Offset: 0x0000C528
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x0400172D RID: 5933
		[SerializeField]
		private TMP_Text _notificationCount;

		// Token: 0x0400172E RID: 5934
		[SerializeField]
		private GameObject _notificationContainer;

		// Token: 0x0400172F RID: 5935
		private TeamChatService _chatService;

		// Token: 0x04001730 RID: 5936
		private TeamsService _teamsService;
	}
}
