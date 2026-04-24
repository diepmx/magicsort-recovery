using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Utils.VibrationUtils.Scripts;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B46 RID: 2886
	public class FeedbackRunner : ILateUpdate, IInitializable, IDisposable
	{
		// Token: 0x06006391 RID: 25489 RVA: 0x00020677 File Offset: 0x0001E877
		public void Initialize()
		{
		}

		// Token: 0x06006392 RID: 25490 RVA: 0x00020679 File Offset: 0x0001E879
		public void AddAndroidFeedback(AndroidFeedbackConfig androidFeedbackConfig)
		{
		}

		// Token: 0x06006393 RID: 25491 RVA: 0x0002067B File Offset: 0x0001E87B
		public void AddIosFeedback(IosFeedbackConfig iosFeedbackConfig)
		{
		}

		// Token: 0x06006394 RID: 25492 RVA: 0x0002067D File Offset: 0x0001E87D
		private void AddFeedback(FeedbackConfig feedbackConfig)
		{
		}

		// Token: 0x06006395 RID: 25493 RVA: 0x0002067F File Offset: 0x0001E87F
		public void LateUpdate()
		{
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x00020681 File Offset: 0x0001E881
		private void PerformHapticFeedback(FeedbackConfig feedbackConfig, int indexInConfig)
		{
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x00020683 File Offset: 0x0001E883
		private void PerformAndroidHapticFeedback(AndroidHapticFeedback androidHapticFeedback)
		{
		}

		// Token: 0x06006398 RID: 25496 RVA: 0x00020685 File Offset: 0x0001E885
		public void Dispose()
		{
		}

		// Token: 0x04003975 RID: 14709
		private List<Feedback> _runningFeedbacks;

		// Token: 0x04003976 RID: 14710
		private List<Feedback> _addedThisFrame;

		// Token: 0x04003977 RID: 14711
		private Pool<Feedback> _feedbackPool;

		// Token: 0x04003978 RID: 14712
		private AndroidVibration _androidVibration;
	}
}
