using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000175 RID: 373
	[CreateAssetMenu(fileName = "InertialMovementConfig", menuName = "Configs/InertialMovementConfig")]
	public class InertialMovementConfig : ScriptableObject
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00004030 File Offset: 0x00002230
		public float DecreaseRatio
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00004037 File Offset: 0x00002237
		public float StopThreshold
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0000403E File Offset: 0x0000223E
		public float RubberBack
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00004045 File Offset: 0x00002245
		public float MaxScrollSpeed
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x040004BF RID: 1215
		[SerializeField]
		private float _decreaseRatio;

		// Token: 0x040004C0 RID: 1216
		[SerializeField]
		private float _stopThreshold;

		// Token: 0x040004C1 RID: 1217
		[SerializeField]
		private float _rubberBack;

		// Token: 0x040004C2 RID: 1218
		[SerializeField]
		private float _maxScrollSpeed;
	}
}
