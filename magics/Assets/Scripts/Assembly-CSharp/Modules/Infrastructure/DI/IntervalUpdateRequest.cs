using System;

namespace Modules.Infrastructure.DI
{
	// Token: 0x02000125 RID: 293
	public class IntervalUpdateRequest
	{
		// Token: 0x0400041C RID: 1052
		public float IntervalAsSeconds;

		// Token: 0x0400041D RID: 1053
		public float TimeSinceLastUpdate;

		// Token: 0x0400041E RID: 1054
		public IIntervalUpdate IntervalUpdate;
	}
}
