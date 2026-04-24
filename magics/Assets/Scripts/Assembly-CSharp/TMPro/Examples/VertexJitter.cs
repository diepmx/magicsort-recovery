using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x0200002F RID: 47
	public class VertexJitter : MonoBehaviour
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00002396 File Offset: 0x00000596
		private void Awake()
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002398 File Offset: 0x00000598
		private void OnEnable()
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000239A File Offset: 0x0000059A
		private void OnDisable()
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000239C File Offset: 0x0000059C
		private void Start()
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000239E File Offset: 0x0000059E
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000023A0 File Offset: 0x000005A0
		private IEnumerator AnimateVertexColors()
		{
			return null;
		}

		// Token: 0x04000101 RID: 257
		public float AngleMultiplier;

		// Token: 0x04000102 RID: 258
		public float SpeedMultiplier;

		// Token: 0x04000103 RID: 259
		public float CurveScale;

		// Token: 0x04000104 RID: 260
		private TMP_Text m_TextComponent;

		// Token: 0x04000105 RID: 261
		private bool hasTextChanged;

		// Token: 0x02000D36 RID: 3382
		private struct VertexAnim
		{
			// Token: 0x040040DF RID: 16607
			public float angleRange;

			// Token: 0x040040E0 RID: 16608
			public float angle;

			// Token: 0x040040E1 RID: 16609
			public float speed;
		}
	}
}
