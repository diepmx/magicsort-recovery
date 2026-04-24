using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B7 RID: 439
	public static class RandomUtil
	{
		// Token: 0x06000AC4 RID: 2756 RVA: 0x00004602 File Offset: 0x00002802
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Init()
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00004604 File Offset: 0x00002804
		public static int GetRandomIndex(List<float> weights)
		{
			return 0;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x000280B4 File Offset: 0x000262B4
		public static T GetRandom<T>(this List<T> list)
		{
			return default(T);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00004607 File Offset: 0x00002807
		public static double GetRandom()
		{
			return 0.0;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00004612 File Offset: 0x00002812
		public static int GetRandomFromTo(int from, int to)
		{
			return 0;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000280CC File Offset: 0x000262CC
		public static T GetRandomIdByProbabilities<T>(Dictionary<T, float> itemProbabilities)
		{
			return default(T);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00004615 File Offset: 0x00002815
		public static void Shuffle<T>(List<T> array)
		{
		}

		// Token: 0x040005A7 RID: 1447
		private static readonly System.Random _random;
	}
}
