using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D4 RID: 1748
	public class SkyJumpView : MonoBehaviour
	{
		// Token: 0x060036C9 RID: 14025 RVA: 0x000123A7 File Offset: 0x000105A7
		public void Initialize()
		{
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000123A9 File Offset: 0x000105A9
		public Sequence InitializeForWin(List<SkyJumpLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000123AC File Offset: 0x000105AC
		public Sequence InitializeForStepIncrease(List<SkyJumpLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000123AF File Offset: 0x000105AF
		public Sequence InitializeForIdle(List<SkyJumpLeaderboardPlayerViewModel> currentViewModels, int currentStep)
		{
			return null;
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000123B2 File Offset: 0x000105B2
		public Sequence InitializeForLose(List<SkyJumpLeaderboardPlayerViewModel> previousViewModels, List<SkyJumpLeaderboardPlayerViewModel> currentViewModels, int previousStep)
		{
			return null;
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x000123B5 File Offset: 0x000105B5
		private void MarkCurrentStep(int currentStep)
		{
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x000123B7 File Offset: 0x000105B7
		[Button]
		public void MockInitialize(int mockCurrentStep)
		{
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000123B9 File Offset: 0x000105B9
		private void ToggleUserViews(bool toggle)
		{
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x000123BB File Offset: 0x000105BB
		private void ToggleStepsForCurrentStepCount(int currentStepCount)
		{
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x000123BD File Offset: 0x000105BD
		private void SetInProgressDisplay()
		{
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000123BF File Offset: 0x000105BF
		private void SetFailedDisplay()
		{
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000123C1 File Offset: 0x000105C1
		[Button]
		public void MockAnim(int oldStep, int newStep)
		{
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000123C3 File Offset: 0x000105C3
		private void SetUserModels(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000123C5 File Offset: 0x000105C5
		private void SetUserViewPositions(int step)
		{
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x000123C7 File Offset: 0x000105C7
		private Sequence PlayStepAnimations(int oldStep, int newStep)
		{
			return null;
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x000299DC File Offset: 0x00027BDC
		private ValueTuple<Vector3, float> GetJumpParameters(int targetStep)
		{
			return default(ValueTuple<Vector3, float>);
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000299F4 File Offset: 0x00027BF4
		private Vector3 GetPositionInStep(int targetStep, int order)
		{
			return default(Vector3);
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x00029A0C File Offset: 0x00027C0C
		private Vector3 GetLocalPositionInStep(int targetStep, int order)
		{
			return default(Vector3);
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x000123CA File Offset: 0x000105CA
		private List<SkyJumpLeaderboardPlayerViewModel> MockCurrent()
		{
			return null;
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000123CD File Offset: 0x000105CD
		private List<SkyJumpLeaderboardPlayerViewModel> MockLastSeen()
		{
			return null;
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000123D0 File Offset: 0x000105D0
		private void MarkUserStepStatus(List<SkyJumpLeaderboardPlayerViewModel> current, List<SkyJumpLeaderboardPlayerViewModel> lastSeen)
		{
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000123D2 File Offset: 0x000105D2
		private void SetUserCountText(int stepCount)
		{
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000123D4 File Offset: 0x000105D4
		private void SetStepCountText(int stepCount)
		{
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x000123D6 File Offset: 0x000105D6
		private Tween PlayUserCountText(int stepCount)
		{
			return null;
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x000123D9 File Offset: 0x000105D9
		private Tween PlayStepCountText(int newStep)
		{
			return null;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000123DC File Offset: 0x000105DC
		private Tween ScaleText(Vector3 target, float duration, AnimationCurve curve, Transform textTransform)
		{
			return null;
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000123DF File Offset: 0x000105DF
		private Sequence UserCountTextSequence(int currentStep)
		{
			return null;
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x000123E2 File Offset: 0x000105E2
		private Sequence StepCountTextSequence(int currentStep)
		{
			return null;
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x000123E5 File Offset: 0x000105E5
		private void PlayTextParticle(Vector3 position)
		{
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x000123E7 File Offset: 0x000105E7
		private void PlayStepTextHitParticle(Vector3 position)
		{
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000123E9 File Offset: 0x000105E9
		private void PlayCongratsParticles()
		{
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000123EB File Offset: 0x000105EB
		private void SetInfoText(string text)
		{
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000123ED File Offset: 0x000105ED
		private void DisableFallingStepToolbarButton(int step)
		{
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x000123EF File Offset: 0x000105EF
		public void Dispose()
		{
		}

		// Token: 0x04001EBE RID: 7870
		[SerializeField]
		private SkyJumpAnimationConfig _animationConfig;

		// Token: 0x04001EBF RID: 7871
		[SerializeField]
		private GameObject _inProgressContainer;

		// Token: 0x04001EC0 RID: 7872
		[SerializeField]
		private GameObject _failedContainer;

		// Token: 0x04001EC1 RID: 7873
		[SerializeField]
		private List<SkyJumpUserView> _userViews;

		// Token: 0x04001EC2 RID: 7874
		[SerializeField]
		private List<Transform> _stepAnchorPoints;

		// Token: 0x04001EC3 RID: 7875
		[SerializeField]
		private List<SkyJumpStepView> _stepViews;

		// Token: 0x04001EC4 RID: 7876
		[SerializeField]
		private TextMeshPro _userCountText;

		// Token: 0x04001EC5 RID: 7877
		[SerializeField]
		private TextMeshPro _stepCountText;

		// Token: 0x04001EC6 RID: 7878
		[SerializeField]
		private ParticleSystem _textHitParticle;

		// Token: 0x04001EC7 RID: 7879
		[SerializeField]
		private ParticleSystem _stepTextHitParticle;

		// Token: 0x04001EC8 RID: 7880
		[SerializeField]
		private ParticleSystem _winCongratsParticle;

		// Token: 0x04001EC9 RID: 7881
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04001ECA RID: 7882
		private Sequence _stepAnimationSequence;

		// Token: 0x04001ECB RID: 7883
		private SkyJumpService _skyJumpService;

		// Token: 0x04001ECC RID: 7884
		private bool _didUserFall;

		// Token: 0x04001ECD RID: 7885
		private bool _didUserWinEvent;
	}
}
