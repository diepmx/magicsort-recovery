using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000030 RID: 48
	public class VertexShakeA : MonoBehaviour
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x000023AB File Offset: 0x000005AB
		private void Awake()
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000023AD File Offset: 0x000005AD
		private void OnEnable()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000023AF File Offset: 0x000005AF
		private void OnDisable()
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000023B1 File Offset: 0x000005B1
		private void Start()
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000023B3 File Offset: 0x000005B3
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000023B5 File Offset: 0x000005B5
		private IEnumerator AnimateVertexColors()
		{
			return null;
		}

		// Token: 0x04000106 RID: 262
		public float AngleMultiplier;

		// Token: 0x04000107 RID: 263
		public float SpeedMultiplier;

		// Token: 0x04000108 RID: 264
		public float ScaleMultiplier;

		// Token: 0x04000109 RID: 265
		public float RotationMultiplier;

		// Token: 0x0400010A RID: 266
		private TMP_Text m_TextComponent;

		// Token: 0x0400010B RID: 267
		private bool hasTextChanged;
	}
}
