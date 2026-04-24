using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC5 RID: 2757
	public class ChampionsLeagueLeaderboardPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005D60 RID: 23904 RVA: 0x0001E66B File Offset: 0x0001C86B
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005D61 RID: 23905 RVA: 0x0001E66D File Offset: 0x0001C86D
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005D62 RID: 23906 RVA: 0x0001E670 File Offset: 0x0001C870
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005D63 RID: 23907 RVA: 0x0001E673 File Offset: 0x0001C873
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400365D RID: 13917
		[SerializeField]
		private ChampionsLeagueLeaderboardElementPlacementController _championsLeagueLeaderboard;

		// Token: 0x0400365E RID: 13918
		[SerializeField]
		private ChampionsLeagueLeaderboardCupSorter _championsLeagueLeaderboardCupSorter;

		// Token: 0x0400365F RID: 13919
		[SerializeField]
		private ChampionsLeagueLeaderboardEloHeaderController _leagueLeaderboardEloHeaderController;

		// Token: 0x04003660 RID: 13920
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003661 RID: 13921
		[SerializeField]
		private ChampionsLeagueLeaderboardInProgressViewState _championsLeagueLeaderboardInProgressViewState;

		// Token: 0x04003662 RID: 13922
		[SerializeField]
		private ChampionsLeagueLeaderboardClaimViewState _championsLeagueLeaderboardClaimViewState;

		// Token: 0x04003663 RID: 13923
		[SerializeField]
		private ChampionsLeagueLeaderboardHeroImageView _heroImageView;

		// Token: 0x04003664 RID: 13924
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003665 RID: 13925
		private ChampionsLeagueService _championsLeagueService;
	}
}
