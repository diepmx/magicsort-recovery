using System;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000B2 RID: 178
	public static class LineUtils
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x000279DC File Offset: 0x00025BDC
		public static ValueTuple<Vector3, Vector3> RotateAround(Vector3 a, Vector3 b, Vector3 around, float angleDegrees)
		{
			return default(ValueTuple<Vector3, Vector3>);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00003112 File Offset: 0x00001312
		public static void Swap<T>(ref T lhs, ref T rhs)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00003114 File Offset: 0x00001314
		public static bool Approximately(float a, float b, float tolerance = 1E-05f)
		{
			return false;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00003117 File Offset: 0x00001317
		public static float CrossProduct2D(Vector2 a, Vector2 b)
		{
			return 0f;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000311E File Offset: 0x0000131E
		public static bool TryLineLineIntersection(Vector2 p1start, Vector2 p1end, Vector2 p2start, Vector2 p2end, out Vector2 intersection)
		{
			intersection = default(Vector2);
			return false;
		}
	}
}
