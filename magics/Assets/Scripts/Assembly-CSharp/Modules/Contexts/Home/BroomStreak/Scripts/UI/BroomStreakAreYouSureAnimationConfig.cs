using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B04 RID: 2820
	[CreateAssetMenu(fileName = "BroomStreakAreYouSureAnimationConfig", menuName = "Configs/BroomStreakAreYouSureAnimationConfig")]
	public class BroomStreakAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x060060A6 RID: 24742 RVA: 0x0001F854 File Offset: 0x0001DA54
		// (set) Token: 0x060060A7 RID: 24743 RVA: 0x0001F85C File Offset: 0x0001DA5C
		public AnimationCurve MoveCurve { get; private set; }

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x060060A8 RID: 24744 RVA: 0x0001F865 File Offset: 0x0001DA65
		// (set) Token: 0x060060A9 RID: 24745 RVA: 0x0001F86D File Offset: 0x0001DA6D
		public float MoveDuration { get; private set; }

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x060060AA RID: 24746 RVA: 0x0001F876 File Offset: 0x0001DA76
		// (set) Token: 0x060060AB RID: 24747 RVA: 0x0001F87E File Offset: 0x0001DA7E
		public float CatTargetY { get; private set; }

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x060060AC RID: 24748 RVA: 0x0001F887 File Offset: 0x0001DA87
		// (set) Token: 0x060060AD RID: 24749 RVA: 0x0001F88F File Offset: 0x0001DA8F
		public float BroomDownMultiplier { get; private set; }

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x060060AE RID: 24750 RVA: 0x0001F898 File Offset: 0x0001DA98
		// (set) Token: 0x060060AF RID: 24751 RVA: 0x0001F8A0 File Offset: 0x0001DAA0
		public float BroomMoveDuration { get; private set; }

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x060060B0 RID: 24752 RVA: 0x0001F8A9 File Offset: 0x0001DAA9
		// (set) Token: 0x060060B1 RID: 24753 RVA: 0x0001F8B1 File Offset: 0x0001DAB1
		public AnimationCurve BroomMoveCurve { get; private set; }

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x060060B2 RID: 24754 RVA: 0x0001F8BA File Offset: 0x0001DABA
		// (set) Token: 0x060060B3 RID: 24755 RVA: 0x0001F8C2 File Offset: 0x0001DAC2
		public float BroomTweenTime { get; private set; }

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x060060B4 RID: 24756 RVA: 0x0001F8CB File Offset: 0x0001DACB
		// (set) Token: 0x060060B5 RID: 24757 RVA: 0x0001F8D3 File Offset: 0x0001DAD3
		public float MoveTweenTime { get; private set; }

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x060060B6 RID: 24758 RVA: 0x0001F8DC File Offset: 0x0001DADC
		// (set) Token: 0x060060B7 RID: 24759 RVA: 0x0001F8E4 File Offset: 0x0001DAE4
		public float TotalTweenTime { get; private set; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x060060B8 RID: 24760 RVA: 0x0001F8ED File Offset: 0x0001DAED
		// (set) Token: 0x060060B9 RID: 24761 RVA: 0x0001F8F5 File Offset: 0x0001DAF5
		public float SmokeParticleTime { get; private set; }
	}
}
