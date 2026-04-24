using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008B1 RID: 2225
	public class MagicStreakTournamentLeaderboardSwipeController : MonoBehaviour
	{
		// Token: 0x06004823 RID: 18467 RVA: 0x0001788B File Offset: 0x00015A8B
		public void Initialize(int initialScrollIndex)
		{
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x0001788D File Offset: 0x00015A8D
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x0001788F File Offset: 0x00015A8F
		[Button]
		public void MoveToTween(int index, float duration)
		{
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x00017891 File Offset: 0x00015A91
		[Button]
		public void SetUserToIndex(int index)
		{
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x00017893 File Offset: 0x00015A93
		[Button]
		public void SetRankAndHatCountForTesting(int lastRank, int lastHat)
		{
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x00017895 File Offset: 0x00015A95
		[Button]
		public void SetCurrentRank(int rank)
		{
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x00017897 File Offset: 0x00015A97
		[Button]
		public void StartRankUpAnimationCall(int newRankNumber, int previousRankNumber, int oldHatCount, int newHatCount)
		{
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x00017899 File Offset: 0x00015A99
		[Button]
		private void PlayUserRankIncreaseAnim(int newRankNumber, float scrollDuration, int oldHatCount, int newHatCount, Vector3 targetCenterPosition)
		{
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x0001789B File Offset: 0x00015A9B
		private Tween ExtractUserViewTween(MagicStreakTournamentLeaderboardElement userView, Vector3 targetCenterPosition)
		{
			return null;
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x0001789E File Offset: 0x00015A9E
		private Tween PlugUserViewTween(MagicStreakTournamentLeaderboardElement userView, int newRankIndex)
		{
			return null;
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x000178A1 File Offset: 0x00015AA1
		private void MoveBelowElements(int clampedDelta, int newRankIndex, List<MagicStreakTournamentLeaderboardElement> belowViewElements)
		{
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x000178A3 File Offset: 0x00015AA3
		private void UpdateScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x000178A5 File Offset: 0x00015AA5
		private void PlugUserView(int currentRankIndex, int newRankIndex, int rankDelta, MagicStreakTournamentLeaderboardElement userView)
		{
		}

		// Token: 0x06004830 RID: 18480 RVA: 0x000178A7 File Offset: 0x00015AA7
		private void StoreInitialLocalPositionsOfScrollElements()
		{
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x000178A9 File Offset: 0x00015AA9
		private void RecalculateBoundsCenterOfElements()
		{
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x000178AB File Offset: 0x00015AAB
		private void UpdateAllScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x000178AD File Offset: 0x00015AAD
		private float CalculateScrollDuration(int rankDelta)
		{
			return 0f;
		}

		// Token: 0x06004834 RID: 18484 RVA: 0x000178B4 File Offset: 0x00015AB4
		private void ExtractUserView(MagicStreakTournamentLeaderboardElement userView)
		{
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x000178B6 File Offset: 0x00015AB6
		private void RemoveInsertUserViewModelAt(int currentRankIndex, int newRankIndex)
		{
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x000178B8 File Offset: 0x00015AB8
		private void PlugUserViewToIndex(MagicStreakTournamentLeaderboardElement userView, int newRankIndex)
		{
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x000178BA File Offset: 0x00015ABA
		public void Dispose()
		{
		}

		// Token: 0x04002964 RID: 10596
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002965 RID: 10597
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002966 RID: 10598
		[SerializeField]
		private MagicStreakTournamentLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04002967 RID: 10599
		[SerializeField]
		private MagicStreakTournamentLeaderBoardRankUpAnimationConfig _animationConfig;

		// Token: 0x04002968 RID: 10600
		private float _boundLimitsY;

		// Token: 0x04002969 RID: 10601
		private Vector3 _userViewWorldPosition;

		// Token: 0x0400296A RID: 10602
		private Vector3 _boxColliderCenterPosition;

		// Token: 0x0400296B RID: 10603
		private readonly List<Vector3> initialLocalPositions;
	}
}
