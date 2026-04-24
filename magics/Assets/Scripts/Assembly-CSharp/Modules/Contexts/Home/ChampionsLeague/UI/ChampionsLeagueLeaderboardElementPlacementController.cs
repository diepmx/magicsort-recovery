using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB9 RID: 2745
	public class ChampionsLeagueLeaderboardElementPlacementController : MonoBehaviour
	{
		// Token: 0x06005D04 RID: 23812 RVA: 0x0001E4DA File Offset: 0x0001C6DA
		public void Initialize(int rank)
		{
		}

		// Token: 0x06005D05 RID: 23813 RVA: 0x0001E4DC File Offset: 0x0001C6DC
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x06005D06 RID: 23814 RVA: 0x0001E4DE File Offset: 0x0001C6DE
		[Button]
		public void MoveToTween(int index, float duration)
		{
		}

		// Token: 0x06005D07 RID: 23815 RVA: 0x0001E4E0 File Offset: 0x0001C6E0
		[Button]
		public void SetUserToIndex(int index)
		{
		}

		// Token: 0x06005D08 RID: 23816 RVA: 0x0001E4E2 File Offset: 0x0001C6E2
		public void SetUserToRank(int rank)
		{
		}

		// Token: 0x06005D09 RID: 23817 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
		[Button]
		public void StartRankUpAnimationCall(int newRankNumber, int previousRankNumber, int oldHatCount, int newHatCount)
		{
		}

		// Token: 0x06005D0A RID: 23818 RVA: 0x0001E4E6 File Offset: 0x0001C6E6
		[Button]
		private void PlayUserRankIncreaseAnim(int previousRankIndex, int newRankIndex, int newRankNumber, float scrollDuration, int oldHatCount, int newHatCount, Vector3 targetCenterPosition)
		{
		}

		// Token: 0x06005D0B RID: 23819 RVA: 0x0001E4E8 File Offset: 0x0001C6E8
		private Tween ExtractUserViewTween(ChampionsLeagueLeaderboardElementView userView, Vector3 targetCenterPosition)
		{
			return null;
		}

		// Token: 0x06005D0C RID: 23820 RVA: 0x0001E4EB File Offset: 0x0001C6EB
		private Tween PlugUserViewTween(ChampionsLeagueLeaderboardElementView userView, int newRankIndex)
		{
			return null;
		}

		// Token: 0x06005D0D RID: 23821 RVA: 0x0001E4EE File Offset: 0x0001C6EE
		private void MoveBelowElements(int clampedDelta, int newRankIndex, List<ChampionsLeagueLeaderboardElementView> belowViewElements)
		{
		}

		// Token: 0x06005D0E RID: 23822 RVA: 0x0001E4F0 File Offset: 0x0001C6F0
		private void UpdateScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x06005D0F RID: 23823 RVA: 0x0001E4F2 File Offset: 0x0001C6F2
		private void PlugUserView(int currentRankIndex, int newRankIndex, int rankDelta, ChampionsLeagueLeaderboardElementView userView)
		{
		}

		// Token: 0x06005D10 RID: 23824 RVA: 0x0001E4F4 File Offset: 0x0001C6F4
		private void StoreInitialLocalPositionsOfScrollElements()
		{
		}

		// Token: 0x06005D11 RID: 23825 RVA: 0x0001E4F6 File Offset: 0x0001C6F6
		private void RecalculateBoundsCenterOfElements()
		{
		}

		// Token: 0x06005D12 RID: 23826 RVA: 0x0001E4F8 File Offset: 0x0001C6F8
		private void UpdateAllScrollElements(int newRankIndex, int currentRankIndex, int rankDelta)
		{
		}

		// Token: 0x06005D13 RID: 23827 RVA: 0x0001E4FA File Offset: 0x0001C6FA
		private float CalculateScrollDuration(int rankDelta)
		{
			return 0f;
		}

		// Token: 0x06005D14 RID: 23828 RVA: 0x0001E501 File Offset: 0x0001C701
		private void ExtractUserView(ChampionsLeagueLeaderboardElementView userView)
		{
		}

		// Token: 0x06005D15 RID: 23829 RVA: 0x0001E503 File Offset: 0x0001C703
		private void RemoveInsertUserViewModelAt(int currentRankIndex, int newRankIndex)
		{
		}

		// Token: 0x06005D16 RID: 23830 RVA: 0x0001E505 File Offset: 0x0001C705
		private void PlugUserViewToIndex(ChampionsLeagueLeaderboardElementView userView, int newRankIndex)
		{
		}

		// Token: 0x06005D17 RID: 23831 RVA: 0x0001E507 File Offset: 0x0001C707
		public void Dispose()
		{
		}

		// Token: 0x04003625 RID: 13861
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04003626 RID: 13862
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04003627 RID: 13863
		[SerializeField]
		private ChampionsLeagueLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04003628 RID: 13864
		[SerializeField]
		private MagicStreakTournamentLeaderBoardRankUpAnimationConfig _animationConfig;

		// Token: 0x04003629 RID: 13865
		private float _boundLimitsY;

		// Token: 0x0400362A RID: 13866
		private Vector3 _userViewWorldPosition;

		// Token: 0x0400362B RID: 13867
		private Vector3 _boxColliderCenterPosition;

		// Token: 0x0400362C RID: 13868
		private readonly List<Vector3> initialLocalPositions;
	}
}
