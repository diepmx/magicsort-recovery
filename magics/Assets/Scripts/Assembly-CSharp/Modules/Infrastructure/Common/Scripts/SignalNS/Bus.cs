using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.SignalNS
{
	// Token: 0x020001C6 RID: 454
	public class Bus
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x00028144 File Offset: 0x00026344
		public T Get<T>() where T : ISignal, new()
		{
			return default(T);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0000471E File Offset: 0x0000291E
		private ISignal Bind(Type signalType)
		{
			return null;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00004721 File Offset: 0x00002921
		private ISignal Bind<T>() where T : ISignal, new()
		{
			return null;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00004724 File Offset: 0x00002924
		private ISignal GetSignalByHash(string signalHash)
		{
			return null;
		}

		// Token: 0x040005BB RID: 1467
		private readonly Dictionary<Type, ISignal> _signals;
	}
}
