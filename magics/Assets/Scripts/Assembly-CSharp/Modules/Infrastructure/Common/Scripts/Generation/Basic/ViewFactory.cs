using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Generation.Basic
{
	// Token: 0x020002CB RID: 715
	public abstract class ViewFactory<T> : ScriptableObject, IFactory<T>, IInitializable, IDisposable
	{
		// Token: 0x06000CE4 RID: 3300 RVA: 0x000050C6 File Offset: 0x000032C6
		public void Initialize()
		{
		}

		// Token: 0x06000CE5 RID: 3301
		public abstract void Dispose();

		// Token: 0x06000CE6 RID: 3302
		public abstract T Get(int id);

		// Token: 0x06000CE7 RID: 3303
		public abstract void Return(T id);

		// Token: 0x04000608 RID: 1544
		[SerializeField]
		private FactoryPrefab[] _factoryPrefabs;

		// Token: 0x04000609 RID: 1545
		protected Dictionary<int, IPool<T>> _pools;
	}
}
