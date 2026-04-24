using System;
using Modules.Infrastructure.Network.Socketv2;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000581 RID: 1409
	public class TeamsController : MonoBehaviour
	{
		// Token: 0x06002A86 RID: 10886 RVA: 0x0000E34F File Offset: 0x0000C54F
		public void Show()
		{
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x0000E351 File Offset: 0x0000C551
		public void Hide()
		{
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0000E353 File Offset: 0x0000C553
		public void Initialize()
		{
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x0000E355 File Offset: 0x0000C555
		public void Dispose()
		{
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x0000E357 File Offset: 0x0000C557
		private void UpdateView()
		{
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x0000E359 File Offset: 0x0000C559
		private bool CanRefreshTeams()
		{
			return false;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x0000E35C File Offset: 0x0000C55C
		private void TryInitializeTeams()
		{
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x0000E35E File Offset: 0x0000C55E
		private void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x0000E360 File Offset: 0x0000C560
		private void OnApplicationPause(bool pauseStatus)
		{
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x0000E362 File Offset: 0x0000C562
		private void DisableAllViews()
		{
		}

		// Token: 0x04001735 RID: 5941
		[SerializeField]
		private GameObject _disabledView;

		// Token: 0x04001736 RID: 5942
		[SerializeField]
		private GameObject _lockedView;

		// Token: 0x04001737 RID: 5943
		[SerializeField]
		private GameObject _navigationView;

		// Token: 0x04001738 RID: 5944
		[SerializeField]
		private GameObject _loadingView;

		// Token: 0x04001739 RID: 5945
		[SerializeField]
		private GameObject _noConnectionView;

		// Token: 0x0400173A RID: 5946
		[SerializeField]
		private GameObject _teamChatView;

		// Token: 0x0400173B RID: 5947
		[SerializeField]
		private GameObject _joinView;

		// Token: 0x0400173C RID: 5948
		[SerializeField]
		private TeamsNavigationController _teamNavigationController;

		// Token: 0x0400173D RID: 5949
		[SerializeField]
		private TeamChatController _teamChatController;

		// Token: 0x0400173E RID: 5950
		[SerializeField]
		private TeamsLobbyButtonController _teamsLobbyButton;

		// Token: 0x0400173F RID: 5951
		[SerializeField]
		private TMP_Text _lockedText;

		// Token: 0x04001740 RID: 5952
		private bool _isShown;

		// Token: 0x04001741 RID: 5953
		private bool _firstShow;

		// Token: 0x04001742 RID: 5954
		private DateTime _lostFocus;

		// Token: 0x04001743 RID: 5955
		private WebSocketManager _socketManager;

		// Token: 0x04001744 RID: 5956
		private TeamsService _teamsService;
	}
}
