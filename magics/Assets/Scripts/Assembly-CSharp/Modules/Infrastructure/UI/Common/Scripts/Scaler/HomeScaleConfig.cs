using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scaler
{
	// Token: 0x02000181 RID: 385
	[CreateAssetMenu(fileName = "HomeScaleConfig", menuName = "Configs/HomeScaleConfig")]
	public class HomeScaleConfig : ScriptableObject
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000041BA File Offset: 0x000023BA
		public float SmallScreenScaleLimit
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x000041C1 File Offset: 0x000023C1
		public float MinimumScaleRatio
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x000041C8 File Offset: 0x000023C8
		public float CameraSizeForSmallScreen
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000507 RID: 1287
		[SerializeField]
		private float smallScreenScaleLimit;

		// Token: 0x04000508 RID: 1288
		[SerializeField]
		private float minimumScaleRatio;

		// Token: 0x04000509 RID: 1289
		[SerializeField]
		private float cameraSizeForSmallScreen;
	}
}
