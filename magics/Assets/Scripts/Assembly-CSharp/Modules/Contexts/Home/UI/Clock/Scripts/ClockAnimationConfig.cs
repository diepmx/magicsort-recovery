using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Clock.Scripts
{
	// Token: 0x02000715 RID: 1813
	[CreateAssetMenu(fileName = "ClockAnimationConfig", menuName = "Configs/ClockAnimationConfig", order = 1)]
	public class ClockAnimationConfig : ScriptableObject
	{
		// Token: 0x04002071 RID: 8305
		[SerializeField]
		public float RotationDuration;

		// Token: 0x04002072 RID: 8306
		[SerializeField]
		public Vector3 RotationAxis;

		// Token: 0x04002073 RID: 8307
		[SerializeField]
		public Ease RotationEase;
	}
}
