using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000029 RID: 41
	public class TMP_TextEventCheck : MonoBehaviour
	{
		// Token: 0x0600009F RID: 159 RVA: 0x0000232D File Offset: 0x0000052D
		private void OnEnable()
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000232F File Offset: 0x0000052F
		private void OnDisable()
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002331 File Offset: 0x00000531
		private void OnCharacterSelection(char c, int index)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002333 File Offset: 0x00000533
		private void OnSpriteSelection(char c, int index)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002335 File Offset: 0x00000535
		private void OnWordSelection(string word, int firstCharacterIndex, int length)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002337 File Offset: 0x00000537
		private void OnLineSelection(string lineText, int firstCharacterIndex, int length)
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002339 File Offset: 0x00000539
		private void OnLinkSelection(string linkID, string linkText, int linkIndex)
		{
		}

		// Token: 0x040000E1 RID: 225
		public TMP_TextEventHandler TextEventHandler;

		// Token: 0x040000E2 RID: 226
		private TMP_Text m_TextComponent;
	}
}
