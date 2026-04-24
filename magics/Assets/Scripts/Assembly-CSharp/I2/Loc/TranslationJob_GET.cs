using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C3F RID: 3135
	public class TranslationJob_GET : TranslationJob_WWW
	{
		// Token: 0x06006E42 RID: 28226 RVA: 0x0002360D File Offset: 0x0002180D
		public TranslationJob_GET(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
		{
		}

		// Token: 0x06006E43 RID: 28227 RVA: 0x00023615 File Offset: 0x00021815
		private void ExecuteNextQuery()
		{
		}

		// Token: 0x06006E44 RID: 28228 RVA: 0x0002ADD4 File Offset: 0x00028FD4
		public override TranslationJob.eJobState GetState()
		{
			return TranslationJob.eJobState.Running;
		}

		// Token: 0x06006E45 RID: 28229 RVA: 0x00023617 File Offset: 0x00021817
		public void ProcessResult(byte[] bytes, string errorMsg)
		{
		}

		// Token: 0x04003EEE RID: 16110
		private Dictionary<string, TranslationQuery> _requests;

		// Token: 0x04003EEF RID: 16111
		private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

		// Token: 0x04003EF0 RID: 16112
		private List<string> mQueries;

		// Token: 0x04003EF1 RID: 16113
		public string mErrorMessage;
	}
}
