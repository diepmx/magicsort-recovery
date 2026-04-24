using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C30 RID: 3120
	public class RealTimeTranslation : MonoBehaviour
	{
		// Token: 0x06006DDA RID: 28122 RVA: 0x000234C8 File Offset: 0x000216C8
		public void OnGUI()
		{
		}

		// Token: 0x06006DDB RID: 28123 RVA: 0x000234CA File Offset: 0x000216CA
		public void StartTranslating(string fromCode, string toCode)
		{
		}

		// Token: 0x06006DDC RID: 28124 RVA: 0x000234CC File Offset: 0x000216CC
		private void OnTranslationReady(string Translation, string errorMsg)
		{
		}

		// Token: 0x06006DDD RID: 28125 RVA: 0x000234CE File Offset: 0x000216CE
		public void ExampleMultiTranslations_Blocking()
		{
		}

		// Token: 0x06006DDE RID: 28126 RVA: 0x000234D0 File Offset: 0x000216D0
		public void ExampleMultiTranslations_Async()
		{
		}

		// Token: 0x06006DDF RID: 28127 RVA: 0x000234D2 File Offset: 0x000216D2
		private void OnMultitranslationReady(Dictionary<string, TranslationQuery> dict, string errorMsg)
		{
		}

		// Token: 0x06006DE0 RID: 28128 RVA: 0x000234D4 File Offset: 0x000216D4
		public bool IsWaitingForTranslation()
		{
			return false;
		}

		// Token: 0x06006DE1 RID: 28129 RVA: 0x000234D7 File Offset: 0x000216D7
		public string GetTranslatedText()
		{
			return null;
		}

		// Token: 0x06006DE2 RID: 28130 RVA: 0x000234DA File Offset: 0x000216DA
		public void SetOriginalText(string text)
		{
		}

		// Token: 0x04003ED3 RID: 16083
		private string OriginalText;

		// Token: 0x04003ED4 RID: 16084
		private string TranslatedText;

		// Token: 0x04003ED5 RID: 16085
		private bool IsTranslating;
	}
}
