using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002AC RID: 684
	public class Pool<T> : IPool<T>
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00004EA2 File Offset: 0x000030A2
		public List<T> PooledObjects { get; }

		// Token: 0x06000C2D RID: 3117 RVA: 0x00004EAA File Offset: 0x000030AA
		public Pool(IGenerator<T> generator, int initialSize)
		{
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00004EB2 File Offset: 0x000030B2
		public void Return(T pooled)
		{
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x000281A4 File Offset: 0x000263A4
		public T Get()
		{
			return default(T);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000281BC File Offset: 0x000263BC
		private T CreateNew()
		{
			return default(T);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000281D4 File Offset: 0x000263D4
		private T GetFromPool()
		{
			return default(T);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00004EB4 File Offset: 0x000030B4
		public virtual void Clear()
		{
		}

		// Token: 0x040005CC RID: 1484
		private readonly IGenerator<T> _generator;
	}
}
