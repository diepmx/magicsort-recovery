using System;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001C3 RID: 451
	public static class Vector3Utils
	{
		// Token: 0x06000AF6 RID: 2806 RVA: 0x000046BF File Offset: 0x000028BF
		public static float GetDistanceToTargetPosition(Vector3 currentPosition, Vector3 startPosition, Vector3 targetPosition)
		{
			return 0f;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000046C6 File Offset: 0x000028C6
		public static bool WillArriveToTheTarget(Vector3 position, Vector3 previousPosition, Vector3 targetPosition)
		{
			return false;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000046C9 File Offset: 0x000028C9
		public static bool WillArriveToTheTarget(float position, float previousPosition, float targetPosition)
		{
			return false;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000046CC File Offset: 0x000028CC
		public static bool HasDirectionChanged(Vector3 initialDirection, Vector3 currentDirection)
		{
			return false;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x000046CF File Offset: 0x000028CF
		public static bool LineSegmentsIntersect(Vector2 p1, Vector2 q1, Vector2 p2, Vector2 q2)
		{
			return false;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x000046D2 File Offset: 0x000028D2
		private static int Orientation(Vector2 p, Vector2 q, Vector2 r)
		{
			return 0;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x000046D5 File Offset: 0x000028D5
		private static bool OnSegment(Vector2 p, Vector2 q, Vector2 r)
		{
			return false;
		}
	}
}
