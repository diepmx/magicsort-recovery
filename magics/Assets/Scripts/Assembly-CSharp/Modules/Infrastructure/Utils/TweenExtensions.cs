using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000BF RID: 191
	public static class TweenExtensions
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x00003225 File Offset: 0x00001425
		public static Task AsTask(this Tween tween)
		{
			return null;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00003228 File Offset: 0x00001428
		public static Task AsyncWaitForCompletionWithCancellationToken(this Tween t, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000322B File Offset: 0x0000142B
		public static void CompleteActiveTween(this Tween t)
		{
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000322D File Offset: 0x0000142D
		public static TweenerCore<Vector2, Vector2, VectorOptions> DoSize(this SpriteRenderer target, Vector2 endValue, float duration)
		{
			return null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00003230 File Offset: 0x00001430
		public static TweenerCore<Vector2, Vector2, VectorOptions> DoSizeY(this SpriteRenderer target, float endValue, float duration)
		{
			return null;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00003233 File Offset: 0x00001433
		public static TweenerCore<Vector2, Vector2, VectorOptions> DoSizeX(this SpriteRenderer target, float endValue, float duration)
		{
			return null;
		}
	}
}
