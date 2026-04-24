using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C6 RID: 966
	[CreateAssetMenu(fileName = "WandAnimationConfig", menuName = "Configs/WandAnimationConfig")]
	public class WandAnimationConfig : ScriptableObject
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x0000786A File Offset: 0x00005A6A
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x00007872 File Offset: 0x00005A72
		public AnimationCurve WandToBottlePathCurve { get; private set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x0000787B File Offset: 0x00005A7B
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x00007883 File Offset: 0x00005A83
		public float WandToBottleParticleMoveDelay { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x0000788C File Offset: 0x00005A8C
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x00007894 File Offset: 0x00005A94
		public float LongWandToBottleParticleMoveDuration { get; private set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x0000789D File Offset: 0x00005A9D
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x000078A5 File Offset: 0x00005AA5
		public float ShortWandToBottleParticleMoveDuration { get; private set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x000078AE File Offset: 0x00005AAE
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x000078B6 File Offset: 0x00005AB6
		public float WandToBottlePathCurveHeightMultiplier { get; private set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x000078BF File Offset: 0x00005ABF
		// (set) Token: 0x06001597 RID: 5527 RVA: 0x000078C7 File Offset: 0x00005AC7
		public float WandToBottlePathCurveHeightNegativeMultiplier { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x000078D0 File Offset: 0x00005AD0
		// (set) Token: 0x06001599 RID: 5529 RVA: 0x000078D8 File Offset: 0x00005AD8
		public float WandFadeOutDelay { get; private set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x000078E1 File Offset: 0x00005AE1
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x000078E9 File Offset: 0x00005AE9
		public float WandFadeOutDuration { get; private set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x000078F2 File Offset: 0x00005AF2
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x000078FA File Offset: 0x00005AFA
		public AnimationCurve WandFadeOutAnimationCurve { get; private set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x00007903 File Offset: 0x00005B03
		// (set) Token: 0x0600159F RID: 5535 RVA: 0x0000790B File Offset: 0x00005B0B
		public float BottleRevealDelay { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x00007914 File Offset: 0x00005B14
		// (set) Token: 0x060015A1 RID: 5537 RVA: 0x0000791C File Offset: 0x00005B1C
		public float BackgroundFadeOutDelay { get; set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x00007925 File Offset: 0x00005B25
		// (set) Token: 0x060015A3 RID: 5539 RVA: 0x0000792D File Offset: 0x00005B2D
		public float RevealParticleDelay { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x00007936 File Offset: 0x00005B36
		// (set) Token: 0x060015A5 RID: 5541 RVA: 0x0000793E File Offset: 0x00005B3E
		public float LocalParticlePlayDelay { get; set; }
	}
}
