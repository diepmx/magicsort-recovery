using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.Home.TeamArena;
using Modules.Contexts.Home.TeamArena.UI;
using Modules.Contexts.Home.TeamQuest.Scripts;
using Modules.Contexts.Home.TeamQuest.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Chat
{
	// Token: 0x02000596 RID: 1430
	public class TeamChatEventController : MonoBehaviour
	{
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06002B26 RID: 11046 RVA: 0x0000E5D3 File Offset: 0x0000C7D3
		// (remove) Token: 0x06002B27 RID: 11047 RVA: 0x0000E5D5 File Offset: 0x0000C7D5
		public event Action OnEventViewsUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x0000E5D7 File Offset: 0x0000C7D7
		public void Initialize()
		{
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x0000E5D9 File Offset: 0x0000C7D9
		public void Dispose()
		{
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x0000E5DB File Offset: 0x0000C7DB
		public void Show()
		{
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x0000E5DD File Offset: 0x0000C7DD
		public void Hide()
		{
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0000E5DF File Offset: 0x0000C7DF
		private void RefreshView()
		{
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x0000E5E1 File Offset: 0x0000C7E1
		public bool IsThereAnActiveEvent()
		{
			return false;
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		public bool IsEventElementExpanded()
		{
			return false;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x0000E5E7 File Offset: 0x0000C7E7
		private void OnTeamQuestStateChanged()
		{
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x0000E5E9 File Offset: 0x0000C7E9
		private void InitializeTeamArenaView()
		{
		}

		// Token: 0x040017AC RID: 6060
		[SerializeField]
		private TeamQuestTeamChatElementView _teamQuestInfoView;

		// Token: 0x040017AD RID: 6061
		[SerializeField]
		private TeamArenaInfoView _teamArenaInfoView;

		// Token: 0x040017AE RID: 6062
		private TeamQuestService _teamQuestService;

		// Token: 0x040017AF RID: 6063
		private TeamArenaService _teamArenaService;

		// Token: 0x040017B0 RID: 6064
		private ITeamChatEventView _activeView;
	}
}
