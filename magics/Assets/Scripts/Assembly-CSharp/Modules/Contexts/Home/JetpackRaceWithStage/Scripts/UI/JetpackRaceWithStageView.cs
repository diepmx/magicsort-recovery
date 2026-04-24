using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A3 RID: 2467
	public class JetpackRaceWithStageView : MonoBehaviour
	{
		// Token: 0x060052DD RID: 21213 RVA: 0x0001B065 File Offset: 0x00019265
		public void Initialize(List<JetpackRaceWithStageLeaderboardPlayerViewModel> viewModels, int currentStage, bool isResultView)
		{
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x0002A30C File Offset: 0x0002850C
		private Vector3 GetMedalPositionByStage(int stage, int rank)
		{
			return default(Vector3);
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x0002A324 File Offset: 0x00028524
		private Vector3 GetProfileViewStartPositionsByStageAndRank(int stage, int rank, bool resultView)
		{
			return default(Vector3);
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x0002A33C File Offset: 0x0002853C
		private Vector3 GetStartPositionsByStageAndRank(int stage, int rank, bool isResultView)
		{
			return default(Vector3);
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x0002A354 File Offset: 0x00028554
		private Vector3 GetEndPositionsByStageAndRank(int stage, int rank)
		{
			return default(Vector3);
		}

		// Token: 0x060052E2 RID: 21218 RVA: 0x0001B067 File Offset: 0x00019267
		private List<Transform> GetStartPositionsByStage(int stageIndex)
		{
			return null;
		}

		// Token: 0x060052E3 RID: 21219 RVA: 0x0001B06A File Offset: 0x0001926A
		public void SetStage(int stageIndex)
		{
		}

		// Token: 0x060052E4 RID: 21220 RVA: 0x0001B06C File Offset: 0x0001926C
		public void SetRewardModel(RewardModel rewardModel)
		{
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x0001B06E File Offset: 0x0001926E
		public void ShowMedalForFirstPlace(List<JetpackRaceWithStageLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x0001B070 File Offset: 0x00019270
		public Task PlayFirstShowEverAnimations()
		{
			return null;
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x0001B073 File Offset: 0x00019273
		public void PlayUnseenAnimations(List<JetpackRaceWithStageLeaderboardPlayerViewModel> newViewModels)
		{
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x0001B075 File Offset: 0x00019275
		[Button]
		public void PlayUserIncreaseAnimation(int score)
		{
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x0001B077 File Offset: 0x00019277
		[Button]
		public void PlayUserFailAnimation()
		{
		}

		// Token: 0x060052EA RID: 21226 RVA: 0x0001B079 File Offset: 0x00019279
		private void PlayUnseenAnimationsInternal(List<JetpackRaceWithStageLeaderboardPlayerViewModel> currentViewModels)
		{
		}

		// Token: 0x060052EB RID: 21227 RVA: 0x0001B07B File Offset: 0x0001927B
		private int FindHighestRankIndex(List<JetpackRaceWithStageLeaderboardPlayerViewModel> newViewModels)
		{
			return 0;
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x0001B07E File Offset: 0x0001927E
		private void PlayMedalBreak()
		{
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x0001B080 File Offset: 0x00019280
		private void PlayChestRewardBanner(bool isMe, int rankRow)
		{
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x0001B082 File Offset: 0x00019282
		public Task PlayChestClaimAnimation()
		{
			return null;
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x0001B085 File Offset: 0x00019285
		public void SetResultViewDisplay(List<JetpackRaceWithStageLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x0001B087 File Offset: 0x00019287
		public void SetInfoText(string text)
		{
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x0001B089 File Offset: 0x00019289
		public void Dispose()
		{
		}

		// Token: 0x04002FA4 RID: 12196
		[SerializeField]
		private List<JetpackRaceWithStageUserView> _userViews;

		// Token: 0x04002FA5 RID: 12197
		[SerializeField]
		private List<JetpackRaceWithStageProfileView> _profileViews;

		// Token: 0x04002FA6 RID: 12198
		[SerializeField]
		private GameObject _userChestBanner;

		// Token: 0x04002FA7 RID: 12199
		[SerializeField]
		private GameObject _opponentChestBanner;

		// Token: 0x04002FA8 RID: 12200
		[SerializeField]
		private List<Transform> _startPositionsStage1;

		// Token: 0x04002FA9 RID: 12201
		[SerializeField]
		private List<Transform> _startPositionsStage2;

		// Token: 0x04002FAA RID: 12202
		[SerializeField]
		private List<Transform> _startPositionsStage3;

		// Token: 0x04002FAB RID: 12203
		[SerializeField]
		private Transform _medalPositionYRefTransform;

		// Token: 0x04002FAC RID: 12204
		[SerializeField]
		private Transform _userStartPositionYRefTransform;

		// Token: 0x04002FAD RID: 12205
		[SerializeField]
		private Transform _profileViewYRefTransform;

		// Token: 0x04002FAE RID: 12206
		[SerializeField]
		private Transform _userEndPositionYRefTransform;

		// Token: 0x04002FAF RID: 12207
		[SerializeField]
		private JetpackRaceWithStageAnimationConfig _animationConfig;

		// Token: 0x04002FB0 RID: 12208
		[SerializeField]
		private ParticleSystem _userChestClaimParticle;

		// Token: 0x04002FB1 RID: 12209
		[SerializeField]
		private ParticleSystem _medalBreakParticle;

		// Token: 0x04002FB2 RID: 12210
		[SerializeField]
		private GameObject _firstRankMedal;

		// Token: 0x04002FB3 RID: 12211
		[SerializeField]
		private List<ToolbarButton> _toolbarButtons;

		// Token: 0x04002FB4 RID: 12212
		[SerializeField]
		private TextMeshPro _titleInfoText;

		// Token: 0x04002FB5 RID: 12213
		[SerializeField]
		private TextMeshPro _stageText;

		// Token: 0x04002FB6 RID: 12214
		[SerializeField]
		private List<GameObject> _stages;

		// Token: 0x04002FB7 RID: 12215
		[SerializeField]
		private List<SpriteRenderer> _chestSprites;

		// Token: 0x04002FB8 RID: 12216
		private List<JetpackRaceWithStageLeaderboardPlayerViewModel> _initialViewModels;

		// Token: 0x04002FB9 RID: 12217
		private Tween _userChestClaimTween;

		// Token: 0x04002FBA RID: 12218
		private Tween _medalBreakTween;

		// Token: 0x04002FBB RID: 12219
		private Tween _chestBannerTween;

		// Token: 0x04002FBC RID: 12220
		private int _currentStage;

		// Token: 0x04002FBD RID: 12221
		private bool _isResultView;
	}
}
