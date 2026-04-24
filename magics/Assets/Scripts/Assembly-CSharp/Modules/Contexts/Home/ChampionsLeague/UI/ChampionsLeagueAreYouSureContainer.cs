using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Contexts.Home.ChampionsLeague.Services;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AAE RID: 2734
	public class ChampionsLeagueAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x06005CD6 RID: 23766 RVA: 0x0001E435 File Offset: 0x0001C635
		public override void Initialize()
		{
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x0001E437 File Offset: 0x0001C637
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x0001E43A File Offset: 0x0001C63A
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06005CD9 RID: 23769 RVA: 0x0001E43D File Offset: 0x0001C63D
		public override void Hide()
		{
		}

		// Token: 0x040035FA RID: 13818
		[SerializeField]
		private ChampionsLeagueAreYouSureView _areYouSureView;

		// Token: 0x040035FB RID: 13819
		private ChampionsLeagueService _championsLeagueService;
	}
}
