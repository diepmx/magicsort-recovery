using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.Component
{
	// Token: 0x020002BC RID: 700
	public class Lock
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0000502D File Offset: 0x0000322D
		public bool IsLocked
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00005038 File Offset: 0x00003238
		public void LockBy(object obj)
		{
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0000503A File Offset: 0x0000323A
		public void UnlockBy(object obj)
		{
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0000503C File Offset: 0x0000323C
		public void Clear()
		{
		}

		// Token: 0x040005F2 RID: 1522
		private List<object> _lockedBy;
	}
}
