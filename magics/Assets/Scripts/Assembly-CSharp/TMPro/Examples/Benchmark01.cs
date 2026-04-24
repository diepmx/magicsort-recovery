using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000018 RID: 24
	public class Benchmark01 : MonoBehaviour
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00002241 File Offset: 0x00000441
		private IEnumerator Start()
		{
			return null;
		}

		// Token: 0x04000068 RID: 104
		public int BenchmarkType;

		// Token: 0x04000069 RID: 105
		public TMP_FontAsset TMProFont;

		// Token: 0x0400006A RID: 106
		public Font TextMeshFont;

		// Token: 0x0400006B RID: 107
		private TextMeshPro m_textMeshPro;

		// Token: 0x0400006C RID: 108
		private TextContainer m_textContainer;

		// Token: 0x0400006D RID: 109
		private TextMesh m_textMesh;

		// Token: 0x0400006E RID: 110
		private const string label01 = "The <#0050FF>count is: </color>{0}";

		// Token: 0x0400006F RID: 111
		private const string label02 = "The <color=#0050FF>count is: </color>";

		// Token: 0x04000070 RID: 112
		private Material m_material01;

		// Token: 0x04000071 RID: 113
		private Material m_material02;
	}
}
