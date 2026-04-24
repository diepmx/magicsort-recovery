using System;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000583 RID: 1411
	public class TeamsNavigationController : MonoBehaviour
	{
		// Token: 0x06002A96 RID: 10902 RVA: 0x0000E37C File Offset: 0x0000C57C
		public void Show()
		{
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x0000E37E File Offset: 0x0000C57E
		public void Initialize()
		{
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x0000E380 File Offset: 0x0000C580
		public void Dispose()
		{
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x0000E382 File Offset: 0x0000C582
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x04001749 RID: 5961
		[SerializeField]
		private Tab[] _tabs;

		// Token: 0x0400174A RID: 5962
		[SerializeField]
		private SearchView _searchView;

		// Token: 0x0400174B RID: 5963
		[SerializeField]
		private CreateView _createView;
	}
}
