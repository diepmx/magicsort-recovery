using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002F9 RID: 761
	[CreateAssetMenu(fileName = "HeartBeatAnimationConfig", menuName = "Configs/HeartBeatAnimationConfig")]
	public class HeartBeatAnimationConfig : ScriptableObject
	{
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x000054AA File Offset: 0x000036AA
		public float HeartBeatDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x000054B1 File Offset: 0x000036B1
		public AnimationCurve HeartBeatCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x000054B4 File Offset: 0x000036B4
		public float MinScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x000054BB File Offset: 0x000036BB
		public float MaxScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x000054C2 File Offset: 0x000036C2
		public float HeartIdleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000701 RID: 1793
		[SerializeField]
		private float _heartBeatDuration;

		// Token: 0x04000702 RID: 1794
		[SerializeField]
		private float _heartIdleDuration;

		// Token: 0x04000703 RID: 1795
		[SerializeField]
		private float _minScale;

		// Token: 0x04000704 RID: 1796
		[SerializeField]
		private float _maxScale;

		// Token: 0x04000705 RID: 1797
		[SerializeField]
		private AnimationCurve _heartBeatCurve;
	}
}
