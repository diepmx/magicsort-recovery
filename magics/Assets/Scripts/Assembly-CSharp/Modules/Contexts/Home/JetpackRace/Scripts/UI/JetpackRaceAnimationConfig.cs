using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009BD RID: 2493
	[CreateAssetMenu(fileName = "JetpackRaceAnimationConfig", menuName = "Configs/JetpackRaceAnimationConfig", order = 1)]
	public class JetpackRaceAnimationConfig : ScriptableObject
	{
		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06005419 RID: 21529 RVA: 0x0001B767 File Offset: 0x00019967
		// (set) Token: 0x0600541A RID: 21530 RVA: 0x0001B76F File Offset: 0x0001996F
		public float ChestClaimHideDuration { get; private set; }

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x0001B778 File Offset: 0x00019978
		// (set) Token: 0x0600541C RID: 21532 RVA: 0x0001B780 File Offset: 0x00019980
		public AnimationCurve ChestClaimCurve { get; private set; }

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x0600541D RID: 21533 RVA: 0x0001B789 File Offset: 0x00019989
		// (set) Token: 0x0600541E RID: 21534 RVA: 0x0001B791 File Offset: 0x00019991
		public float ChestBannerSpawnYOffset { get; private set; }

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x0001B79A File Offset: 0x0001999A
		// (set) Token: 0x06005420 RID: 21536 RVA: 0x0001B7A2 File Offset: 0x000199A2
		public Vector3 ChestBannerTargetPositionYOffset { get; private set; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06005421 RID: 21537 RVA: 0x0001B7AB File Offset: 0x000199AB
		// (set) Token: 0x06005422 RID: 21538 RVA: 0x0001B7B3 File Offset: 0x000199B3
		public float ChestBannerMoveDuration { get; private set; }

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06005423 RID: 21539 RVA: 0x0001B7BC File Offset: 0x000199BC
		// (set) Token: 0x06005424 RID: 21540 RVA: 0x0001B7C4 File Offset: 0x000199C4
		public AnimationCurve ChestBannerMoveCurve { get; private set; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06005425 RID: 21541 RVA: 0x0001B7CD File Offset: 0x000199CD
		// (set) Token: 0x06005426 RID: 21542 RVA: 0x0001B7D5 File Offset: 0x000199D5
		public AnimationCurve UserRankUpMoveCurve { get; private set; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06005427 RID: 21543 RVA: 0x0001B7DE File Offset: 0x000199DE
		// (set) Token: 0x06005428 RID: 21544 RVA: 0x0001B7E6 File Offset: 0x000199E6
		public AnimationCurve UserWinMoveCurve { get; private set; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06005429 RID: 21545 RVA: 0x0001B7EF File Offset: 0x000199EF
		// (set) Token: 0x0600542A RID: 21546 RVA: 0x0001B7F7 File Offset: 0x000199F7
		public float UserRankUpMoveDuration { get; private set; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x0600542B RID: 21547 RVA: 0x0001B800 File Offset: 0x00019A00
		// (set) Token: 0x0600542C RID: 21548 RVA: 0x0001B808 File Offset: 0x00019A08
		public float UserWinMoveDuration { get; private set; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x0600542D RID: 21549 RVA: 0x0001B811 File Offset: 0x00019A11
		// (set) Token: 0x0600542E RID: 21550 RVA: 0x0001B819 File Offset: 0x00019A19
		public Vector3 ClaimParticleOffset { get; private set; }

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x0600542F RID: 21551 RVA: 0x0001B822 File Offset: 0x00019A22
		// (set) Token: 0x06005430 RID: 21552 RVA: 0x0001B82A File Offset: 0x00019A2A
		public float UserWinAbovePositionOffset { get; private set; }

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06005431 RID: 21553 RVA: 0x0001B833 File Offset: 0x00019A33
		// (set) Token: 0x06005432 RID: 21554 RVA: 0x0001B83B File Offset: 0x00019A3B
		public float BannerHideYOffset { get; private set; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06005433 RID: 21555 RVA: 0x0001B844 File Offset: 0x00019A44
		// (set) Token: 0x06005434 RID: 21556 RVA: 0x0001B84C File Offset: 0x00019A4C
		public float ResultViewBottomContainerYOffset { get; private set; }

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06005435 RID: 21557 RVA: 0x0001B855 File Offset: 0x00019A55
		// (set) Token: 0x06005436 RID: 21558 RVA: 0x0001B85D File Offset: 0x00019A5D
		public float UnseenAnimationsDelay { get; private set; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06005437 RID: 21559 RVA: 0x0001B866 File Offset: 0x00019A66
		// (set) Token: 0x06005438 RID: 21560 RVA: 0x0001B86E File Offset: 0x00019A6E
		public int FirstShowEverDelayBeforeAutoToolbarMilisecond { get; private set; }

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06005439 RID: 21561 RVA: 0x0001B877 File Offset: 0x00019A77
		// (set) Token: 0x0600543A RID: 21562 RVA: 0x0001B87F File Offset: 0x00019A7F
		public int FirstShowEverDelayAfterAutoToolbarMilisecond { get; private set; }

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x0600543B RID: 21563 RVA: 0x0001B888 File Offset: 0x00019A88
		// (set) Token: 0x0600543C RID: 21564 RVA: 0x0001B890 File Offset: 0x00019A90
		public float UserLoseFallDuration { get; private set; }

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x0600543D RID: 21565 RVA: 0x0001B899 File Offset: 0x00019A99
		// (set) Token: 0x0600543E RID: 21566 RVA: 0x0001B8A1 File Offset: 0x00019AA1
		public AnimationCurve UserLoseFallCurve { get; private set; }

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x0600543F RID: 21567 RVA: 0x0001B8AA File Offset: 0x00019AAA
		// (set) Token: 0x06005440 RID: 21568 RVA: 0x0001B8B2 File Offset: 0x00019AB2
		public float EnableIdleParticleTime { get; private set; }

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06005441 RID: 21569 RVA: 0x0001B8BB File Offset: 0x00019ABB
		// (set) Token: 0x06005442 RID: 21570 RVA: 0x0001B8C3 File Offset: 0x00019AC3
		public List<Sprite> StageChests { get; private set; }

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06005443 RID: 21571 RVA: 0x0001B8CC File Offset: 0x00019ACC
		// (set) Token: 0x06005444 RID: 21572 RVA: 0x0001B8D4 File Offset: 0x00019AD4
		public float JetpackWinSfxDelay { get; private set; }

		// Token: 0x06005445 RID: 21573 RVA: 0x0001B8DD File Offset: 0x00019ADD
		public Sprite GetStageChest(int stage)
		{
			return null;
		}
	}
}
