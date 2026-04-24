using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F2 RID: 2290
	[CreateAssetMenu(fileName = "MagicPassAnimationConfig", menuName = "Configs/MagicPassAnimationConfig")]
	public class MagicPassAnimationConfig : ScriptableObject
	{
		// Token: 0x04002B7F RID: 11135
		[Header("Initial Animation")]
		public float InitialMoveDelay;

		// Token: 0x04002B80 RID: 11136
		public float InitialMoveDuration;

		// Token: 0x04002B81 RID: 11137
		public float InitialMoveEndDelay;

		// Token: 0x04002B82 RID: 11138
		public float InitialStepOffset;

		// Token: 0x04002B83 RID: 11139
		public float InitialMoveSoundDelay;

		// Token: 0x04002B84 RID: 11140
		[Header("Horizontal Scroll Animation")]
		public float ProgressBarStepFillInitialDelay;

		// Token: 0x04002B85 RID: 11141
		public float ProgressBarStepFillDuration;

		// Token: 0x04002B86 RID: 11142
		public float ProgressBarStepFillIconPuchScale;

		// Token: 0x04002B87 RID: 11143
		public float ProgressBarStepFillIconPuchDuration;

		// Token: 0x04002B88 RID: 11144
		public float LockHitAnimationDuration;

		// Token: 0x04002B89 RID: 11145
		public Ease LockHitAnimationEase;

		// Token: 0x04002B8A RID: 11146
		public float VaultHitParticleDelay;

		// Token: 0x04002B8B RID: 11147
		[Header("Vertical Scroll Animation")]
		public float VerticalScrollBarMoveDurationPerStep;

		// Token: 0x04002B8C RID: 11148
		public float VerticalScrollBarSingleStepMoveDuration;

		// Token: 0x04002B8D RID: 11149
		public float VerticalScrollBarFillOffset;

		// Token: 0x04002B8E RID: 11150
		public float VerticalScrollBarVaultMoveDuration;

		// Token: 0x04002B8F RID: 11151
		public float StepSeparatorUnlockDuration;

		// Token: 0x04002B90 RID: 11152
		public float StepSeparatorYOffset;

		// Token: 0x04002B91 RID: 11153
		public float StepSeparatorVaultYOffset;

		// Token: 0x04002B92 RID: 11154
		public float StepSeparatorInitialYOffset;

		// Token: 0x04002B93 RID: 11155
		public float StepSeparatorLockOffsetDuration;

		// Token: 0x04002B94 RID: 11156
		public float StepSeparatorClaimButtonsScaleDuration;

		// Token: 0x04002B95 RID: 11157
		public float StepSeparatorClaimButtonsScaleDelay;

		// Token: 0x04002B96 RID: 11158
		public float StepSeparatorParticleStopDelay;

		// Token: 0x04002B97 RID: 11159
		public float StepSeparatorVaultMoveDelay;

		// Token: 0x04002B98 RID: 11160
		public float StepIconChangeInitialDelay;

		// Token: 0x04002B99 RID: 11161
		public float StepIconChangeDelay;
	}
}
