using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Home.MiniGame.Scripts.UI.Tooltip;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000852 RID: 2130
	public class MiniGameProgressBarView : MonoBehaviour
	{
		// Token: 0x060044C6 RID: 17606 RVA: 0x00016A34 File Offset: 0x00014C34
		public void Initialize(MiniGameViewModel viewModel)
		{
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x00016A36 File Offset: 0x00014C36
		private void InitializeRewardViews()
		{
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x00016A38 File Offset: 0x00014C38
		private void InitializeProgressBar()
		{
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x00016A3A File Offset: 0x00014C3A
		private float GetFillAmountByStage(int stageIndex)
		{
			return 0f;
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x00016A41 File Offset: 0x00014C41
		private Tween UpdateFillAmount(float progressRatio, float duration = 0f)
		{
			return null;
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x00016A44 File Offset: 0x00014C44
		private void UpdateStageText(int stageIndex)
		{
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x00016A46 File Offset: 0x00014C46
		public void UpdateViewModel(MiniGameViewModel viewModel)
		{
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x00016A48 File Offset: 0x00014C48
		public Tween PlayStageProgressAnimation(int completedStageIndex)
		{
			return null;
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x00016A4B File Offset: 0x00014C4B
		public Transform GetStageCompletedTarget(int completedStageIndex)
		{
			return null;
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x00016A4E File Offset: 0x00014C4E
		public void Dispose()
		{
		}

		// Token: 0x04002748 RID: 10056
		[SerializeField]
		private List<MiniGameProgressBarRewardView> _rewardsViews;

		// Token: 0x04002749 RID: 10057
		[SerializeField]
		private Transform _progressParent;

		// Token: 0x0400274A RID: 10058
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x0400274B RID: 10059
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x0400274C RID: 10060
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x0400274D RID: 10061
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x0400274E RID: 10062
		[SerializeField]
		private TextMeshPro _currentStageText;

		// Token: 0x0400274F RID: 10063
		[SerializeField]
		private MiniGameProgressBarTooltipView _tooltipView;

		// Token: 0x04002750 RID: 10064
		private MiniGameViewModel _viewModel;

		// Token: 0x04002751 RID: 10065
		private Sequence _progressSequence;

		// Token: 0x04002752 RID: 10066
		private float _fullDistance;
	}
}
