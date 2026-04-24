using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000579 RID: 1401
	public class TeamJoinRequestsView : MonoBehaviour
	{
		// Token: 0x06002A57 RID: 10839 RVA: 0x0000E29C File Offset: 0x0000C49C
		public void Show(List<TeamJoinRequestInfo> requests)
		{
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x0000E29E File Offset: 0x0000C49E
		private void Awake()
		{
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x0000E2A0 File Offset: 0x0000C4A0
		private void OnDestroy()
		{
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x0000E2A2 File Offset: 0x0000C4A2
		private void OnCloseSelected()
		{
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x0000E2A4 File Offset: 0x0000C4A4
		private void RemoveJoinRequest(string requestId)
		{
		}

		// Token: 0x04001714 RID: 5908
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x04001715 RID: 5909
		[SerializeField]
		private GameObject _noRequestView;

		// Token: 0x04001716 RID: 5910
		[SerializeField]
		private JoinRequestViewAdapter _viewAdapter;

		// Token: 0x04001717 RID: 5911
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001718 RID: 5912
		[SerializeField]
		private ScrollBar _scrollBar;
	}
}
