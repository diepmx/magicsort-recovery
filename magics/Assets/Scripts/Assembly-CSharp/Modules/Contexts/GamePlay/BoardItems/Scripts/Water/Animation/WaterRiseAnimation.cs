using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation
{
	// Token: 0x020003DB RID: 987
	public abstract class WaterRiseAnimation : MonoBehaviour, IDisposable
	{
		// Token: 0x0600168C RID: 5772
		public abstract Tween PlayRise(int previousHeight, int newTargetHeight, int distanceToBottomOfTheBottle, float yPosition, bool isForGenerator, int variant, Action onComplete);

		// Token: 0x0600168D RID: 5773
		public abstract void Dispose();
	}
}
