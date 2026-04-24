using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000702 RID: 1794
	[CreateAssetMenu(fileName = "PlayButtonAnimationConfig", menuName = "Configs/PlayButtonAnimationConfig")]
	public class PlayButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06003864 RID: 14436 RVA: 0x00012AFB File Offset: 0x00010CFB
		// (set) Token: 0x06003865 RID: 14437 RVA: 0x00012B03 File Offset: 0x00010D03
		public float MagicBottleScaleDuration { get; private set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06003866 RID: 14438 RVA: 0x00012B0C File Offset: 0x00010D0C
		// (set) Token: 0x06003867 RID: 14439 RVA: 0x00012B14 File Offset: 0x00010D14
		public AnimationCurve MagicBottleScaleCurve { get; private set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06003868 RID: 14440 RVA: 0x00012B1D File Offset: 0x00010D1D
		// (set) Token: 0x06003869 RID: 14441 RVA: 0x00012B25 File Offset: 0x00010D25
		public float IncreaseButtonTime { get; private set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600386A RID: 14442 RVA: 0x00012B2E File Offset: 0x00010D2E
		// (set) Token: 0x0600386B RID: 14443 RVA: 0x00012B36 File Offset: 0x00010D36
		public float IncreaseButtonDuration { get; private set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600386C RID: 14444 RVA: 0x00012B3F File Offset: 0x00010D3F
		// (set) Token: 0x0600386D RID: 14445 RVA: 0x00012B47 File Offset: 0x00010D47
		public float IncreaseButtonScaleFrom { get; private set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x00012B50 File Offset: 0x00010D50
		// (set) Token: 0x0600386F RID: 14447 RVA: 0x00012B58 File Offset: 0x00010D58
		public float IncreaseButtonScaleTo { get; private set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x00012B61 File Offset: 0x00010D61
		// (set) Token: 0x06003871 RID: 14449 RVA: 0x00012B69 File Offset: 0x00010D69
		public AnimationCurve IncreaseButtonCurve { get; private set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06003872 RID: 14450 RVA: 0x00012B72 File Offset: 0x00010D72
		// (set) Token: 0x06003873 RID: 14451 RVA: 0x00012B7A File Offset: 0x00010D7A
		public float IncreaseButtonPositionFrom { get; private set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06003874 RID: 14452 RVA: 0x00012B83 File Offset: 0x00010D83
		// (set) Token: 0x06003875 RID: 14453 RVA: 0x00012B8B File Offset: 0x00010D8B
		public AnimationCurve IncreaseButtonMoveCurve { get; private set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06003876 RID: 14454 RVA: 0x00012B94 File Offset: 0x00010D94
		// (set) Token: 0x06003877 RID: 14455 RVA: 0x00012B9C File Offset: 0x00010D9C
		public float IncreaseTextChangeTime2 { get; private set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06003878 RID: 14456 RVA: 0x00012BA5 File Offset: 0x00010DA5
		// (set) Token: 0x06003879 RID: 14457 RVA: 0x00012BAD File Offset: 0x00010DAD
		public float IncreaseTextChangeTime { get; private set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600387A RID: 14458 RVA: 0x00012BB6 File Offset: 0x00010DB6
		// (set) Token: 0x0600387B RID: 14459 RVA: 0x00012BBE File Offset: 0x00010DBE
		public float IncreaseHitParticlesTime { get; set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600387C RID: 14460 RVA: 0x00012BC7 File Offset: 0x00010DC7
		// (set) Token: 0x0600387D RID: 14461 RVA: 0x00012BCF File Offset: 0x00010DCF
		public float IncreaseLoadParticlesTime { get; set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x00012BD8 File Offset: 0x00010DD8
		// (set) Token: 0x0600387F RID: 14463 RVA: 0x00012BE0 File Offset: 0x00010DE0
		public float IncreaseTagTime { get; private set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06003880 RID: 14464 RVA: 0x00012BE9 File Offset: 0x00010DE9
		// (set) Token: 0x06003881 RID: 14465 RVA: 0x00012BF1 File Offset: 0x00010DF1
		public float IncreaseTagDuration { get; private set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06003882 RID: 14466 RVA: 0x00012BFA File Offset: 0x00010DFA
		// (set) Token: 0x06003883 RID: 14467 RVA: 0x00012C02 File Offset: 0x00010E02
		public float IncreaseTagRotationFrom { get; private set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06003884 RID: 14468 RVA: 0x00012C0B File Offset: 0x00010E0B
		// (set) Token: 0x06003885 RID: 14469 RVA: 0x00012C13 File Offset: 0x00010E13
		public float IncreaseTagRotationTo { get; private set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06003886 RID: 14470 RVA: 0x00012C1C File Offset: 0x00010E1C
		// (set) Token: 0x06003887 RID: 14471 RVA: 0x00012C24 File Offset: 0x00010E24
		public AnimationCurve IncreaseTagCurve { get; private set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06003888 RID: 14472 RVA: 0x00012C2D File Offset: 0x00010E2D
		// (set) Token: 0x06003889 RID: 14473 RVA: 0x00012C35 File Offset: 0x00010E35
		public float IncreaseTagTime2 { get; private set; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x00012C3E File Offset: 0x00010E3E
		// (set) Token: 0x0600388B RID: 14475 RVA: 0x00012C46 File Offset: 0x00010E46
		public float IncreaseTagDuration2 { get; private set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x00012C4F File Offset: 0x00010E4F
		// (set) Token: 0x0600388D RID: 14477 RVA: 0x00012C57 File Offset: 0x00010E57
		public float IncreaseTagRotationFrom2 { get; private set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x00012C60 File Offset: 0x00010E60
		// (set) Token: 0x0600388F RID: 14479 RVA: 0x00012C68 File Offset: 0x00010E68
		public float IncreaseTagRotationTo2 { get; private set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x00012C71 File Offset: 0x00010E71
		// (set) Token: 0x06003891 RID: 14481 RVA: 0x00012C79 File Offset: 0x00010E79
		public AnimationCurve IncreaseTagCurve2 { get; private set; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06003892 RID: 14482 RVA: 0x00012C82 File Offset: 0x00010E82
		// (set) Token: 0x06003893 RID: 14483 RVA: 0x00012C8A File Offset: 0x00010E8A
		public float ChampionsLeagueCrownAnimationStartTime { get; private set; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x00012C93 File Offset: 0x00010E93
		// (set) Token: 0x06003895 RID: 14485 RVA: 0x00012C9B File Offset: 0x00010E9B
		public float ChampionsLeagueCrownAnimationStartTimeAfterJoin { get; private set; }

		// Token: 0x06003896 RID: 14486 RVA: 0x00012CA4 File Offset: 0x00010EA4
		[Button]
		public void PlayIncreaseLevelAnimation()
		{
		}
	}
}
