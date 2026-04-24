using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.Service
{
	// Token: 0x020000ED RID: 237
	public interface IRestartableService : IService, IInitializable, IDisposable
	{
	}
}
