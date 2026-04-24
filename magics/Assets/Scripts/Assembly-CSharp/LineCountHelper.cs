using System;
using System.Collections.Generic;
using TMPro;

// Token: 0x02000011 RID: 17
public static class LineCountHelper
{
	// Token: 0x0600003C RID: 60 RVA: 0x000021C5 File Offset: 0x000003C5
	public static void Initialize(params TMP_FontAsset[] fontAssets)
	{
	}

	// Token: 0x0600003D RID: 61 RVA: 0x000021C7 File Offset: 0x000003C7
	public static int GetLineCount(string text, float width, float fontSize)
	{
		return 0;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x000021CA File Offset: 0x000003CA
	private static float GetCharacterWidth(char c)
	{
		return 0f;
	}

	// Token: 0x0400004E RID: 78
	private static float _pointSize;

	// Token: 0x0400004F RID: 79
	private static float _scale;

	// Token: 0x04000050 RID: 80
	private static float _defaultCharWidth;

	// Token: 0x04000051 RID: 81
	private static float _defaultEmptyWidth;

	// Token: 0x04000052 RID: 82
	private static Dictionary<uint, TMP_Character> _characterLookupTable;
}
