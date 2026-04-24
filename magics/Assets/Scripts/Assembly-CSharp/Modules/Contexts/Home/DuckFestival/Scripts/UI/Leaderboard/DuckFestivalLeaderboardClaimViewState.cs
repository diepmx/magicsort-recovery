using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A3C RID: 2620
	public class DuckFestivalLeaderboardClaimViewState : MonoBehaviour
	{
		// Token: 0x060058D6 RID: 22742 RVA: 0x0001D198 File Offset: 0x0001B398
		private void Awake()
		{
		}

		// Token: 0x060058D7 RID: 22743 RVA: 0x0001D19A File Offset: 0x0001B39A
		private void OnDestroy()
		{
		}

		// Token: 0x060058D8 RID: 22744 RVA: 0x0001D19C File Offset: 0x0001B39C
		public void Show()
		{
		}

		// Token: 0x060058D9 RID: 22745 RVA: 0x0001D19E File Offset: 0x0001B39E
		public void Hide()
		{
		}

		// Token: 0x060058DA RID: 22746 RVA: 0x0001D1A0 File Offset: 0x0001B3A0
		private void OnCloseButtonDown()
		{
		}

		// Token: 0x060058DB RID: 22747 RVA: 0x0001D1A2 File Offset: 0x0001B3A2
		private void OnClaimButtonDown()
		{
		}

		// Token: 0x060058DC RID: 22748 RVA: 0x0001D1A4 File Offset: 0x0001B3A4
		private Task<bool> TryClaimEvent()
		{
			return null;
		}

		// Token: 0x060058DD RID: 22749 RVA: 0x0001D1A7 File Offset: 0x0001B3A7
		public void Dispose()
		{
		}

		// Token: 0x04003305 RID: 13061
		[SerializeField]
		private DuckFestivalLeaderboardElementPlacementController _placementController;

		// Token: 0x04003306 RID: 13062
		[SerializeField]
		private TextMeshPro _rankValueText;

		// Token: 0x04003307 RID: 13063
		[SerializeField]
		private DuckFestivalLeaderboardElementRewardView _elementRewardView;

		// Token: 0x04003308 RID: 13064
		[SerializeField]
		private Button _claimButton;

		// Token: 0x04003309 RID: 13065
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400330A RID: 13066
		[SerializeField]
		private Transform _parent;

		// Token: 0x0400330B RID: 13067
		[SerializeField]
		private GameObject _noRewardsObject;

		// Token: 0x0400330C RID: 13068
		[SerializeField]
		private TextMeshPro _continueText;

		// Token: 0x0400330D RID: 13069
		[SerializeField]
		private TextMeshPro _claimText;

		// Token: 0x0400330E RID: 13070
		private RewardModel _rewardModel;

		// Token: 0x0400330F RID: 13071
		private DuckFestivalFinishEventParameters _parameterCache;
	}
}
