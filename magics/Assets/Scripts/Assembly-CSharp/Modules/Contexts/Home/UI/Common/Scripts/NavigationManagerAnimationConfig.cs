using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006FD RID: 1789
	[CreateAssetMenu(fileName = "NavigationManagerAnimationConfig", menuName = "Configs/NavigationManagerAnimationConfig")]
	public class NavigationManagerAnimationConfig : ScriptableObject
	{
		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06003847 RID: 14407 RVA: 0x00012A74 File Offset: 0x00010C74
		// (set) Token: 0x06003848 RID: 14408 RVA: 0x00012A7C File Offset: 0x00010C7C
		public Vector3 PunchScale { get; private set; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06003849 RID: 14409 RVA: 0x00012A85 File Offset: 0x00010C85
		// (set) Token: 0x0600384A RID: 14410 RVA: 0x00012A8D File Offset: 0x00010C8D
		public float PunchDuration { get; private set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x0600384B RID: 14411 RVA: 0x00012A96 File Offset: 0x00010C96
		// (set) Token: 0x0600384C RID: 14412 RVA: 0x00012A9E File Offset: 0x00010C9E
		public int PunchVibrato { get; private set; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x0600384D RID: 14413 RVA: 0x00012AA7 File Offset: 0x00010CA7
		// (set) Token: 0x0600384E RID: 14414 RVA: 0x00012AAF File Offset: 0x00010CAF
		public float PunchElasticity { get; private set; }

		// Token: 0x04001FD8 RID: 8152
		[SerializeField]
		public AnimationCurve selectedIconScaleAnimationCurve;

		// Token: 0x04001FD9 RID: 8153
		[SerializeField]
		public float selectedIconScaleDuration;

		// Token: 0x04001FDA RID: 8154
		[SerializeField]
		public float swipeDuration;

		// Token: 0x04001FDB RID: 8155
		[SerializeField]
		public AnimationCurve swipeAnimationCurve;
	}
}
