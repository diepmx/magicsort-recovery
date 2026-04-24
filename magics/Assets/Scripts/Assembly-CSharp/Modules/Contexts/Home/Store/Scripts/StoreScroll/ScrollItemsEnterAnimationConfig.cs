using System;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x02000640 RID: 1600
	[CreateAssetMenu(fileName = "ScrollItemsEnterAnimationConfig", menuName = "Configs/ScrollItemsEnterAnimationConfig", order = 1)]
	public class ScrollItemsEnterAnimationConfig : ScriptableObject
	{
		// Token: 0x04001B3B RID: 6971
		public float overshootDistance;

		// Token: 0x04001B3C RID: 6972
		public float enterDuration;

		// Token: 0x04001B3D RID: 6973
		public AnimationCurve enterCurve;

		// Token: 0x04001B3E RID: 6974
		public float delayBetweenItems;
	}
}
