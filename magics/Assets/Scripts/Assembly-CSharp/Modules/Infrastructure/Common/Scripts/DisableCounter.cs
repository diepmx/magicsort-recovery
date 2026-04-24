using System;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001B2 RID: 434
	public class DisableCounter
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x00004576 File Offset: 0x00002776
		public void Disable()
		{
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00004578 File Offset: 0x00002778
		public void Enable()
		{
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0000457A File Offset: 0x0000277A
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0000457D File Offset: 0x0000277D
		public void Reset()
		{
		}

		// Token: 0x0400059B RID: 1435
		private int _counter;
	}
}
