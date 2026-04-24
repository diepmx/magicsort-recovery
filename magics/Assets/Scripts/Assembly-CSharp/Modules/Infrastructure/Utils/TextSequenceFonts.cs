using System;
using System.Collections.Generic;
using TMPro;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public struct TextSequenceFonts
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000031D8 File Offset: 0x000013D8
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x000031E0 File Offset: 0x000013E0
		public TextSequenceFontType FontType { readonly get; private set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000031E9 File Offset: 0x000013E9
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x000031F1 File Offset: 0x000013F1
		public List<TextMeshPro> Texts { readonly get; private set; }
	}
}
