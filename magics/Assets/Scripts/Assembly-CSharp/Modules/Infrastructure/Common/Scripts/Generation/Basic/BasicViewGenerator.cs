using System;
using Modules.Infrastructure.Common.Scripts.Pool;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Generation.Basic
{
	// Token: 0x020002CA RID: 714
	public class BasicViewGenerator<T> : IGenerator<T>
	{
		// Token: 0x06000CE2 RID: 3298 RVA: 0x000050BE File Offset: 0x000032BE
		public BasicViewGenerator(GameObject prefab)
		{
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00028294 File Offset: 0x00026494
		public T Generate()
		{
			return default(T);
		}

		// Token: 0x04000607 RID: 1543
		private GameObject _prefab;
	}
}
