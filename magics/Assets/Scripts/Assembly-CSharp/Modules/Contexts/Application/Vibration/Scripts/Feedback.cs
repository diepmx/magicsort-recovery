using System;
using System.Collections.Generic;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B43 RID: 2883
	public class Feedback
	{
		// Token: 0x0600638B RID: 25483 RVA: 0x00020652 File Offset: 0x0001E852
		public void Initialize(FeedbackConfig feedbackConfig)
		{
		}

		// Token: 0x0400396F RID: 14703
		public float ElapsedDuration;

		// Token: 0x04003970 RID: 14704
		public float TotalDuration;

		// Token: 0x04003971 RID: 14705
		public List<bool> IsPlayedCache;

		// Token: 0x04003972 RID: 14706
		public FeedbackConfig FeedbackConfig;
	}
}
