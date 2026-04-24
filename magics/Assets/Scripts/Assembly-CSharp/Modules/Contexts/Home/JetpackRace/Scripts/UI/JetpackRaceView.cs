using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009D1 RID: 2513
	public class JetpackRaceView : MonoBehaviour
	{
		// Token: 0x06005509 RID: 21769 RVA: 0x0001BC7A File Offset: 0x00019E7A
		public void Initialize(List<JetpackRaceLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x0600550A RID: 21770 RVA: 0x0001BC7C File Offset: 0x00019E7C
		public void SetStage(int stageIndex)
		{
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x0001BC7E File Offset: 0x00019E7E
		public void SetRewardModel(RewardModel rewardModel)
		{
		}

		// Token: 0x0600550C RID: 21772 RVA: 0x0001BC80 File Offset: 0x00019E80
		public void ShowMedalForFirstPlace(List<JetpackRaceLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x0600550D RID: 21773 RVA: 0x0001BC82 File Offset: 0x00019E82
		public Task PlayFirstShowEverAnimations()
		{
			return null;
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x0001BC85 File Offset: 0x00019E85
		public void PlayUnseenAnimations(List<JetpackRaceLeaderboardPlayerViewModel> newViewModels)
		{
		}

		// Token: 0x0600550F RID: 21775 RVA: 0x0001BC87 File Offset: 0x00019E87
		[Button]
		public void PlayUserIncreaseAnimation(int score)
		{
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x0001BC89 File Offset: 0x00019E89
		[Button]
		public void PlayUserFailAnimation()
		{
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0001BC8B File Offset: 0x00019E8B
		private void PlayUnseenAnimationsInternal(List<JetpackRaceLeaderboardPlayerViewModel> currentViewModels)
		{
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x0001BC8D File Offset: 0x00019E8D
		private int FindHighestRankIndex(List<JetpackRaceLeaderboardPlayerViewModel> newViewModels)
		{
			return 0;
		}

		// Token: 0x06005513 RID: 21779 RVA: 0x0001BC90 File Offset: 0x00019E90
		private void PlayMedalBreak()
		{
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x0001BC92 File Offset: 0x00019E92
		private void PlayChestRewardBanner(bool isMe, int rankRow)
		{
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x0001BC94 File Offset: 0x00019E94
		public Task PlayChestClaimAnimation()
		{
			return null;
		}

		// Token: 0x06005516 RID: 21782 RVA: 0x0001BC97 File Offset: 0x00019E97
		public void SetResultViewDisplay(List<JetpackRaceLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x0001BC99 File Offset: 0x00019E99
		public void SetInProgressViewDisplay()
		{
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x0001BC9B File Offset: 0x00019E9B
		public void SetInfoText(string text)
		{
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x0001BC9D File Offset: 0x00019E9D
		public void Dispose()
		{
		}

		// Token: 0x040030CB RID: 12491
		[SerializeField]
		private List<JetpackRaceUserView> _userViews;

		// Token: 0x040030CC RID: 12492
		[SerializeField]
		private List<JetpackRaceProfileView> _profileViews;

		// Token: 0x040030CD RID: 12493
		[SerializeField]
		private GameObject _userChestBanner;

		// Token: 0x040030CE RID: 12494
		[SerializeField]
		private GameObject _opponentChestBanner;

		// Token: 0x040030CF RID: 12495
		[SerializeField]
		private List<Transform> _startPositions;

		// Token: 0x040030D0 RID: 12496
		[SerializeField]
		private List<Transform> _medalPositions;

		// Token: 0x040030D1 RID: 12497
		[SerializeField]
		private JetpackRaceAnimationConfig _animationConfig;

		// Token: 0x040030D2 RID: 12498
		[SerializeField]
		private ParticleSystem _userChestClaimParticle;

		// Token: 0x040030D3 RID: 12499
		[SerializeField]
		private ParticleSystem _medalBreakParticle;

		// Token: 0x040030D4 RID: 12500
		[SerializeField]
		private GameObject _firstRankMedal;

		// Token: 0x040030D5 RID: 12501
		[SerializeField]
		private List<ToolbarButton> _toolbarButtons;

		// Token: 0x040030D6 RID: 12502
		[SerializeField]
		private TextMeshPro _titleInfoText;

		// Token: 0x040030D7 RID: 12503
		[SerializeField]
		private TextMeshPro _stageText;

		// Token: 0x040030D8 RID: 12504
		[SerializeField]
		private List<GameObject> _stages;

		// Token: 0x040030D9 RID: 12505
		[SerializeField]
		private List<SpriteRenderer> _chestSprites;

		// Token: 0x040030DA RID: 12506
		private List<JetpackRaceLeaderboardPlayerViewModel> _initialViewModels;

		// Token: 0x040030DB RID: 12507
		private Tween _userChestClaimTween;

		// Token: 0x040030DC RID: 12508
		private Tween _medalBreakTween;

		// Token: 0x040030DD RID: 12509
		private Tween _chestBannerTween;
	}
}
