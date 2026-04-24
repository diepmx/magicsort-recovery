using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050B RID: 1291
	[CreateAssetMenu(fileName = "TowerWinStreakAreYouSureAnimationConfig", menuName = "Configs/TowerWinStreakAreYouSureAnimationConfig")]
	public class TowerWinStreakAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002623 RID: 9763 RVA: 0x0000CDC5 File Offset: 0x0000AFC5
		// (set) Token: 0x06002624 RID: 9764 RVA: 0x0000CDCD File Offset: 0x0000AFCD
		public AnimationCurve MoveCurve { get; private set; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x0000CDD6 File Offset: 0x0000AFD6
		// (set) Token: 0x06002626 RID: 9766 RVA: 0x0000CDDE File Offset: 0x0000AFDE
		public float MoveDuration { get; private set; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x0000CDE7 File Offset: 0x0000AFE7
		// (set) Token: 0x06002628 RID: 9768 RVA: 0x0000CDEF File Offset: 0x0000AFEF
		public float CatTargetY { get; private set; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		// (set) Token: 0x0600262A RID: 9770 RVA: 0x0000CE00 File Offset: 0x0000B000
		public float BroomDownMultiplier { get; private set; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x0000CE09 File Offset: 0x0000B009
		// (set) Token: 0x0600262C RID: 9772 RVA: 0x0000CE11 File Offset: 0x0000B011
		public float BroomMoveDuration { get; private set; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x0000CE1A File Offset: 0x0000B01A
		// (set) Token: 0x0600262E RID: 9774 RVA: 0x0000CE22 File Offset: 0x0000B022
		public AnimationCurve BroomMoveCurve { get; private set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x0000CE2B File Offset: 0x0000B02B
		// (set) Token: 0x06002630 RID: 9776 RVA: 0x0000CE33 File Offset: 0x0000B033
		public float BroomTweenTime { get; private set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0000CE3C File Offset: 0x0000B03C
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x0000CE44 File Offset: 0x0000B044
		public float MoveTweenTime { get; private set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x0000CE4D File Offset: 0x0000B04D
		// (set) Token: 0x06002634 RID: 9780 RVA: 0x0000CE55 File Offset: 0x0000B055
		public float TotalTweenTime { get; private set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x0000CE5E File Offset: 0x0000B05E
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x0000CE66 File Offset: 0x0000B066
		public float SmokeParticleTime { get; private set; }
	}
}
