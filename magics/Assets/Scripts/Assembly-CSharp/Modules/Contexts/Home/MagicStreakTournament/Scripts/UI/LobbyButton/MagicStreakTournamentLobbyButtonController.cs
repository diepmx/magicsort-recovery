using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.LobbyButton
{
	// Token: 0x020008A5 RID: 2213
	public class MagicStreakTournamentLobbyButtonController : MonoBehaviour
	{
		// Token: 0x060047B3 RID: 18355 RVA: 0x000176B8 File Offset: 0x000158B8
		private void Awake()
		{
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x000176BA File Offset: 0x000158BA
		private void OnDestroy()
		{
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x000176BC File Offset: 0x000158BC
		public void OnEnable()
		{
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x000176BE File Offset: 0x000158BE
		private void OnButtonClick()
		{
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x000176C0 File Offset: 0x000158C0
		public Tween PlayCollectableAnimation(int hatCount)
		{
			return null;
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x000176C3 File Offset: 0x000158C3
		[Button]
		public void TestRewardView()
		{
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x000176C5 File Offset: 0x000158C5
		public Task PlayRewardAnimationAsync(List<RewardModel> _rewards, float lastRewardPercentage, float finalRewardPercentage)
		{
			return null;
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x000176C8 File Offset: 0x000158C8
		private List<RewardModel> GetRandomRewards()
		{
			return null;
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x000176CB File Offset: 0x000158CB
		private void UpdateState()
		{
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x000176CD File Offset: 0x000158CD
		private void UpdateRank()
		{
		}

		// Token: 0x04002915 RID: 10517
		[SerializeField]
		private Button _button;

		// Token: 0x04002916 RID: 10518
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002917 RID: 10519
		[SerializeField]
		private MagicStreakTournamentHatCollectableView _streakHatCollectableView;

		// Token: 0x04002918 RID: 10520
		[SerializeField]
		private MagicStreakTournamentTimer _streakTournamentTimer;

		// Token: 0x04002919 RID: 10521
		[SerializeField]
		private MagicStreakTournamentLobbyButtonRewardView _rewardView;

		// Token: 0x0400291A RID: 10522
		[SerializeField]
		private GameObject _root;

		// Token: 0x0400291B RID: 10523
		private MagicStreakService _service;
	}
}
