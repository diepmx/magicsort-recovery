using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ToggleNS
{
	// Token: 0x0200016C RID: 364
	[CreateAssetMenu(fileName = "RadioToggleAnimationConfig", menuName = "Configs/RadioToggleAnimationConfig")]
	public class RadioToggleAnimationConfig : ScriptableObject
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00003F4E File Offset: 0x0000214E
		public float AnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00003F55 File Offset: 0x00002155
		public AnimationCurve AnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000496 RID: 1174
		[SerializeField]
		private float animationDuration;

		// Token: 0x04000497 RID: 1175
		[SerializeField]
		private AnimationCurve animationCurve;
	}
}
