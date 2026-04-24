using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common
{
	// Token: 0x02000419 RID: 1049
	public static class TransformExtension
	{
		// Token: 0x0600198D RID: 6541 RVA: 0x00008BFD File Offset: 0x00006DFD
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(this ITransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00008C00 File Offset: 0x00006E00
		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(this ITransform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			return null;
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00008C03 File Offset: 0x00006E03
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOScale(this ITransform target, Vector3 endValue, float duration)
		{
			return null;
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00008C06 File Offset: 0x00006E06
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOScale(this ITransform target, float endValue, float duration)
		{
			return null;
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00008C09 File Offset: 0x00006E09
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOSizeDelta(this SpriteRenderer target, Vector3 endValue, float duration)
		{
			return null;
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00008C0C File Offset: 0x00006E0C
		public static TweenerCore<Vector3, Vector3, VectorOptions> DOLocalMove(this ITransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			return null;
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00008C0F File Offset: 0x00006E0F
		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLocalRotate(this ITransform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			return null;
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00008C12 File Offset: 0x00006E12
		public static TweenerCore<Vector3, Path, PathOptions> DOPath(this ITransform target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = null)
		{
			return null;
		}
	}
}
