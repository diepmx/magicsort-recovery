using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200098D RID: 2445
	[CreateAssetMenu(fileName = "JetpackRaceWithStageAnimationConfig", menuName = "Configs/JetpackRaceWithStageAnimationConfig", order = 1)]
	public class JetpackRaceWithStageAnimationConfig : ScriptableObject
	{
		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x060051E5 RID: 20965 RVA: 0x0001AB26 File Offset: 0x00018D26
		// (set) Token: 0x060051E6 RID: 20966 RVA: 0x0001AB2E File Offset: 0x00018D2E
		public float ChestClaimHideDuration { get; private set; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x060051E7 RID: 20967 RVA: 0x0001AB37 File Offset: 0x00018D37
		// (set) Token: 0x060051E8 RID: 20968 RVA: 0x0001AB3F File Offset: 0x00018D3F
		public AnimationCurve ChestClaimCurve { get; private set; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x060051E9 RID: 20969 RVA: 0x0001AB48 File Offset: 0x00018D48
		// (set) Token: 0x060051EA RID: 20970 RVA: 0x0001AB50 File Offset: 0x00018D50
		public float ChestBannerSpawnYOffset { get; private set; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x060051EB RID: 20971 RVA: 0x0001AB59 File Offset: 0x00018D59
		// (set) Token: 0x060051EC RID: 20972 RVA: 0x0001AB61 File Offset: 0x00018D61
		public Vector3 ChestBannerTargetPositionYOffset { get; private set; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x060051ED RID: 20973 RVA: 0x0001AB6A File Offset: 0x00018D6A
		// (set) Token: 0x060051EE RID: 20974 RVA: 0x0001AB72 File Offset: 0x00018D72
		public float ChestBannerMoveDuration { get; private set; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x060051EF RID: 20975 RVA: 0x0001AB7B File Offset: 0x00018D7B
		// (set) Token: 0x060051F0 RID: 20976 RVA: 0x0001AB83 File Offset: 0x00018D83
		public AnimationCurve ChestBannerMoveCurve { get; private set; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x060051F1 RID: 20977 RVA: 0x0001AB8C File Offset: 0x00018D8C
		// (set) Token: 0x060051F2 RID: 20978 RVA: 0x0001AB94 File Offset: 0x00018D94
		public AnimationCurve UserRankUpMoveCurve { get; private set; }

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x060051F3 RID: 20979 RVA: 0x0001AB9D File Offset: 0x00018D9D
		// (set) Token: 0x060051F4 RID: 20980 RVA: 0x0001ABA5 File Offset: 0x00018DA5
		public AnimationCurve UserWinMoveCurve { get; private set; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x060051F5 RID: 20981 RVA: 0x0001ABAE File Offset: 0x00018DAE
		// (set) Token: 0x060051F6 RID: 20982 RVA: 0x0001ABB6 File Offset: 0x00018DB6
		public float UserRankUpMoveDuration { get; private set; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x060051F7 RID: 20983 RVA: 0x0001ABBF File Offset: 0x00018DBF
		// (set) Token: 0x060051F8 RID: 20984 RVA: 0x0001ABC7 File Offset: 0x00018DC7
		public float UserWinMoveDuration { get; private set; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x060051F9 RID: 20985 RVA: 0x0001ABD0 File Offset: 0x00018DD0
		// (set) Token: 0x060051FA RID: 20986 RVA: 0x0001ABD8 File Offset: 0x00018DD8
		public Vector3 ClaimParticleOffset { get; private set; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x060051FB RID: 20987 RVA: 0x0001ABE1 File Offset: 0x00018DE1
		// (set) Token: 0x060051FC RID: 20988 RVA: 0x0001ABE9 File Offset: 0x00018DE9
		public float UserWinAbovePositionOffset { get; private set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x060051FD RID: 20989 RVA: 0x0001ABF2 File Offset: 0x00018DF2
		// (set) Token: 0x060051FE RID: 20990 RVA: 0x0001ABFA File Offset: 0x00018DFA
		public float BannerHideYOffset { get; private set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x060051FF RID: 20991 RVA: 0x0001AC03 File Offset: 0x00018E03
		// (set) Token: 0x06005200 RID: 20992 RVA: 0x0001AC0B File Offset: 0x00018E0B
		public float ResultViewBottomContainerYOffset { get; private set; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06005201 RID: 20993 RVA: 0x0001AC14 File Offset: 0x00018E14
		// (set) Token: 0x06005202 RID: 20994 RVA: 0x0001AC1C File Offset: 0x00018E1C
		public float UnseenAnimationsDelay { get; private set; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06005203 RID: 20995 RVA: 0x0001AC25 File Offset: 0x00018E25
		// (set) Token: 0x06005204 RID: 20996 RVA: 0x0001AC2D File Offset: 0x00018E2D
		public int FirstShowEverDelayBeforeAutoToolbarMilisecond { get; private set; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06005205 RID: 20997 RVA: 0x0001AC36 File Offset: 0x00018E36
		// (set) Token: 0x06005206 RID: 20998 RVA: 0x0001AC3E File Offset: 0x00018E3E
		public int FirstShowEverDelayAfterAutoToolbarMilisecond { get; private set; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06005207 RID: 20999 RVA: 0x0001AC47 File Offset: 0x00018E47
		// (set) Token: 0x06005208 RID: 21000 RVA: 0x0001AC4F File Offset: 0x00018E4F
		public float UserLoseFallDuration { get; private set; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06005209 RID: 21001 RVA: 0x0001AC58 File Offset: 0x00018E58
		// (set) Token: 0x0600520A RID: 21002 RVA: 0x0001AC60 File Offset: 0x00018E60
		public AnimationCurve UserLoseFallCurve { get; private set; }

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600520B RID: 21003 RVA: 0x0001AC69 File Offset: 0x00018E69
		// (set) Token: 0x0600520C RID: 21004 RVA: 0x0001AC71 File Offset: 0x00018E71
		public float EnableIdleParticleTime { get; private set; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600520D RID: 21005 RVA: 0x0001AC7A File Offset: 0x00018E7A
		// (set) Token: 0x0600520E RID: 21006 RVA: 0x0001AC82 File Offset: 0x00018E82
		public List<Sprite> StageChests { get; private set; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x0600520F RID: 21007 RVA: 0x0001AC8B File Offset: 0x00018E8B
		// (set) Token: 0x06005210 RID: 21008 RVA: 0x0001AC93 File Offset: 0x00018E93
		public float JetpackWinSfxDelay { get; private set; }

		// Token: 0x06005211 RID: 21009 RVA: 0x0001AC9C File Offset: 0x00018E9C
		public Sprite GetStageChest(int stage)
		{
			return null;
		}
	}
}
