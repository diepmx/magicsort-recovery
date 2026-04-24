using System;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards
{
	// Token: 0x020008A0 RID: 2208
	public class MagicStreakTournamentRewardsSwipeController : MonoBehaviour
	{
		// Token: 0x06004761 RID: 18273 RVA: 0x00017494 File Offset: 0x00015694
		public void Initialize()
		{
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x00017496 File Offset: 0x00015696
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x00017498 File Offset: 0x00015698
		[Button]
		public void MoveToTween(int index, float duration)
		{
		}

		// Token: 0x06004764 RID: 18276 RVA: 0x0001749A File Offset: 0x0001569A
		public void Dispose()
		{
		}

		// Token: 0x040028E9 RID: 10473
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040028EA RID: 10474
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040028EB RID: 10475
		[SerializeField]
		private MagicStreakTournamentRewardsViewAdapter _viewAdapter;

		// Token: 0x040028EC RID: 10476
		private Vector3 _userViewWorldPosition;
	}
}
