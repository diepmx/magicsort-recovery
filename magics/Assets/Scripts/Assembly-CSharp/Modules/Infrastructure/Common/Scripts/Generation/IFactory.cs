using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.Common.Scripts.Generation
{
	// Token: 0x020002C7 RID: 711
	public interface IFactory<T> : IInitializable, IDisposable
	{
		// Token: 0x06000CD4 RID: 3284
		T Get(int id);

		// Token: 0x06000CD5 RID: 3285
		void Return(T id);
	}
}
