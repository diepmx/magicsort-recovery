using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000032 RID: 50
	public class VertexZoom : MonoBehaviour
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x000023D5 File Offset: 0x000005D5
		private void Awake()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000023D7 File Offset: 0x000005D7
		private void OnEnable()
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000023D9 File Offset: 0x000005D9
		private void OnDisable()
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000023DB File Offset: 0x000005DB
		private void Start()
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000023DD File Offset: 0x000005DD
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000023DF File Offset: 0x000005DF
		private IEnumerator AnimateVertexColors()
		{
			return null;
		}

		// Token: 0x04000111 RID: 273
		public float AngleMultiplier;

		// Token: 0x04000112 RID: 274
		public float SpeedMultiplier;

		// Token: 0x04000113 RID: 275
		public float CurveScale;

		// Token: 0x04000114 RID: 276
		private TMP_Text m_TextComponent;

		// Token: 0x04000115 RID: 277
		private bool hasTextChanged;
	}
}
