using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C36 RID: 3126
	public class BaseSpecializationManager
	{
		// Token: 0x06006E02 RID: 28162 RVA: 0x00023548 File Offset: 0x00021748
		public virtual void InitializeSpecializations()
		{
		}

		// Token: 0x06006E03 RID: 28163 RVA: 0x0002354A File Offset: 0x0002174A
		public virtual string GetCurrentSpecialization()
		{
			return null;
		}

		// Token: 0x06006E04 RID: 28164 RVA: 0x0002354D File Offset: 0x0002174D
		private bool IsTouchInputSupported()
		{
			return false;
		}

		// Token: 0x06006E05 RID: 28165 RVA: 0x00023550 File Offset: 0x00021750
		public virtual string GetFallbackSpecialization(string specialization)
		{
			return null;
		}

		// Token: 0x04003ED7 RID: 16087
		public string[] mSpecializations;

		// Token: 0x04003ED8 RID: 16088
		public Dictionary<string, string> mSpecializationsFallbacks;
	}
}
