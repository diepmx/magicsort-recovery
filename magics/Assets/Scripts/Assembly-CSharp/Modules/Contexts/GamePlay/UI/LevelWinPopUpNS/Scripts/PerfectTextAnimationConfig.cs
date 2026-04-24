using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002F3 RID: 755
	[CreateAssetMenu(fileName = "PerfectTextAnimationConfig", menuName = "Configs/PerfectTextAnimationConfig")]
	public class PerfectTextAnimationConfig : ScriptableObject
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00005419 File Offset: 0x00003619
		public float EntranceDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00005420 File Offset: 0x00003620
		public float InitialScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00005427 File Offset: 0x00003627
		public float LastScale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0000542E File Offset: 0x0000362E
		public float DurationBetween
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00005435 File Offset: 0x00003635
		public AnimationCurve AnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040006E5 RID: 1765
		[SerializeField]
		private float _entranceDuration;

		// Token: 0x040006E6 RID: 1766
		[SerializeField]
		private float _initialScale;

		// Token: 0x040006E7 RID: 1767
		[SerializeField]
		private float _lastScale;

		// Token: 0x040006E8 RID: 1768
		[SerializeField]
		private float _durationBetween;

		// Token: 0x040006E9 RID: 1769
		[SerializeField]
		private AnimationCurve _animationCurve;
	}
}
