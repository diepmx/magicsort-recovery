using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000730 RID: 1840
	[CreateAssetMenu(fileName = "ProfilePopupAnimationConfig", menuName = "Configs/ProfilePopupAnimationConfig")]
	public class ProfilePopupAnimationConfig : ScriptableObject
	{
		// Token: 0x040020F8 RID: 8440
		public float duration;

		// Token: 0x040020F9 RID: 8441
		public int animationEndDelay;

		// Token: 0x040020FA RID: 8442
		public Ease ease;
	}
}
