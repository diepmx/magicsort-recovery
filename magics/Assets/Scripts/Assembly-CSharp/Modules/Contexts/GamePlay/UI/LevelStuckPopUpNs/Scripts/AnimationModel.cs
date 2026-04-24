using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x0200030D RID: 781
	[Serializable]
	public class AnimationModel
	{
		// Token: 0x040007AD RID: 1965
		public float enterDuration;

		// Token: 0x040007AE RID: 1966
		public float enterDelay;

		// Token: 0x040007AF RID: 1967
		public Ease enterEase;

		// Token: 0x040007B0 RID: 1968
		public float exitDuration;

		// Token: 0x040007B1 RID: 1969
		public float exitDelay;

		// Token: 0x040007B2 RID: 1970
		public Ease exitEase;

		// Token: 0x040007B3 RID: 1971
		public float moveDownDuration;

		// Token: 0x040007B4 RID: 1972
		public float moveDownDelay;

		// Token: 0x040007B5 RID: 1973
		public AnimationCurve moveDownEase;
	}
}
