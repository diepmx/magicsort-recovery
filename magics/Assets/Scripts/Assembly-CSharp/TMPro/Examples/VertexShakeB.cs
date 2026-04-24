using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000031 RID: 49
	public class VertexShakeB : MonoBehaviour
	{
		// Token: 0x060000CF RID: 207 RVA: 0x000023C0 File Offset: 0x000005C0
		private void Awake()
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000023C2 File Offset: 0x000005C2
		private void OnEnable()
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000023C4 File Offset: 0x000005C4
		private void OnDisable()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000023C6 File Offset: 0x000005C6
		private void Start()
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000023C8 File Offset: 0x000005C8
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000023CA File Offset: 0x000005CA
		private IEnumerator AnimateVertexColors()
		{
			return null;
		}

		// Token: 0x0400010C RID: 268
		public float AngleMultiplier;

		// Token: 0x0400010D RID: 269
		public float SpeedMultiplier;

		// Token: 0x0400010E RID: 270
		public float CurveScale;

		// Token: 0x0400010F RID: 271
		private TMP_Text m_TextComponent;

		// Token: 0x04000110 RID: 272
		private bool hasTextChanged;
	}
}
