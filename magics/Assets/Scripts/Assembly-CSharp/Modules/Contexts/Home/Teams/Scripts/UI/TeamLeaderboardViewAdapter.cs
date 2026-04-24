using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200056B RID: 1387
	public class TeamLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x0000E119 File Offset: 0x0000C319
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x0000E11C File Offset: 0x0000C31C
		public void SetTeamData(List<LeaderboardTeam> teams)
		{
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x0000E11E File Offset: 0x0000C31E
		public override void Initialize()
		{
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x0002943C File Offset: 0x0002763C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x0000E120 File Offset: 0x0000C320
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x0000E123 File Offset: 0x0000C323
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x0000E125 File Offset: 0x0000C325
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x0000E127 File Offset: 0x0000C327
		public override void Reverse()
		{
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x0000E129 File Offset: 0x0000C329
		private void Awake()
		{
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x0000E12B File Offset: 0x0000C32B
		public LeaderboardTeam GetTeamData(string teamId, out int index)
		{
			index = 0;
			return null;
		}

		// Token: 0x0400169B RID: 5787
		[SerializeField]
		private TeamLeaderboardViewFactory _factory;

		// Token: 0x0400169C RID: 5788
		private List<LeaderboardTeam> _teams;

		// Token: 0x0400169D RID: 5789
		private TeamsService _teamsService;
	}
}
