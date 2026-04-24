using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050D RID: 1293
	[CreateAssetMenu(fileName = "TowerWinStreakBannerConfig", menuName = "Configs/TowerWinStreakBannerConfig")]
	public class TowerWinStreakBannerConfig : ScriptableObject
	{
		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x0000CE8B File Offset: 0x0000B08B
		// (set) Token: 0x0600263F RID: 9791 RVA: 0x0000CE93 File Offset: 0x0000B093
		public AnimationCurve CatMoveCurve { get; private set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x0000CE9C File Offset: 0x0000B09C
		// (set) Token: 0x06002641 RID: 9793 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		public float CatMoveDuration { get; private set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x0000CEAD File Offset: 0x0000B0AD
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x0000CEB5 File Offset: 0x0000B0B5
		public Vector3 CatPrepareOffset { get; private set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x0000CEBE File Offset: 0x0000B0BE
		// (set) Token: 0x06002645 RID: 9797 RVA: 0x0000CEC6 File Offset: 0x0000B0C6
		public float CatPrepareDuration { get; private set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x0000CECF File Offset: 0x0000B0CF
		// (set) Token: 0x06002647 RID: 9799 RVA: 0x0000CED7 File Offset: 0x0000B0D7
		public AnimationCurve CatPrepareCurve { get; private set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		// (set) Token: 0x06002649 RID: 9801 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		public float CatTiltRotationZ { get; private set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x0000CEF1 File Offset: 0x0000B0F1
		// (set) Token: 0x0600264B RID: 9803 RVA: 0x0000CEF9 File Offset: 0x0000B0F9
		public float CatStartTiltDuration { get; private set; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x0000CF02 File Offset: 0x0000B102
		// (set) Token: 0x0600264D RID: 9805 RVA: 0x0000CF0A File Offset: 0x0000B10A
		public float CatStopTiltDuration { get; private set; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x0000CF13 File Offset: 0x0000B113
		// (set) Token: 0x0600264F RID: 9807 RVA: 0x0000CF1B File Offset: 0x0000B11B
		public AnimationCurve CatStartTiltCurve { get; private set; }

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x0000CF24 File Offset: 0x0000B124
		// (set) Token: 0x06002651 RID: 9809 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public AnimationCurve CatStopTiltCurve { get; private set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0000CF35 File Offset: 0x0000B135
		// (set) Token: 0x06002653 RID: 9811 RVA: 0x0000CF3D File Offset: 0x0000B13D
		public float CatStopTiltStartTime { get; private set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x0000CF46 File Offset: 0x0000B146
		// (set) Token: 0x06002655 RID: 9813 RVA: 0x0000CF4E File Offset: 0x0000B14E
		public Vector3 CatPathMiddleOffset { get; private set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x0000CF57 File Offset: 0x0000B157
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x0000CF5F File Offset: 0x0000B15F
		public float CatPathEndOffset { get; private set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x0000CF68 File Offset: 0x0000B168
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x0000CF70 File Offset: 0x0000B170
		public float CatYOffsetInPath { get; private set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x0000CF79 File Offset: 0x0000B179
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x0000CF81 File Offset: 0x0000B181
		public float IncreaseAnimDelay { get; set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x0000CF8A File Offset: 0x0000B18A
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x0000CF92 File Offset: 0x0000B192
		public float RevealMainStepTime { get; private set; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x0000CF9B File Offset: 0x0000B19B
		// (set) Token: 0x0600265F RID: 9823 RVA: 0x0000CFA3 File Offset: 0x0000B1A3
		public float TickScaleDuration { get; private set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x0000CFAC File Offset: 0x0000B1AC
		// (set) Token: 0x06002661 RID: 9825 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public float TickStartTime { get; private set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x0000CFBD File Offset: 0x0000B1BD
		// (set) Token: 0x06002663 RID: 9827 RVA: 0x0000CFC5 File Offset: 0x0000B1C5
		public AnimationCurve TickScaleCurve { get; private set; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x0000CFCE File Offset: 0x0000B1CE
		// (set) Token: 0x06002665 RID: 9829 RVA: 0x0000CFD6 File Offset: 0x0000B1D6
		public Vector3 TickSpriteEndScale { get; private set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x0000CFDF File Offset: 0x0000B1DF
		// (set) Token: 0x06002667 RID: 9831 RVA: 0x0000CFE7 File Offset: 0x0000B1E7
		public Vector3 TickSpriteStartScale { get; private set; }

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x0000CFF0 File Offset: 0x0000B1F0
		// (set) Token: 0x06002669 RID: 9833 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		public Vector3 MainStepEnlargeScale { get; private set; }

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x0000D001 File Offset: 0x0000B201
		// (set) Token: 0x0600266B RID: 9835 RVA: 0x0000D009 File Offset: 0x0000B209
		public float MainStepEnlargeStartTime { get; private set; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600266C RID: 9836 RVA: 0x0000D012 File Offset: 0x0000B212
		// (set) Token: 0x0600266D RID: 9837 RVA: 0x0000D01A File Offset: 0x0000B21A
		public float MainStepEnlargeDuration { get; private set; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x0000D023 File Offset: 0x0000B223
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x0000D02B File Offset: 0x0000B22B
		public AnimationCurve MainStepEnlargeAnimationCurve { get; private set; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0000D034 File Offset: 0x0000B234
		// (set) Token: 0x06002671 RID: 9841 RVA: 0x0000D03C File Offset: 0x0000B23C
		public float MainStepShrinkDuration { get; private set; }

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0000D045 File Offset: 0x0000B245
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x0000D04D File Offset: 0x0000B24D
		public AnimationCurve MainStepShrinkCurve { get; private set; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x0000D056 File Offset: 0x0000B256
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x0000D05E File Offset: 0x0000B25E
		public float ParticlePlayTime { get; private set; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x0000D067 File Offset: 0x0000B267
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x0000D06F File Offset: 0x0000B26F
		public float SpriteSwapTime { get; private set; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x0000D078 File Offset: 0x0000B278
		// (set) Token: 0x06002679 RID: 9849 RVA: 0x0000D080 File Offset: 0x0000B280
		public float DistanceBetweenMainSteps { get; private set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x0000D089 File Offset: 0x0000B289
		// (set) Token: 0x0600267B RID: 9851 RVA: 0x0000D091 File Offset: 0x0000B291
		public float ContainerMoveDuration { get; private set; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x0000D09A File Offset: 0x0000B29A
		// (set) Token: 0x0600267D RID: 9853 RVA: 0x0000D0A2 File Offset: 0x0000B2A2
		public AnimationCurve ContainerMoveEase { get; private set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x0000D0AB File Offset: 0x0000B2AB
		// (set) Token: 0x0600267F RID: 9855 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
		public TowerWinStreakBannerMainStep MainStepPrefab { get; private set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		// (set) Token: 0x06002681 RID: 9857 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		public TowerWinStreakBannerIntermediateStep IntermediateStepPrefab { get; private set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x0000D0CD File Offset: 0x0000B2CD
		// (set) Token: 0x06002683 RID: 9859 RVA: 0x0000D0D5 File Offset: 0x0000B2D5
		public Sprite MainStepLockedSprite { get; private set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x0000D0DE File Offset: 0x0000B2DE
		// (set) Token: 0x06002685 RID: 9861 RVA: 0x0000D0E6 File Offset: 0x0000B2E6
		public Sprite MainStepUnlockedSprite { get; private set; }

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x0000D0EF File Offset: 0x0000B2EF
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x0000D0F7 File Offset: 0x0000B2F7
		public Sprite IntermediateStepLockedSprite { get; private set; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002688 RID: 9864 RVA: 0x0000D100 File Offset: 0x0000B300
		// (set) Token: 0x06002689 RID: 9865 RVA: 0x0000D108 File Offset: 0x0000B308
		public Sprite IntermediateStepUnlockedSprite { get; private set; }

		// Token: 0x0600268A RID: 9866 RVA: 0x0000D111 File Offset: 0x0000B311
		public Sprite GetChestType(int chestType)
		{
			return null;
		}

		// Token: 0x0400149F RID: 5279
		[SerializeField]
		private List<Sprite> _chestSprites;
	}
}
