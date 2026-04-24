using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006FC RID: 1788
	[CreateAssetMenu(fileName = "NavigationBarAnimationConfig", menuName = "Configs/NavigationBarAnimationConfig")]
	public class NavigationBarAnimationConfig : ScriptableObject
	{
		// Token: 0x04001FCE RID: 8142
		public float tabAnimationDuration;

		// Token: 0x04001FCF RID: 8143
		public float lineAnimationDuration;

		// Token: 0x04001FD0 RID: 8144
		public float selectedIconMoveDuration;

		// Token: 0x04001FD1 RID: 8145
		public float iconMoveDuration;

		// Token: 0x04001FD2 RID: 8146
		public float selectedIconScaleAmount;

		// Token: 0x04001FD3 RID: 8147
		public float selectedIconScaleDuration;

		// Token: 0x04001FD4 RID: 8148
		public AnimationCurve selectedIconScaleEase;

		// Token: 0x04001FD5 RID: 8149
		public float oldIconScaleDuration;

		// Token: 0x04001FD6 RID: 8150
		public float oldIconMoveDuration;

		// Token: 0x04001FD7 RID: 8151
		public Ease oldIconScaleEase;
	}
}
