using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Touch
{
	// Token: 0x02000165 RID: 357
	[CreateAssetMenu(fileName = "TouchAnimationConfig", menuName = "Configs/TouchAnimationConfig")]
	public class TouchAnimationConfig : ScriptableObject
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x00003EB7 File Offset: 0x000020B7
		public AnimationCurve TouchDownAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00027E8C File Offset: 0x0002608C
		public Vector3 TouchDownAnimationScale
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x00003EBA File Offset: 0x000020BA
		public float TouchDownAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0400047E RID: 1150
		[SerializeField]
		private AnimationCurve _touchDownAnimationCurve;

		// Token: 0x0400047F RID: 1151
		[SerializeField]
		private Vector3 _touchDownAnimationScale;

		// Token: 0x04000480 RID: 1152
		[SerializeField]
		private float _touchDownAnimationDuration;
	}
}
