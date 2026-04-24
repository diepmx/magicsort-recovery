using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200069E RID: 1694
	public class SkyJumpWithStageView : MonoBehaviour
	{
		// Token: 0x060033F1 RID: 13297 RVA: 0x0001134C File Offset: 0x0000F54C
		public void Initialize()
		{
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x0001134E File Offset: 0x0000F54E
		public Sequence InitializeForWin(List<SkyJumpWithStageLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpWithStageLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x00011351 File Offset: 0x0000F551
		public Sequence InitializeForStepIncrease(List<SkyJumpWithStageLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpWithStageLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x00011354 File Offset: 0x0000F554
		public Sequence InitializeForIdle(List<SkyJumpWithStageLeaderboardPlayerViewModel> currentViewModels, int currentStep)
		{
			return null;
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00011357 File Offset: 0x0000F557
		public Sequence InitializeForLose(List<SkyJumpWithStageLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpWithStageLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x0001135A File Offset: 0x0000F55A
		private void MarkCurrentStep(int currentStep)
		{
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x0001135C File Offset: 0x0000F55C
		[Button]
		public void MockInitialize(int mockCurrentStep)
		{
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x0001135E File Offset: 0x0000F55E
		private void ToggleUserViews(bool toggle)
		{
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x00011360 File Offset: 0x0000F560
		private void ToggleStepsForCurrentStepCount(int currentStepCount)
		{
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x00011362 File Offset: 0x0000F562
		private void SetInProgressDisplay()
		{
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00011364 File Offset: 0x0000F564
		private void SetFailedDisplay()
		{
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00011366 File Offset: 0x0000F566
		[Button]
		public void MockAnim(int oldStep, int newStep)
		{
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x00011368 File Offset: 0x0000F568
		private void SetUserModels(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x0001136A File Offset: 0x0000F56A
		private void SetUserViewPositions(int step)
		{
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x0001136C File Offset: 0x0000F56C
		private Sequence PlayStepAnimations(int oldStep, int newStep)
		{
			return null;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x000298BC File Offset: 0x00027ABC
		private ValueTuple<Vector3, float> GetJumpParameters(int targetStep)
		{
			return default(ValueTuple<Vector3, float>);
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x000298D4 File Offset: 0x00027AD4
		private Vector3 GetPositionInStep(int targetStep, int order)
		{
			return default(Vector3);
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x000298EC File Offset: 0x00027AEC
		private Vector3 GetLocalPositionInStep(int targetStep, int order)
		{
			return default(Vector3);
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x0001136F File Offset: 0x0000F56F
		private List<SkyJumpWithStageLeaderboardPlayerViewModel> MockCurrent()
		{
			return null;
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x00011372 File Offset: 0x0000F572
		private List<SkyJumpWithStageLeaderboardPlayerViewModel> MockLastSeen()
		{
			return null;
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x00011375 File Offset: 0x0000F575
		private void MarkUserStepStatus(List<SkyJumpWithStageLeaderboardPlayerViewModel> current, List<SkyJumpWithStageLeaderboardPlayerViewModel> lastSeen)
		{
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x00011377 File Offset: 0x0000F577
		private void SetUserCountText(int stepCount)
		{
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x00011379 File Offset: 0x0000F579
		private void SetStepCountText(int stepCount)
		{
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x0001137B File Offset: 0x0000F57B
		private Tween PlayUserCountText(int stepCount)
		{
			return null;
		}

		// Token: 0x06003409 RID: 13321 RVA: 0x0001137E File Offset: 0x0000F57E
		private Tween PlayStepCountText(int newStep)
		{
			return null;
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x00011381 File Offset: 0x0000F581
		private Tween ScaleText(Vector3 target, float duration, AnimationCurve curve, Transform textTransform)
		{
			return null;
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x00011384 File Offset: 0x0000F584
		private Sequence UserCountTextSequence(int currentStep)
		{
			return null;
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x00011387 File Offset: 0x0000F587
		private Sequence StepCountTextSequence(int currentStep)
		{
			return null;
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x0001138A File Offset: 0x0000F58A
		private void PlayTextParticle(Vector3 position)
		{
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x0001138C File Offset: 0x0000F58C
		private void PlayStepTextHitParticle(Vector3 position)
		{
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x0001138E File Offset: 0x0000F58E
		private void PlayCongratsParticles()
		{
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x00011390 File Offset: 0x0000F590
		private void DisableFallingStepToolbarButton(int step)
		{
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x00011392 File Offset: 0x0000F592
		public void Dispose()
		{
		}

		// Token: 0x04001D4D RID: 7501
		[SerializeField]
		private SkyJumpWithStageAnimationConfig _animationConfig;

		// Token: 0x04001D4E RID: 7502
		[SerializeField]
		private GameObject _inProgressContainer;

		// Token: 0x04001D4F RID: 7503
		[SerializeField]
		private GameObject _failedContainer;

		// Token: 0x04001D50 RID: 7504
		[SerializeField]
		private List<SkyJumpWithStageStepViewContainer> _stepViewContainers;

		// Token: 0x04001D51 RID: 7505
		[SerializeField]
		private TextMeshPro _userCountText;

		// Token: 0x04001D52 RID: 7506
		[SerializeField]
		private TextMeshPro _stepCountText;

		// Token: 0x04001D53 RID: 7507
		[SerializeField]
		private ParticleSystem _textHitParticle;

		// Token: 0x04001D54 RID: 7508
		[SerializeField]
		private ParticleSystem _stepTextHitParticle;

		// Token: 0x04001D55 RID: 7509
		[SerializeField]
		private ParticleSystem _winCongratsParticle;

		// Token: 0x04001D56 RID: 7510
		[SerializeField]
		private TextMeshPro _stageText;

		// Token: 0x04001D57 RID: 7511
		private Sequence _stepAnimationSequence;

		// Token: 0x04001D58 RID: 7512
		private SkyJumpWithStageService _SkyJumpWithStageService;

		// Token: 0x04001D59 RID: 7513
		private bool _didUserFall;

		// Token: 0x04001D5A RID: 7514
		private bool _didUserWinEvent;

		// Token: 0x04001D5B RID: 7515
		private int currentStage;

		// Token: 0x04001D5C RID: 7516
		private List<SkyJumpWithStageUserView> _userViews;

		// Token: 0x04001D5D RID: 7517
		private List<Transform> _stepAnchorPoints;

		// Token: 0x04001D5E RID: 7518
		private List<SkyJumpWithStageStepView> _stepViews;

		// Token: 0x04001D5F RID: 7519
		private int _stageStepCount;

		// Token: 0x04001D60 RID: 7520
		private const string stage_text_localization_term = "SkyJumpWithStageJoinPopupStage";
	}
}
