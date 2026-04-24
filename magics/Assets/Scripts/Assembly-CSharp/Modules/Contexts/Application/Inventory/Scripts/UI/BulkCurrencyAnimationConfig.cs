using System;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BB0 RID: 2992
	[CreateAssetMenu(fileName = "BulkCurrencyAnimationConfig", menuName = "Configs/BulkCurrencyAnimationConfig")]
	public class BulkCurrencyAnimationConfig : ScriptableObject
	{
		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060066E3 RID: 26339 RVA: 0x00021396 File Offset: 0x0001F596
		// (set) Token: 0x060066E4 RID: 26340 RVA: 0x0002139E File Offset: 0x0001F59E
		public float RevealEndScale { get; private set; }

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060066E5 RID: 26341 RVA: 0x000213A7 File Offset: 0x0001F5A7
		// (set) Token: 0x060066E6 RID: 26342 RVA: 0x000213AF File Offset: 0x0001F5AF
		public float RevealScaleDuration { get; private set; }

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060066E7 RID: 26343 RVA: 0x000213B8 File Offset: 0x0001F5B8
		// (set) Token: 0x060066E8 RID: 26344 RVA: 0x000213C0 File Offset: 0x0001F5C0
		public AnimationCurve RevealScaleCurve { get; private set; }

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060066E9 RID: 26345 RVA: 0x000213C9 File Offset: 0x0001F5C9
		// (set) Token: 0x060066EA RID: 26346 RVA: 0x000213D1 File Offset: 0x0001F5D1
		public float RewardMoveMinDuration { get; private set; }

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060066EB RID: 26347 RVA: 0x000213DA File Offset: 0x0001F5DA
		// (set) Token: 0x060066EC RID: 26348 RVA: 0x000213E2 File Offset: 0x0001F5E2
		public float RewardMoveMaxDuration { get; private set; }

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060066ED RID: 26349 RVA: 0x000213EB File Offset: 0x0001F5EB
		// (set) Token: 0x060066EE RID: 26350 RVA: 0x000213F3 File Offset: 0x0001F5F3
		public float RewardMoveLengthDurationFactor { get; private set; }

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060066EF RID: 26351 RVA: 0x000213FC File Offset: 0x0001F5FC
		// (set) Token: 0x060066F0 RID: 26352 RVA: 0x00021404 File Offset: 0x0001F604
		public AnimationCurve RewardMoveCurve { get; private set; }

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060066F1 RID: 26353 RVA: 0x0002140D File Offset: 0x0001F60D
		// (set) Token: 0x060066F2 RID: 26354 RVA: 0x00021415 File Offset: 0x0001F615
		public float RewardPathAPointXOffsetMultiplier { get; private set; }

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060066F3 RID: 26355 RVA: 0x0002141E File Offset: 0x0001F61E
		// (set) Token: 0x060066F4 RID: 26356 RVA: 0x00021426 File Offset: 0x0001F626
		public float RewardPathAPointYOffsetMultiplier { get; private set; }

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060066F5 RID: 26357 RVA: 0x0002142F File Offset: 0x0001F62F
		// (set) Token: 0x060066F6 RID: 26358 RVA: 0x00021437 File Offset: 0x0001F637
		public int BezierResolution { get; private set; }

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060066F7 RID: 26359 RVA: 0x00021440 File Offset: 0x0001F640
		// (set) Token: 0x060066F8 RID: 26360 RVA: 0x00021448 File Offset: 0x0001F648
		public Vector2 CoinPathAPointXOffsetMultiplierMinMax { get; private set; }

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060066F9 RID: 26361 RVA: 0x00021451 File Offset: 0x0001F651
		// (set) Token: 0x060066FA RID: 26362 RVA: 0x00021459 File Offset: 0x0001F659
		public Vector2 CoinPathAPointYOffsetMultiplierMinMax { get; private set; }

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060066FB RID: 26363 RVA: 0x00021462 File Offset: 0x0001F662
		// (set) Token: 0x060066FC RID: 26364 RVA: 0x0002146A File Offset: 0x0001F66A
		public Vector2 CoinStartPositionRandomOffset { get; private set; }

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060066FD RID: 26365 RVA: 0x00021473 File Offset: 0x0001F673
		// (set) Token: 0x060066FE RID: 26366 RVA: 0x0002147B File Offset: 0x0001F67B
		public float CoinMoveDuration { get; private set; }

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060066FF RID: 26367 RVA: 0x00021484 File Offset: 0x0001F684
		// (set) Token: 0x06006700 RID: 26368 RVA: 0x0002148C File Offset: 0x0001F68C
		public AnimationCurve CoinMoveCurve { get; private set; }

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06006701 RID: 26369 RVA: 0x00021495 File Offset: 0x0001F695
		// (set) Token: 0x06006702 RID: 26370 RVA: 0x0002149D File Offset: 0x0001F69D
		public Vector3 CoinEndScale { get; private set; }

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06006703 RID: 26371 RVA: 0x000214A6 File Offset: 0x0001F6A6
		// (set) Token: 0x06006704 RID: 26372 RVA: 0x000214AE File Offset: 0x0001F6AE
		public float CoinScaleInDuration { get; private set; }

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06006705 RID: 26373 RVA: 0x000214B7 File Offset: 0x0001F6B7
		// (set) Token: 0x06006706 RID: 26374 RVA: 0x000214BF File Offset: 0x0001F6BF
		public AnimationCurve CoinScaleInCurve { get; private set; }

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06006707 RID: 26375 RVA: 0x000214C8 File Offset: 0x0001F6C8
		// (set) Token: 0x06006708 RID: 26376 RVA: 0x000214D0 File Offset: 0x0001F6D0
		public float ScaleOutDuration { get; private set; }

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06006709 RID: 26377 RVA: 0x000214D9 File Offset: 0x0001F6D9
		// (set) Token: 0x0600670A RID: 26378 RVA: 0x000214E1 File Offset: 0x0001F6E1
		public AnimationCurve ScaleOutCurve { get; private set; }

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x0600670B RID: 26379 RVA: 0x000214EA File Offset: 0x0001F6EA
		// (set) Token: 0x0600670C RID: 26380 RVA: 0x000214F2 File Offset: 0x0001F6F2
		public float RewardScaleDownDuration { get; private set; }

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x0600670D RID: 26381 RVA: 0x000214FB File Offset: 0x0001F6FB
		// (set) Token: 0x0600670E RID: 26382 RVA: 0x00021503 File Offset: 0x0001F703
		public AnimationCurve RewardScaleDownCurve { get; private set; }

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x0600670F RID: 26383 RVA: 0x0002150C File Offset: 0x0001F70C
		// (set) Token: 0x06006710 RID: 26384 RVA: 0x00021514 File Offset: 0x0001F714
		public Vector3 RewardScaleDownTarget { get; private set; }

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06006711 RID: 26385 RVA: 0x0002151D File Offset: 0x0001F71D
		// (set) Token: 0x06006712 RID: 26386 RVA: 0x00021525 File Offset: 0x0001F725
		public float TextScaleOutDuration { get; private set; }

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06006713 RID: 26387 RVA: 0x0002152E File Offset: 0x0001F72E
		// (set) Token: 0x06006714 RID: 26388 RVA: 0x00021536 File Offset: 0x0001F736
		public AnimationCurve TextScaleOutCurve { get; private set; }

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06006715 RID: 26389 RVA: 0x0002153F File Offset: 0x0001F73F
		// (set) Token: 0x06006716 RID: 26390 RVA: 0x00021547 File Offset: 0x0001F747
		public float RewardMoveToTargetConstantDuration { get; private set; }

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06006717 RID: 26391 RVA: 0x00021550 File Offset: 0x0001F750
		// (set) Token: 0x06006718 RID: 26392 RVA: 0x00021558 File Offset: 0x0001F758
		public AnimationCurve RewardMoveToTargetCurve { get; private set; }

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06006719 RID: 26393 RVA: 0x00021561 File Offset: 0x0001F761
		// (set) Token: 0x0600671A RID: 26394 RVA: 0x00021569 File Offset: 0x0001F769
		public Vector3 RewardPunchScale { get; private set; }

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x0600671B RID: 26395 RVA: 0x00021572 File Offset: 0x0001F772
		// (set) Token: 0x0600671C RID: 26396 RVA: 0x0002157A File Offset: 0x0001F77A
		public float RewardPunchScaleDuration { get; private set; }

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x0600671D RID: 26397 RVA: 0x00021583 File Offset: 0x0001F783
		// (set) Token: 0x0600671E RID: 26398 RVA: 0x0002158B File Offset: 0x0001F78B
		public int RewardPunchScaleVibrato { get; private set; }

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x0600671F RID: 26399 RVA: 0x00021594 File Offset: 0x0001F794
		// (set) Token: 0x06006720 RID: 26400 RVA: 0x0002159C File Offset: 0x0001F79C
		public AnimationCurve RewardPunchScaleCurve { get; private set; }
	}
}
