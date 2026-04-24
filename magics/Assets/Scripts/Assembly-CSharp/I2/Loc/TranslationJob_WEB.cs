using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C42 RID: 3138
	public class TranslationJob_WEB : TranslationJob_WWW
	{
		// Token: 0x06006E4C RID: 28236 RVA: 0x0002362D File Offset: 0x0002182D
		public TranslationJob_WEB(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
		{
		}

		// Token: 0x06006E4D RID: 28237 RVA: 0x00023635 File Offset: 0x00021835
		private void FindAllQueries()
		{
		}

		// Token: 0x06006E4E RID: 28238 RVA: 0x00023637 File Offset: 0x00021837
		private void ExecuteNextBatch()
		{
		}

		// Token: 0x06006E4F RID: 28239 RVA: 0x0002AE1C File Offset: 0x0002901C
		public override TranslationJob.eJobState GetState()
		{
			return TranslationJob.eJobState.Running;
		}

		// Token: 0x06006E50 RID: 28240 RVA: 0x00023639 File Offset: 0x00021839
		public void ProcessResult(byte[] bytes, string errorMsg)
		{
		}

		// Token: 0x06006E51 RID: 28241 RVA: 0x0002363B File Offset: 0x0002183B
		private string ParseTranslationResult(string html, string OriginalText)
		{
			return null;
		}

		// Token: 0x04003EFA RID: 16122
		private Dictionary<string, TranslationQuery> _requests;

		// Token: 0x04003EFB RID: 16123
		private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

		// Token: 0x04003EFC RID: 16124
		public string mErrorMessage;

		// Token: 0x04003EFD RID: 16125
		private string mCurrentBatch_ToLanguageCode;

		// Token: 0x04003EFE RID: 16126
		private string mCurrentBatch_FromLanguageCode;

		// Token: 0x04003EFF RID: 16127
		private List<string> mCurrentBatch_Text;

		// Token: 0x04003F00 RID: 16128
		private List<KeyValuePair<string, string>> mQueries;
	}
}
