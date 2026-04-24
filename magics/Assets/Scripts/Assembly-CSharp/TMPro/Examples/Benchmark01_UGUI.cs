using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro.Examples
{
	// Token: 0x02000019 RID: 25
	public class Benchmark01_UGUI : MonoBehaviour
	{
		// Token: 0x06000063 RID: 99 RVA: 0x0000224C File Offset: 0x0000044C
		private IEnumerator Start()
		{
			return null;
		}

		// Token: 0x04000072 RID: 114
		public int BenchmarkType;

		// Token: 0x04000073 RID: 115
		public Canvas canvas;

		// Token: 0x04000074 RID: 116
		public TMP_FontAsset TMProFont;

		// Token: 0x04000075 RID: 117
		public Font TextMeshFont;

		// Token: 0x04000076 RID: 118
		private TextMeshProUGUI m_textMeshPro;

		// Token: 0x04000077 RID: 119
		private Text m_textMesh;

		// Token: 0x04000078 RID: 120
		private const string label01 = "The <#0050FF>count is: </color>";

		// Token: 0x04000079 RID: 121
		private const string label02 = "The <color=#0050FF>count is: </color>";

		// Token: 0x0400007A RID: 122
		private Material m_material01;

		// Token: 0x0400007B RID: 123
		private Material m_material02;
	}
}
