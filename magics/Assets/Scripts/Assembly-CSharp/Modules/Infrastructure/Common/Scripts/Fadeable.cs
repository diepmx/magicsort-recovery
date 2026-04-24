using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B3 RID: 435
	public abstract class Fadeable : MonoBehaviour
	{
		// Token: 0x06000AAB RID: 2731
		public abstract void SetFadeInstantly(float alpha);

		// Token: 0x06000AAC RID: 2732
		public abstract Tween GetFadeTween(FloatOptions floatOptions);
	}
}
