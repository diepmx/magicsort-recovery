using System;
using System.Collections.Generic;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.Country;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI.World;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x02000761 RID: 1889
	public class PlayersLeaderboardController : MonoBehaviour
	{
		// Token: 0x06003B80 RID: 15232 RVA: 0x00013A05 File Offset: 0x00011C05
		public void Initialize()
		{
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x00013A07 File Offset: 0x00011C07
		public void Dispose()
		{
		}

		// Token: 0x06003B82 RID: 15234 RVA: 0x00013A09 File Offset: 0x00011C09
		public void Show()
		{
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x00013A0B File Offset: 0x00011C0B
		public void Hide()
		{
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x00013A0D File Offset: 0x00011C0D
		private void Awake()
		{
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x00013A0F File Offset: 0x00011C0F
		private void OnDestroy()
		{
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x00013A11 File Offset: 0x00011C11
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x0400222F RID: 8751
		[SerializeField]
		private List<Tab> _tabs;

		// Token: 0x04002230 RID: 8752
		[SerializeField]
		private WorldLeaderboardController _worldLeaderboardController;

		// Token: 0x04002231 RID: 8753
		[SerializeField]
		private CountryLeaderboardController _countryLeaderboardController;
	}
}
