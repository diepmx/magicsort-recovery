using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C41 RID: 3137
	public class TranslationJob_POST : TranslationJob_WWW
	{
		// Token: 0x06006E49 RID: 28233 RVA: 0x00023623 File Offset: 0x00021823
		public TranslationJob_POST(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
		{
		}

		// Token: 0x06006E4A RID: 28234 RVA: 0x0002AE04 File Offset: 0x00029004
		public override TranslationJob.eJobState GetState()
		{
			return TranslationJob.eJobState.Running;
		}

		// Token: 0x06006E4B RID: 28235 RVA: 0x0002362B File Offset: 0x0002182B
		public void ProcessResult(byte[] bytes, string errorMsg)
		{
		}

		// Token: 0x04003EF8 RID: 16120
		private Dictionary<string, TranslationQuery> _requests;

		// Token: 0x04003EF9 RID: 16121
		private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;
	}
}
