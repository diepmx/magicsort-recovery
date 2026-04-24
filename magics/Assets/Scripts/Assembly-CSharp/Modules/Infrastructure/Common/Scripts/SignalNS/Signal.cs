using System;
using System.Runtime.CompilerServices;

namespace Modules.Infrastructure.Common.Scripts.SignalNS
{
	// Token: 0x020001C9 RID: 457
	public class Signal : BaseSignal
	{
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000B1A RID: 2842 RVA: 0x00004742 File Offset: 0x00002942
		// (remove) Token: 0x06000B1B RID: 2843 RVA: 0x00004744 File Offset: 0x00002944
		private event Action _callback
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00004746 File Offset: 0x00002946
		public void Subscribe(Action handler)
		{
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00004748 File Offset: 0x00002948
		public void Unsubscribe(Action handler)
		{
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0000474A File Offset: 0x0000294A
		public void UnsubscribeAll()
		{
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000474C File Offset: 0x0000294C
		public void Invoke()
		{
		}
	}
}
