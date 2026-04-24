using System;

namespace I2.Loc
{
	// Token: 0x02000C3D RID: 3133
	public class TranslationJob : IDisposable
	{
		// Token: 0x06006E3D RID: 28221 RVA: 0x0002ADBC File Offset: 0x00028FBC
		public virtual TranslationJob.eJobState GetState()
		{
			return TranslationJob.eJobState.Running;
		}

		// Token: 0x06006E3E RID: 28222 RVA: 0x000235F9 File Offset: 0x000217F9
		public virtual void Dispose()
		{
		}

		// Token: 0x04003EEC RID: 16108
		public TranslationJob.eJobState mJobState;

		// Token: 0x0200125F RID: 4703
		public enum eJobState
		{
			// Token: 0x0400552D RID: 21805
			Running,
			// Token: 0x0400552E RID: 21806
			Succeeded,
			// Token: 0x0400552F RID: 21807
			Failed
		}
	}
}
