using System;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard
{
	// Token: 0x020005D1 RID: 1489
	public class TeamQuestLeaderboardView : MonoBehaviour
	{
		// Token: 0x06002D06 RID: 11526 RVA: 0x0000EF77 File Offset: 0x0000D177
		public void Initialize()
		{
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x0000EF79 File Offset: 0x0000D179
		public void Dispose()
		{
		}

		// Token: 0x04001900 RID: 6400
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001901 RID: 6401
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001902 RID: 6402
		[SerializeField]
		private TeamQuestLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04001903 RID: 6403
		private Vector3 _userViewWorldPosition;
	}
}
