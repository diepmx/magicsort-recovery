using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000509 RID: 1289
	public class TowerView : MonoBehaviour
	{
		// Token: 0x06002600 RID: 9728 RVA: 0x0000CD6C File Offset: 0x0000AF6C
		public void Initialize(List<TowerWinStreakStepViewModel> lastSeenViewModels, int lastSeenStep)
		{
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0000CD6E File Offset: 0x0000AF6E
		public void PlayUnseenStepAnimations(int currentStep)
		{
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0000CD70 File Offset: 0x0000AF70
		public void SetTowerActionState(TowerActionState actionState)
		{
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0000CD72 File Offset: 0x0000AF72
		private void SetProgressBarPivotForCurrentStep()
		{
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0000CD74 File Offset: 0x0000AF74
		private void SetProgressBarPivotForLastSeenStep()
		{
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0000CD76 File Offset: 0x0000AF76
		private void InitializeScrollBar()
		{
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0000CD78 File Offset: 0x0000AF78
		private void InitializeViews(List<TowerWinStreakStepViewModel> viewModels, int step)
		{
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x0000CD7A File Offset: 0x0000AF7A
		private void GenerateViews(List<TowerWinStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x0000CD7C File Offset: 0x0000AF7C
		private void CreateIntermediateStepView(TowerWinStreakStepViewModel viewModel, Vector3 previousMainStepPosition, Vector3 currentMainStepPosition)
		{
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x0000CD7E File Offset: 0x0000AF7E
		private void UpdateStepPositions(ref Vector3 previousMainStepPosition, ref Vector3 currentMainStepPosition, int currentStaticMainStep)
		{
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000292A4 File Offset: 0x000274A4
		private Vector3 CalculateUnitDistance(Vector3 previousPosition, Vector3 currentPosition, TowerWinStreakStepViewModel viewModel)
		{
			return default(Vector3);
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x0000CD80 File Offset: 0x0000AF80
		private void PrepareStepsForAnimation(int lastSeenStep)
		{
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x0000CD82 File Offset: 0x0000AF82
		[Button]
		private void MainRaiseAnimation(int lastSeenStep, int currentStep)
		{
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x0000CD84 File Offset: 0x0000AF84
		[Button]
		public void FallAnimation(int stepToFallFrom)
		{
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x0000CD86 File Offset: 0x0000AF86
		private Tween RevealCurrentStepRewards(int currentStep)
		{
			return null;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0000CD89 File Offset: 0x0000AF89
		private void FillProgressBarStep(int step)
		{
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x0000CD8B File Offset: 0x0000AF8B
		private void ResetMainProgressBarStep()
		{
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0000CD8D File Offset: 0x0000AF8D
		private Tween MainProgressFillTween(int currentStep, int targetStep)
		{
			return null;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0000CD90 File Offset: 0x0000AF90
		private Tween ProgressFallTween(int currentStep, int targetStep, float duration)
		{
			return null;
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x0000CD93 File Offset: 0x0000AF93
		private Tween IterateAllStepsAndLock(int lastSeenStep, float duration)
		{
			return null;
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x0000CD96 File Offset: 0x0000AF96
		private Tween IterateAllStepsAndUnlock(int lastSeenStep, int currentStep)
		{
			return null;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0000CD99 File Offset: 0x0000AF99
		[Button]
		public Task PlayFirstShowEverAnimations()
		{
			return null;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		[Button]
		public void OpenTopChestToolbar(int index)
		{
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x0000CD9E File Offset: 0x0000AF9E
		private float CalculateFillValueY(int step)
		{
			return 0f;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000292BC File Offset: 0x000274BC
		private CatState TowerActionStateToCatAnim(TowerActionState actionState)
		{
			return CatState.Idle;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x0000CDA5 File Offset: 0x0000AFA5
		public void Dispose()
		{
		}

		// Token: 0x04001456 RID: 5206
		[SerializeField]
		private List<TowerMainStepView> _staticMainSteps;

		// Token: 0x04001457 RID: 5207
		[SerializeField]
		private TowerIntermediateStepView _towerIntermediateStepViewPrefab;

		// Token: 0x04001458 RID: 5208
		[SerializeField]
		private SimpleScrollBar _scrollBar;

		// Token: 0x04001459 RID: 5209
		[SerializeField]
		private Transform _contentTransform;

		// Token: 0x0400145A RID: 5210
		[SerializeField]
		private TowerCatView _catView;

		// Token: 0x0400145B RID: 5211
		[SerializeField]
		private ProgressBar _mainProgressBar;

		// Token: 0x0400145C RID: 5212
		[SerializeField]
		private TowerAnimationsConfig _config;

		// Token: 0x0400145D RID: 5213
		[SerializeField]
		private ParticleSystem _riseParticle;

		// Token: 0x0400145E RID: 5214
		private TowerActionState _towerActionState;

		// Token: 0x0400145F RID: 5215
		private List<ITowerStepView> _allSteps;

		// Token: 0x04001460 RID: 5216
		private int _lastSeenStep;

		// Token: 0x04001461 RID: 5217
		private Sequence _riseSequence;

		// Token: 0x04001462 RID: 5218
		private Sequence _fallSequence;

		// Token: 0x04001463 RID: 5219
		private bool _isFalling;
	}
}
