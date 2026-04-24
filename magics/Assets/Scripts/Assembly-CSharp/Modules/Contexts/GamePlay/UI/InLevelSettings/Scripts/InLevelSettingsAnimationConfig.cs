using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000301 RID: 769
	[CreateAssetMenu(fileName = "InLevelSettingsAnimationConfig", menuName = "Configs/InLevelSettingsAnimationConfig")]
	public class InLevelSettingsAnimationConfig : ScriptableObject
	{
		// Token: 0x0400071B RID: 1819
		public float AnimationDuration;

		// Token: 0x0400071C RID: 1820
		public float DelayBetweenButtons;

		// Token: 0x0400071D RID: 1821
		public AnimationCurve AnimationCurve;

		// Token: 0x0400071E RID: 1822
		public float SettingsButtonSpinDuration;

		// Token: 0x0400071F RID: 1823
		public AnimationCurve SettingsButtonSpinAnimationCurve;

		// Token: 0x04000720 RID: 1824
		public Vector3 SpinRotation;

		// Token: 0x04000721 RID: 1825
		public Vector3 SettingsButtonHiddenPositionOffset;
	}
}
