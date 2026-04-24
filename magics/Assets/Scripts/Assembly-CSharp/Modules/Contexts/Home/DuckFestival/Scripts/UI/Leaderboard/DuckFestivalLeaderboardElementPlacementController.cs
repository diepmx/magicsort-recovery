using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A3D RID: 2621
	public class DuckFestivalLeaderboardElementPlacementController : MonoBehaviour
	{
		// Token: 0x060058DF RID: 22751 RVA: 0x0001D1B1 File Offset: 0x0001B3B1
		public void Initialize(int currentRank)
		{
		}

		// Token: 0x060058E0 RID: 22752 RVA: 0x0001D1B3 File Offset: 0x0001B3B3
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x060058E1 RID: 22753 RVA: 0x0001D1B5 File Offset: 0x0001B3B5
		[Button]
		public void MoveToTween(int index, float duration)
		{
		}

		// Token: 0x060058E2 RID: 22754 RVA: 0x0001D1B7 File Offset: 0x0001B3B7
		[Button]
		public void SetUserToIndex(int index)
		{
		}

		// Token: 0x060058E3 RID: 22755 RVA: 0x0001D1B9 File Offset: 0x0001B3B9
		public void SetUserToRank(int rank)
		{
		}

		// Token: 0x060058E4 RID: 22756 RVA: 0x0001D1BB File Offset: 0x0001B3BB
		[Button]
		public void StartRankUpAnimationCall(int newRankNumber, int previousRankNumber, int oldHatCount, int newHatCount)
		{
		}

		// Token: 0x060058E5 RID: 22757 RVA: 0x0001D1BD File Offset: 0x0001B3BD
		[Button]
		private void PlayUserRankIncreaseAnim(int previousRankIndex, int newRankIndex, int newRankNumber, float scrollDuration, int oldHatCount, int newHatCount, Vector3 targetCenterPosition)
		{
		}

		// Token: 0x060058E6 RID: 22758 RVA: 0x0001D1BF File Offset: 0x0001B3BF
		private Tween ExtractUserViewTween(DuckFestivalLeaderboardElementView userView, Vector3 targetCenterPosition)
		{
			return null;
		}

		// Token: 0x060058E7 RID: 22759 RVA: 0x0001D1C2 File Offset: 0x0001B3C2
		private Tween PlugUserViewTween(DuckFestivalLeaderboardElementView userView, int newRankIndex)
		{
			return null;
		}

		// Token: 0x060058E8 RID: 22760 RVA: 0x0001D1C5 File Offset: 0x0001B3C5
		private void MoveBelowElements(int clampedDelta, int newRankIndex, List<DuckFestivalLeaderboardElementView> belowViewElements)
		{
		}

		// Token: 0x060058E9 RID: 22761 RVA: 0x0001D1C7 File Offset: 0x0001B3C7
		private void UpdateScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x060058EA RID: 22762 RVA: 0x0001D1C9 File Offset: 0x0001B3C9
		private void PlugUserView(int currentRankIndex, int newRankIndex, int rankDelta, DuckFestivalLeaderboardElementView userView)
		{
		}

		// Token: 0x060058EB RID: 22763 RVA: 0x0001D1CB File Offset: 0x0001B3CB
		private void StoreInitialLocalPositionsOfScrollElements()
		{
		}

		// Token: 0x060058EC RID: 22764 RVA: 0x0001D1CD File Offset: 0x0001B3CD
		private void RecalculateBoundsCenterOfElements()
		{
		}

		// Token: 0x060058ED RID: 22765 RVA: 0x0001D1CF File Offset: 0x0001B3CF
		private void UpdateAllScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x060058EE RID: 22766 RVA: 0x0001D1D1 File Offset: 0x0001B3D1
		private float CalculateScrollDuration(int rankDelta)
		{
			return 0f;
		}

		// Token: 0x060058EF RID: 22767 RVA: 0x0001D1D8 File Offset: 0x0001B3D8
		private void ExtractUserView(DuckFestivalLeaderboardElementView userView)
		{
		}

		// Token: 0x060058F0 RID: 22768 RVA: 0x0001D1DA File Offset: 0x0001B3DA
		private void RemoveInsertUserViewModelAt(int currentRankIndex, int newRankIndex)
		{
		}

		// Token: 0x060058F1 RID: 22769 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		private void PlugUserViewToIndex(DuckFestivalLeaderboardElementView userView, int newRankIndex)
		{
		}

		// Token: 0x060058F2 RID: 22770 RVA: 0x0001D1DE File Offset: 0x0001B3DE
		public void Dispose()
		{
		}

		// Token: 0x04003310 RID: 13072
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04003311 RID: 13073
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04003312 RID: 13074
		[SerializeField]
		private DuckFestivalLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04003313 RID: 13075
		[SerializeField]
		private MagicStreakTournamentLeaderBoardRankUpAnimationConfig _animationConfig;

		// Token: 0x04003314 RID: 13076
		private float _boundLimitsY;

		// Token: 0x04003315 RID: 13077
		private Vector3 _userViewWorldPosition;

		// Token: 0x04003316 RID: 13078
		private Vector3 _boxColliderCenterPosition;

		// Token: 0x04003317 RID: 13079
		private readonly List<Vector3> _initialLocalPositions;
	}
}
