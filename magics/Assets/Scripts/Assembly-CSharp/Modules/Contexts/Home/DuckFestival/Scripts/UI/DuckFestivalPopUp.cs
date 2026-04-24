using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A27 RID: 2599
	public class DuckFestivalPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060057F0 RID: 22512 RVA: 0x0001CBF9 File Offset: 0x0001ADF9
		private void Awake()
		{
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x0001CBFB File Offset: 0x0001ADFB
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x0001CBFD File Offset: 0x0001ADFD
		private Task UpdateProgressView(List<DuckFestivalProgressViewModel> progressModels)
		{
			return null;
		}

		// Token: 0x060057F3 RID: 22515 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060057F4 RID: 22516 RVA: 0x0001CC03 File Offset: 0x0001AE03
		private Task ProcessGaeRewardAnimations()
		{
			return null;
		}

		// Token: 0x060057F5 RID: 22517 RVA: 0x0001CC06 File Offset: 0x0001AE06
		private void InfoButtonOnOnSelectSuccessEvent()
		{
		}

		// Token: 0x060057F6 RID: 22518 RVA: 0x0001CC08 File Offset: 0x0001AE08
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060057F7 RID: 22519 RVA: 0x0001CC0B File Offset: 0x0001AE0B
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060057F8 RID: 22520 RVA: 0x0001CC0E File Offset: 0x0001AE0E
		private void OnDestroy()
		{
		}

		// Token: 0x04003249 RID: 12873
		[SerializeField]
		private Timer _timer;

		// Token: 0x0400324A RID: 12874
		[SerializeField]
		private DuckFestivalLeaderboardProgressViewState _progressViewState;

		// Token: 0x0400324B RID: 12875
		[SerializeField]
		private DuckFestivalLeaderboardClaimViewState _claimViewState;

		// Token: 0x0400324C RID: 12876
		[SerializeField]
		private DuckFestivalProgressView _duckFestivalProgressView;

		// Token: 0x0400324D RID: 12877
		[SerializeField]
		private DuckFestivalRewardsSwipeController _swipeController;

		// Token: 0x0400324E RID: 12878
		[SerializeField]
		private DuckFestivalRewardsListContainer _rewardsListContainer;

		// Token: 0x0400324F RID: 12879
		[SerializeField]
		private GameObject _inputBlocker;

		// Token: 0x04003250 RID: 12880
		[SerializeField]
		private Button _infoButton;

		// Token: 0x04003251 RID: 12881
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003252 RID: 12882
		private DuckFestivalService _duckFestivalService;

		// Token: 0x04003253 RID: 12883
		private DuckFestivalPopUpArguments _arguments;
	}
}
