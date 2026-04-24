using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C40 RID: 3136
	public class TranslationJob_Main : TranslationJob
	{
		// Token: 0x06006E46 RID: 28230 RVA: 0x00023619 File Offset: 0x00021819
		public TranslationJob_Main(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
		{
		}

		// Token: 0x06006E47 RID: 28231 RVA: 0x0002ADEC File Offset: 0x00028FEC
		public override TranslationJob.eJobState GetState()
		{
			return TranslationJob.eJobState.Running;
		}

		// Token: 0x06006E48 RID: 28232 RVA: 0x00023621 File Offset: 0x00021821
		public override void Dispose()
		{
		}

		// Token: 0x04003EF2 RID: 16114
		private TranslationJob_WEB mWeb;

		// Token: 0x04003EF3 RID: 16115
		private TranslationJob_POST mPost;

		// Token: 0x04003EF4 RID: 16116
		private TranslationJob_GET mGet;

		// Token: 0x04003EF5 RID: 16117
		private Dictionary<string, TranslationQuery> _requests;

		// Token: 0x04003EF6 RID: 16118
		private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

		// Token: 0x04003EF7 RID: 16119
		public string mErrorMessage;
	}
}
