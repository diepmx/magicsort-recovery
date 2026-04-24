using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x02000838 RID: 2104
	[CreateAssetMenu(fileName = "MiniGameAnimationConfig", menuName = "Configs/MiniGameAnimationConfig")]
	public class MiniGameAnimationConfig : ScriptableObject
	{
		// Token: 0x04002673 RID: 9843
		[Header("Slot Collect")]
		public float ItemCollectMoveStartDelay;

		// Token: 0x04002674 RID: 9844
		public float ItemCollectCenterMoveDuration;

		// Token: 0x04002675 RID: 9845
		public AnimationCurve ItemCollectScaleCurve;

		// Token: 0x04002676 RID: 9846
		public Vector3 ItemCollectScale;

		// Token: 0x04002677 RID: 9847
		public float ItemRevealMoveOffset;

		// Token: 0x04002678 RID: 9848
		public float ItemCollectCenterWaitDuration;

		// Token: 0x04002679 RID: 9849
		public float ItemCollectCenterToSlotMoveDuration;

		// Token: 0x0400267A RID: 9850
		public float ItemCollectCenterToSlotMoveEndScaleMultiplier;

		// Token: 0x0400267B RID: 9851
		public float ItemCollectCenterToSlotMoveEndScaleDelay;

		// Token: 0x0400267C RID: 9852
		public float ItemCollectCenterToSlotMoveEndScaleDuration;

		// Token: 0x0400267D RID: 9853
		public AnimationCurve ItemCollectCenterToSlotMoveCurve;

		// Token: 0x0400267E RID: 9854
		public AnimationCurve ItemCollectCenterToSlotScaleCurve;

		// Token: 0x0400267F RID: 9855
		public Vector3 ItemContainerCollectPathOffset;

		// Token: 0x04002680 RID: 9856
		public int ItemCollectMoveSortingOrder;

		// Token: 0x04002681 RID: 9857
		public int ItemCollectMoveSortingOrderOnSlot;

		// Token: 0x04002682 RID: 9858
		public float ItemCollectFadeDuration;

		// Token: 0x04002683 RID: 9859
		[Header("JellFish")]
		public AnimationClip JellyFishMoveAnimationClip;

		// Token: 0x04002684 RID: 9860
		public float JellyFishActivationDelay;

		// Token: 0x04002685 RID: 9861
		public float JellyFishMoveDelay;

		// Token: 0x04002686 RID: 9862
		public float JellyFishMoveDurationPerCell;

		// Token: 0x04002687 RID: 9863
		public AnimationCurve JellyFishMoveCurve;

		// Token: 0x04002688 RID: 9864
		public float JellyFishDeactivationDelay;

		// Token: 0x04002689 RID: 9865
		public int JellyFishUnderCellSortingOrder;

		// Token: 0x0400268A RID: 9866
		public float JellyFishInitialTimeScale;

		// Token: 0x0400268B RID: 9867
		[Header("Trident")]
		public Vector3 TridentHitOffset;

		// Token: 0x0400268C RID: 9868
		public Vector3 TridentLastHitOffset;

		// Token: 0x0400268D RID: 9869
		[Header("Cell")]
		public float CellDestroyParticleDelay;

		// Token: 0x0400268E RID: 9870
		public float CellDestroyLastHitParticleDelay;

		// Token: 0x0400268F RID: 9871
		public float CellDestroyDisableDelay;

		// Token: 0x04002690 RID: 9872
		[Header("Over Item")]
		public float OverItemDestroyParticleDelay;

		// Token: 0x04002691 RID: 9873
		public float OverItemSpriteChangeDelay;

		// Token: 0x04002692 RID: 9874
		[Header("ProgressBar")]
		public float ProgressBarStageProgressFillDuration;

		// Token: 0x04002693 RID: 9875
		public float ProgressBarClaimedIconScaleDuration;

		// Token: 0x04002694 RID: 9876
		public Ease ProgressBarClaimedIconScaleInEase;

		// Token: 0x04002695 RID: 9877
		public Ease ProgressBarRewardIconScaleOutEase;

		// Token: 0x04002696 RID: 9878
		public float ProgressBarStageProgressMoveDelay;

		// Token: 0x04002697 RID: 9879
		public float ProgressBarStageProgressMoveDuration;

		// Token: 0x04002698 RID: 9880
		public int ProgressBarRewardShowOffset;

		// Token: 0x04002699 RID: 9881
		[Header("Reveal All Button")]
		public float RevealAllButtonScaleDuration;

		// Token: 0x0400269A RID: 9882
		public Ease RevealAllButtonScaleInEase;

		// Token: 0x0400269B RID: 9883
		public float RevealAllSlotCollectInterval;

		// Token: 0x0400269C RID: 9884
		public float RevealAllSlotCollectWaitDuration;

		// Token: 0x0400269D RID: 9885
		public float RevealAllSoundPlayDelay;

		// Token: 0x0400269E RID: 9886
		[Header("Completed Text")]
		public float CompletedTextInitialScale;

		// Token: 0x0400269F RID: 9887
		public float CompletedTextAnimationDuration;

		// Token: 0x040026A0 RID: 9888
		public float CompletedTextAnimationIntervalDuration;

		// Token: 0x040026A1 RID: 9889
		public AnimationCurve CompletedTextAnimationScaleCurve;

		// Token: 0x040026A2 RID: 9890
		[Header("Tutorial")]
		public float TutorialBackgroundFadeAmount;

		// Token: 0x040026A3 RID: 9891
		public float TutorialBackgroundFadeDuration;

		// Token: 0x040026A4 RID: 9892
		public float TutorialArrowFadeDuration;

		// Token: 0x040026A5 RID: 9893
		public float TutorialArrowMoveDuration;

		// Token: 0x040026A6 RID: 9894
		public float TutorialInfoTextUpperCellYOffset;

		// Token: 0x040026A7 RID: 9895
		public float TutorialInfoTextLowerCellYOffset;

		// Token: 0x040026A8 RID: 9896
		public Vector3 TutorialArrowCellOffset;

		// Token: 0x040026A9 RID: 9897
		[Header("Item Container Animations")]
		public AnimationClip ItemContainerEnterAnimationClip;

		// Token: 0x040026AA RID: 9898
		public AnimationClip ItemContainerExitAnimationClip;

		// Token: 0x040026AB RID: 9899
		public AnimationClip ItemContainerCompletedAnimationClip;

		// Token: 0x040026AC RID: 9900
		[Header("Board Animations")]
		public AnimationClip BoardEnterAnimationClip;

		// Token: 0x040026AD RID: 9901
		public AnimationClip BoardExitAnimationClip;

		// Token: 0x040026AE RID: 9902
		[Header("Stage Completed")]
		public float StageCompleteProgressBarWaitDuration;

		// Token: 0x040026AF RID: 9903
		public float StageCompletedSlotItemsParticleToCenterMoveDuration;

		// Token: 0x040026B0 RID: 9904
		public float StageCompletedSlotItemsParticleToTargetMoveDuration;

		// Token: 0x040026B1 RID: 9905
		public Vector3 StageCompletedSlotItemsParticleMoveOffset;

		// Token: 0x040026B2 RID: 9906
		public AnimationCurve StageCompletedSlotItemsParticleMoveCurve;

		// Token: 0x040026B3 RID: 9907
		public float StageCompletedTargetPunchScale;

		// Token: 0x040026B4 RID: 9908
		public float StageCompletedTargetPunchDuration;

		// Token: 0x040026B5 RID: 9909
		public float StageCompletedSoundPlayDelay;
	}
}
