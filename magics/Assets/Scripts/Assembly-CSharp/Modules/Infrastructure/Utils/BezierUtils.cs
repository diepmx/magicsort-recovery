using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000AC RID: 172
	public static class BezierUtils
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x000030B7 File Offset: 0x000012B7
		public static Vector3[] Get2NodeBezierPathControlPointsAnchoredX(Vector3 startPosition, Vector3 endPosition, float heightOffset)
		{
			return null;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000030BA File Offset: 0x000012BA
		public static Vector3[] Get2NodeBezierControlPointsXYConfigurable(Vector3 startPosition, Vector3 endPosition, Vector3 aOffset, Vector3 bOffset)
		{
			return null;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000030BD File Offset: 0x000012BD
		public static float GetBezierPathLength(Vector3[] path, int segments = 20)
		{
			return 0f;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002797C File Offset: 0x00025B7C
		public static Vector3 GetBezierPointAtTime(Vector3[] path, float t)
		{
			return default(Vector3);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000030C4 File Offset: 0x000012C4
		public static Tween DOVectorJump(this Transform transform, Vector3 endValue, Vector3 upVector, float jumpheight, float duration)
		{
			return null;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00027994 File Offset: 0x00025B94
		private static Vector3 CalcJumpVector(Vector3 from, Vector3 to, float time, Vector3 upVector, float jumpheight)
		{
			return default(Vector3);
		}
	}
}
