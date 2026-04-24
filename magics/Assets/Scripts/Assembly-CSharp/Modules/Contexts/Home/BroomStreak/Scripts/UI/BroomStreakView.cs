using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B18 RID: 2840
	public class BroomStreakView : MonoBehaviour
	{
		// Token: 0x060061C7 RID: 25031 RVA: 0x0001FEE5 File Offset: 0x0001E0E5
		public void Initialize(List<BroomStreakStepViewModel> lastSeenViewModels, int lastSeenStep, bool resultsView = false, bool fallDownView = false)
		{
		}

		// Token: 0x060061C8 RID: 25032 RVA: 0x0001FEE7 File Offset: 0x0001E0E7
		public void PlayUnseenStepAnimations(int currentStep, bool resultsView = false)
		{
		}

		// Token: 0x060061C9 RID: 25033 RVA: 0x0001FEE9 File Offset: 0x0001E0E9
		public void SetBroomStreakActionState(BroomStreakActionState actionState)
		{
		}

		// Token: 0x060061CA RID: 25034 RVA: 0x0001FEEB File Offset: 0x0001E0EB
		private void SetProgressBarPivotForCurrentStep()
		{
		}

		// Token: 0x060061CB RID: 25035 RVA: 0x0001FEED File Offset: 0x0001E0ED
		private void SetProgressBarPivotForLastSeenStep()
		{
		}

		// Token: 0x060061CC RID: 25036 RVA: 0x0001FEEF File Offset: 0x0001E0EF
		private void InitializeScrollBar()
		{
		}

		// Token: 0x060061CD RID: 25037 RVA: 0x0001FEF1 File Offset: 0x0001E0F1
		private void InitializeViews(List<BroomStreakStepViewModel> viewModels, int step)
		{
		}

		// Token: 0x060061CE RID: 25038 RVA: 0x0001FEF3 File Offset: 0x0001E0F3
		private void GenerateViews(List<BroomStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x060061CF RID: 25039 RVA: 0x0001FEF5 File Offset: 0x0001E0F5
		private void CreateIntermediateStepView(BroomStreakStepViewModel viewModel, Vector3 previousMainStepPosition, Vector3 currentMainStepPosition)
		{
		}

		// Token: 0x060061D0 RID: 25040 RVA: 0x0001FEF7 File Offset: 0x0001E0F7
		private void UpdateStepPositions(ref Vector3 previousMainStepPosition, ref Vector3 currentMainStepPosition, int currentStaticMainStep)
		{
		}

		// Token: 0x060061D1 RID: 25041 RVA: 0x0002A8DC File Offset: 0x00028ADC
		private Vector3 CalculateUnitDistance(Vector3 previousPosition, Vector3 currentPosition, BroomStreakStepViewModel viewModel)
		{
			return default(Vector3);
		}

		// Token: 0x060061D2 RID: 25042 RVA: 0x0001FEF9 File Offset: 0x0001E0F9
		private void PrepareStepsForAnimation(int lastSeenStep)
		{
		}

		// Token: 0x060061D3 RID: 25043 RVA: 0x0001FEFB File Offset: 0x0001E0FB
		[Button]
		private void MainRaiseAnimation(int lastSeenStep, int currentStep, bool resultsView)
		{
		}

		// Token: 0x060061D4 RID: 25044 RVA: 0x0001FEFD File Offset: 0x0001E0FD
		[Button]
		public void FallToStep(int stepToFallFrom, int stepToFall)
		{
		}

		// Token: 0x060061D5 RID: 25045 RVA: 0x0001FEFF File Offset: 0x0001E0FF
		private Tween RevealCurrentStepRewards(int currentStep)
		{
			return null;
		}

		// Token: 0x060061D6 RID: 25046 RVA: 0x0001FF02 File Offset: 0x0001E102
		private void FillProgressBarStep(int step)
		{
		}

		// Token: 0x060061D7 RID: 25047 RVA: 0x0001FF04 File Offset: 0x0001E104
		private void ResetMainProgressBarStep()
		{
		}

		// Token: 0x060061D8 RID: 25048 RVA: 0x0001FF06 File Offset: 0x0001E106
		private Tween MainProgressFillTween(int currentStep, int targetStep)
		{
			return null;
		}

		// Token: 0x060061D9 RID: 25049 RVA: 0x0001FF09 File Offset: 0x0001E109
		private Tween ProgressFallTween(int currentStep, int targetStep, float duration)
		{
			return null;
		}

		// Token: 0x060061DA RID: 25050 RVA: 0x0001FF0C File Offset: 0x0001E10C
		private Tween IterateAllStepsAndLock(int lastSeenStep, int stepToFall, float duration)
		{
			return null;
		}

		// Token: 0x060061DB RID: 25051 RVA: 0x0001FF0F File Offset: 0x0001E10F
		private Tween IterateAllStepsAndUnlock(int lastSeenStep, int currentStep)
		{
			return null;
		}

		// Token: 0x060061DC RID: 25052 RVA: 0x0001FF12 File Offset: 0x0001E112
		[Button]
		public Task PlayFirstShowEverAnimations()
		{
			return null;
		}

		// Token: 0x060061DD RID: 25053 RVA: 0x0001FF15 File Offset: 0x0001E115
		[Button]
		public void OpenTopChestToolbar(int index)
		{
		}

		// Token: 0x060061DE RID: 25054 RVA: 0x0001FF17 File Offset: 0x0001E117
		private float CalculateFillValueY(int step)
		{
			return 0f;
		}

		// Token: 0x060061DF RID: 25055 RVA: 0x0002A8F4 File Offset: 0x00028AF4
		private BroomStreakCatState BroomStreakActionStateToCatAnim(BroomStreakActionState actionState)
		{
			return BroomStreakCatState.Idle;
		}

		// Token: 0x060061E0 RID: 25056 RVA: 0x0001FF1E File Offset: 0x0001E11E
		public float GetNextCheckPointIntervalMiddlePosition(int step)
		{
			return 0f;
		}

		// Token: 0x060061E1 RID: 25057 RVA: 0x0001FF25 File Offset: 0x0001E125
		public void Dispose()
		{
		}

		// Token: 0x0400387A RID: 14458
		[SerializeField]
		private List<BroomStreakMainStepView> _staticMainSteps;

		// Token: 0x0400387B RID: 14459
		[SerializeField]
		private BroomStreakIntermediateStepView _broomStreakIntermediateStepViewPrefab;

		// Token: 0x0400387C RID: 14460
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x0400387D RID: 14461
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x0400387E RID: 14462
		[SerializeField]
		private BroomStreakCatView _catView;

		// Token: 0x0400387F RID: 14463
		[SerializeField]
		private BroomStreakProgressBar _mainProgressBar;

		// Token: 0x04003880 RID: 14464
		[SerializeField]
		private BroomStreakAnimationsConfig _config;

		// Token: 0x04003881 RID: 14465
		[SerializeField]
		private ParticleSystem _riseParticle;

		// Token: 0x04003882 RID: 14466
		private BroomStreakActionState _broomStreakActionState;

		// Token: 0x04003883 RID: 14467
		private List<IBroomStreakStepView> _allSteps;

		// Token: 0x04003884 RID: 14468
		private int _lastSeenStep;

		// Token: 0x04003885 RID: 14469
		private Sequence _riseSequence;

		// Token: 0x04003886 RID: 14470
		private Sequence _fallSequence;

		// Token: 0x04003887 RID: 14471
		private bool _isFalling;
	}
}
