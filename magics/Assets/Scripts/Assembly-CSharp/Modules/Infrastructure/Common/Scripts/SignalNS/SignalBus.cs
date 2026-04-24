using System;

namespace Modules.Infrastructure.Common.Scripts.SignalNS
{
	// Token: 0x020001CE RID: 462
	public static class SignalBus
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x00028174 File Offset: 0x00026374
		public static TSignal Get<TSignal>() where TSignal : ISignal, new()
		{
			return default(TSignal);
		}

		// Token: 0x040005C8 RID: 1480
		private static readonly Bus Bus;
	}
}
