using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Blob
{
	// Token: 0x020003C9 RID: 969
	[CreateAssetMenu(fileName = "JourneyUnlockAnimationConfig", menuName = "Configs/JourneyUnlockAnimationConfig")]
	public class JourneyUnlockAnimationConfig : ScriptableObject
	{
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00007A19 File Offset: 0x00005C19
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00007A21 File Offset: 0x00005C21
		public float ShowDelay { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00007A2A File Offset: 0x00005C2A
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x00007A32 File Offset: 0x00005C32
		public float ShowBackgroundFadeDuration { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00007A3B File Offset: 0x00005C3B
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00007A43 File Offset: 0x00005C43
		public float ShowTitleTime { get; private set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00007A4C File Offset: 0x00005C4C
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x00007A54 File Offset: 0x00005C54
		public float ShowCongratsParticlesTime { get; private set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x00007A5D File Offset: 0x00005C5D
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x00007A65 File Offset: 0x00005C65
		public float ShowCardHitParticlesTime { get; private set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00007A6E File Offset: 0x00005C6E
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x00007A76 File Offset: 0x00005C76
		public float ShowCardTime { get; private set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x00007A7F File Offset: 0x00005C7F
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x00007A87 File Offset: 0x00005C87
		public float ShowCardDuration { get; private set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00007A90 File Offset: 0x00005C90
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x00007A98 File Offset: 0x00005C98
		public AnimationCurve ShowCardCurve { get; private set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00007AA1 File Offset: 0x00005CA1
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x00007AA9 File Offset: 0x00005CA9
		public float ShowButtonScaleFrom { get; private set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x00007AB2 File Offset: 0x00005CB2
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x00007ABA File Offset: 0x00005CBA
		public float ShowButtonTime { get; private set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x00007AC3 File Offset: 0x00005CC3
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x00007ACB File Offset: 0x00005CCB
		public float ShowButtonDuration { get; private set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060015DC RID: 5596 RVA: 0x00007AD4 File Offset: 0x00005CD4
		// (set) Token: 0x060015DD RID: 5597 RVA: 0x00007ADC File Offset: 0x00005CDC
		public AnimationCurve ShowButtonCurve { get; private set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x00007AE5 File Offset: 0x00005CE5
		// (set) Token: 0x060015DF RID: 5599 RVA: 0x00007AED File Offset: 0x00005CED
		public float UnlockSfxDelay { get; private set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00007AF6 File Offset: 0x00005CF6
		// (set) Token: 0x060015E1 RID: 5601 RVA: 0x00007AFE File Offset: 0x00005CFE
		public float HideButtonScaleDuration { get; private set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00007B07 File Offset: 0x00005D07
		// (set) Token: 0x060015E3 RID: 5603 RVA: 0x00007B0F File Offset: 0x00005D0F
		public AnimationCurve HideButtonCurve { get; private set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00007B18 File Offset: 0x00005D18
		// (set) Token: 0x060015E5 RID: 5605 RVA: 0x00007B20 File Offset: 0x00005D20
		public float HideCardScaleDuration { get; private set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x00007B29 File Offset: 0x00005D29
		// (set) Token: 0x060015E7 RID: 5607 RVA: 0x00007B31 File Offset: 0x00005D31
		public AnimationCurve HideCardScaleCurve { get; private set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x00007B3A File Offset: 0x00005D3A
		// (set) Token: 0x060015E9 RID: 5609 RVA: 0x00007B42 File Offset: 0x00005D42
		public float HidePosterScaleTime { get; private set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x00007B4B File Offset: 0x00005D4B
		// (set) Token: 0x060015EB RID: 5611 RVA: 0x00007B53 File Offset: 0x00005D53
		public float HidePosterScaleDuration { get; private set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x00007B5C File Offset: 0x00005D5C
		// (set) Token: 0x060015ED RID: 5613 RVA: 0x00007B64 File Offset: 0x00005D64
		public AnimationCurve HidePosterScaleCurve { get; private set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x00007B6D File Offset: 0x00005D6D
		// (set) Token: 0x060015EF RID: 5615 RVA: 0x00007B75 File Offset: 0x00005D75
		public float SwitchEpisodeSfxTime { get; private set; }
	}
}
