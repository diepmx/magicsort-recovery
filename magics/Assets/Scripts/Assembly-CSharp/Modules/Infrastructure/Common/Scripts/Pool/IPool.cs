using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002A8 RID: 680
	public interface IPool<T>
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000C20 RID: 3104
		List<T> PooledObjects { get; }

		// Token: 0x06000C21 RID: 3105
		T Get();

		// Token: 0x06000C22 RID: 3106
		void Return(T pooled);

		// Token: 0x06000C23 RID: 3107
		void Clear();
	}
}
