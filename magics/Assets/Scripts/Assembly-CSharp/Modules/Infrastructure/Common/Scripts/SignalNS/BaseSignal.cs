using System;
using System.Runtime.CompilerServices;

namespace Modules.Infrastructure.Common.Scripts.SignalNS
{
	// Token: 0x020001C8 RID: 456
	public class BaseSignal : ISignal
	{
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000B14 RID: 2836 RVA: 0x0000472F File Offset: 0x0000292F
		// (remove) Token: 0x06000B15 RID: 2837 RVA: 0x00004731 File Offset: 0x00002931
		public event Action<ISignal, object[]> BaseListener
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

		// Token: 0x06000B16 RID: 2838 RVA: 0x00004733 File Offset: 0x00002933
		public void Subscribe(Action<ISignal, object[]> callback)
		{
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00004735 File Offset: 0x00002935
		public void Invoke(object[] args)
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00004737 File Offset: 0x00002937
		public string Hash
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040005BD RID: 1469
		private string _hash;
	}
}
