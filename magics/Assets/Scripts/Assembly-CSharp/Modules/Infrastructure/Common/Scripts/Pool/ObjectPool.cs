using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002A9 RID: 681
	public class ObjectPool<T> : IPool<T> where T : new()
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00004E7E File Offset: 0x0000307E
		public List<T> PooledObjects
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00004E81 File Offset: 0x00003081
		public ObjectPool(int size)
		{
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0002818C File Offset: 0x0002638C
		public T Get()
		{
			return default(T);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00004E89 File Offset: 0x00003089
		public void Return(T pooled)
		{
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00004E8B File Offset: 0x0000308B
		public void Clear()
		{
		}

		// Token: 0x040005CA RID: 1482
		private readonly Stack<T> _objects;
	}
}
