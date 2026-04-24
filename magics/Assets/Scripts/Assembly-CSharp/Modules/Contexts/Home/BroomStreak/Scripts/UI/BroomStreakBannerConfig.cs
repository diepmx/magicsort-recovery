using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B06 RID: 2822
	[CreateAssetMenu(fileName = "BroomStreakBannerConfig", menuName = "Configs/BroomStreakBannerConfig")]
	public class BroomStreakBannerConfig : ScriptableObject
	{
		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x060060C1 RID: 24769 RVA: 0x0001F91A File Offset: 0x0001DB1A
		// (set) Token: 0x060060C2 RID: 24770 RVA: 0x0001F922 File Offset: 0x0001DB22
		public AnimationCurve CatMoveCurve { get; private set; }

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x060060C3 RID: 24771 RVA: 0x0001F92B File Offset: 0x0001DB2B
		// (set) Token: 0x060060C4 RID: 24772 RVA: 0x0001F933 File Offset: 0x0001DB33
		public float CatMoveDuration { get; private set; }

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060060C5 RID: 24773 RVA: 0x0001F93C File Offset: 0x0001DB3C
		// (set) Token: 0x060060C6 RID: 24774 RVA: 0x0001F944 File Offset: 0x0001DB44
		public Vector3 CatPrepareOffset { get; private set; }

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x060060C7 RID: 24775 RVA: 0x0001F94D File Offset: 0x0001DB4D
		// (set) Token: 0x060060C8 RID: 24776 RVA: 0x0001F955 File Offset: 0x0001DB55
		public float CatPrepareDuration { get; private set; }

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060060C9 RID: 24777 RVA: 0x0001F95E File Offset: 0x0001DB5E
		// (set) Token: 0x060060CA RID: 24778 RVA: 0x0001F966 File Offset: 0x0001DB66
		public float BroomStreakBannerCatMoveDuration { get; private set; }

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060060CB RID: 24779 RVA: 0x0001F96F File Offset: 0x0001DB6F
		// (set) Token: 0x060060CC RID: 24780 RVA: 0x0001F977 File Offset: 0x0001DB77
		public AnimationCurve BroomStreakBannerCatMoveCurve { get; private set; }

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x060060CD RID: 24781 RVA: 0x0001F980 File Offset: 0x0001DB80
		// (set) Token: 0x060060CE RID: 24782 RVA: 0x0001F988 File Offset: 0x0001DB88
		public AnimationCurve CatPrepareCurve { get; private set; }

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x060060CF RID: 24783 RVA: 0x0001F991 File Offset: 0x0001DB91
		// (set) Token: 0x060060D0 RID: 24784 RVA: 0x0001F999 File Offset: 0x0001DB99
		public float CatTiltRotationZ { get; private set; }

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060060D1 RID: 24785 RVA: 0x0001F9A2 File Offset: 0x0001DBA2
		// (set) Token: 0x060060D2 RID: 24786 RVA: 0x0001F9AA File Offset: 0x0001DBAA
		public float CatStartTiltDuration { get; private set; }

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060060D3 RID: 24787 RVA: 0x0001F9B3 File Offset: 0x0001DBB3
		// (set) Token: 0x060060D4 RID: 24788 RVA: 0x0001F9BB File Offset: 0x0001DBBB
		public float CatStopTiltDuration { get; private set; }

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x060060D5 RID: 24789 RVA: 0x0001F9C4 File Offset: 0x0001DBC4
		// (set) Token: 0x060060D6 RID: 24790 RVA: 0x0001F9CC File Offset: 0x0001DBCC
		public AnimationCurve CatStartTiltCurve { get; private set; }

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x060060D7 RID: 24791 RVA: 0x0001F9D5 File Offset: 0x0001DBD5
		// (set) Token: 0x060060D8 RID: 24792 RVA: 0x0001F9DD File Offset: 0x0001DBDD
		public AnimationCurve CatStopTiltCurve { get; private set; }

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x060060D9 RID: 24793 RVA: 0x0001F9E6 File Offset: 0x0001DBE6
		// (set) Token: 0x060060DA RID: 24794 RVA: 0x0001F9EE File Offset: 0x0001DBEE
		public float CatStopTiltStartTime { get; private set; }

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x060060DB RID: 24795 RVA: 0x0001F9F7 File Offset: 0x0001DBF7
		// (set) Token: 0x060060DC RID: 24796 RVA: 0x0001F9FF File Offset: 0x0001DBFF
		public Vector3 CatPathMiddleOffset { get; private set; }

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x060060DD RID: 24797 RVA: 0x0001FA08 File Offset: 0x0001DC08
		// (set) Token: 0x060060DE RID: 24798 RVA: 0x0001FA10 File Offset: 0x0001DC10
		public float CatPathEndOffset { get; private set; }

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060060DF RID: 24799 RVA: 0x0001FA19 File Offset: 0x0001DC19
		// (set) Token: 0x060060E0 RID: 24800 RVA: 0x0001FA21 File Offset: 0x0001DC21
		public float CatYOffsetInPath { get; private set; }

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060060E1 RID: 24801 RVA: 0x0001FA2A File Offset: 0x0001DC2A
		// (set) Token: 0x060060E2 RID: 24802 RVA: 0x0001FA32 File Offset: 0x0001DC32
		public float IncreaseAnimDelay { get; set; }

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060060E3 RID: 24803 RVA: 0x0001FA3B File Offset: 0x0001DC3B
		// (set) Token: 0x060060E4 RID: 24804 RVA: 0x0001FA43 File Offset: 0x0001DC43
		public float RevealMainStepTime { get; private set; }

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x060060E5 RID: 24805 RVA: 0x0001FA4C File Offset: 0x0001DC4C
		// (set) Token: 0x060060E6 RID: 24806 RVA: 0x0001FA54 File Offset: 0x0001DC54
		public float TickScaleDuration { get; private set; }

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060060E7 RID: 24807 RVA: 0x0001FA5D File Offset: 0x0001DC5D
		// (set) Token: 0x060060E8 RID: 24808 RVA: 0x0001FA65 File Offset: 0x0001DC65
		public float TickStartTime { get; private set; }

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x060060E9 RID: 24809 RVA: 0x0001FA6E File Offset: 0x0001DC6E
		// (set) Token: 0x060060EA RID: 24810 RVA: 0x0001FA76 File Offset: 0x0001DC76
		public AnimationCurve TickScaleCurve { get; private set; }

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x060060EB RID: 24811 RVA: 0x0001FA7F File Offset: 0x0001DC7F
		// (set) Token: 0x060060EC RID: 24812 RVA: 0x0001FA87 File Offset: 0x0001DC87
		public Vector3 TickSpriteEndScale { get; private set; }

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x060060ED RID: 24813 RVA: 0x0001FA90 File Offset: 0x0001DC90
		// (set) Token: 0x060060EE RID: 24814 RVA: 0x0001FA98 File Offset: 0x0001DC98
		public Vector3 TickSpriteStartScale { get; private set; }

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x060060EF RID: 24815 RVA: 0x0001FAA1 File Offset: 0x0001DCA1
		// (set) Token: 0x060060F0 RID: 24816 RVA: 0x0001FAA9 File Offset: 0x0001DCA9
		public Vector3 MainStepEnlargeScale { get; private set; }

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x060060F1 RID: 24817 RVA: 0x0001FAB2 File Offset: 0x0001DCB2
		// (set) Token: 0x060060F2 RID: 24818 RVA: 0x0001FABA File Offset: 0x0001DCBA
		public float MainStepEnlargeStartTime { get; private set; }

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x060060F3 RID: 24819 RVA: 0x0001FAC3 File Offset: 0x0001DCC3
		// (set) Token: 0x060060F4 RID: 24820 RVA: 0x0001FACB File Offset: 0x0001DCCB
		public float MainStepEnlargeDuration { get; private set; }

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x060060F5 RID: 24821 RVA: 0x0001FAD4 File Offset: 0x0001DCD4
		// (set) Token: 0x060060F6 RID: 24822 RVA: 0x0001FADC File Offset: 0x0001DCDC
		public AnimationCurve MainStepEnlargeAnimationCurve { get; private set; }

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060060F7 RID: 24823 RVA: 0x0001FAE5 File Offset: 0x0001DCE5
		// (set) Token: 0x060060F8 RID: 24824 RVA: 0x0001FAED File Offset: 0x0001DCED
		public float MainStepShrinkDuration { get; private set; }

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060060F9 RID: 24825 RVA: 0x0001FAF6 File Offset: 0x0001DCF6
		// (set) Token: 0x060060FA RID: 24826 RVA: 0x0001FAFE File Offset: 0x0001DCFE
		public AnimationCurve MainStepShrinkCurve { get; private set; }

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060060FB RID: 24827 RVA: 0x0001FB07 File Offset: 0x0001DD07
		// (set) Token: 0x060060FC RID: 24828 RVA: 0x0001FB0F File Offset: 0x0001DD0F
		public float ParticlePlayTime { get; private set; }

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060060FD RID: 24829 RVA: 0x0001FB18 File Offset: 0x0001DD18
		// (set) Token: 0x060060FE RID: 24830 RVA: 0x0001FB20 File Offset: 0x0001DD20
		public float SpriteSwapTime { get; private set; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060060FF RID: 24831 RVA: 0x0001FB29 File Offset: 0x0001DD29
		// (set) Token: 0x06006100 RID: 24832 RVA: 0x0001FB31 File Offset: 0x0001DD31
		public float DistanceBetweenMainSteps { get; private set; }

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06006101 RID: 24833 RVA: 0x0001FB3A File Offset: 0x0001DD3A
		// (set) Token: 0x06006102 RID: 24834 RVA: 0x0001FB42 File Offset: 0x0001DD42
		public float ContainerMoveDuration { get; private set; }

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06006103 RID: 24835 RVA: 0x0001FB4B File Offset: 0x0001DD4B
		// (set) Token: 0x06006104 RID: 24836 RVA: 0x0001FB53 File Offset: 0x0001DD53
		public AnimationCurve ContainerMoveEase { get; private set; }

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06006105 RID: 24837 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		// (set) Token: 0x06006106 RID: 24838 RVA: 0x0001FB64 File Offset: 0x0001DD64
		public BroomStreakBannerMainStep MainStepPrefab { get; private set; }

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06006107 RID: 24839 RVA: 0x0001FB6D File Offset: 0x0001DD6D
		// (set) Token: 0x06006108 RID: 24840 RVA: 0x0001FB75 File Offset: 0x0001DD75
		public BroomStreakBannerIntermediateStep IntermediateStepPrefab { get; private set; }

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06006109 RID: 24841 RVA: 0x0001FB7E File Offset: 0x0001DD7E
		// (set) Token: 0x0600610A RID: 24842 RVA: 0x0001FB86 File Offset: 0x0001DD86
		public Sprite MainStepLockedSprite { get; private set; }

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x0600610B RID: 24843 RVA: 0x0001FB8F File Offset: 0x0001DD8F
		// (set) Token: 0x0600610C RID: 24844 RVA: 0x0001FB97 File Offset: 0x0001DD97
		public Sprite MainStepUnlockedSprite { get; private set; }

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x0600610D RID: 24845 RVA: 0x0001FBA0 File Offset: 0x0001DDA0
		// (set) Token: 0x0600610E RID: 24846 RVA: 0x0001FBA8 File Offset: 0x0001DDA8
		public Sprite IntermediateStepLockedSprite { get; private set; }

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x0600610F RID: 24847 RVA: 0x0001FBB1 File Offset: 0x0001DDB1
		// (set) Token: 0x06006110 RID: 24848 RVA: 0x0001FBB9 File Offset: 0x0001DDB9
		public Sprite IntermediateStepUnlockedSprite { get; private set; }

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06006111 RID: 24849 RVA: 0x0001FBC2 File Offset: 0x0001DDC2
		// (set) Token: 0x06006112 RID: 24850 RVA: 0x0001FBCA File Offset: 0x0001DDCA
		public Sprite CheckPointStepLockedSprite { get; private set; }

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06006113 RID: 24851 RVA: 0x0001FBD3 File Offset: 0x0001DDD3
		// (set) Token: 0x06006114 RID: 24852 RVA: 0x0001FBDB File Offset: 0x0001DDDB
		public Sprite CheckPointStepUnlockedSprite { get; private set; }

		// Token: 0x06006115 RID: 24853 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		public Sprite GetChestType(int chestType)
		{
			return null;
		}

		// Token: 0x04003811 RID: 14353
		[SerializeField]
		private List<Sprite> _chestSprites;
	}
}
