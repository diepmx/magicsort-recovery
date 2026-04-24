using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000024 RID: 36
	public class TextMeshProFloatingText : MonoBehaviour
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000022E5 File Offset: 0x000004E5
		private void Awake()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000022E7 File Offset: 0x000004E7
		private void Start()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000022E9 File Offset: 0x000004E9
		public IEnumerator DisplayTextMeshProFloatingText()
		{
			return null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000022EC File Offset: 0x000004EC
		public IEnumerator DisplayTextMeshFloatingText()
		{
			return null;
		}

		// Token: 0x040000BB RID: 187
		public Font TheFont;

		// Token: 0x040000BC RID: 188
		private GameObject m_floatingText;

		// Token: 0x040000BD RID: 189
		private TextMeshPro m_textMeshPro;

		// Token: 0x040000BE RID: 190
		private TextMesh m_textMesh;

		// Token: 0x040000BF RID: 191
		private Transform m_transform;

		// Token: 0x040000C0 RID: 192
		private Transform m_floatingText_Transform;

		// Token: 0x040000C1 RID: 193
		private Transform m_cameraTransform;

		// Token: 0x040000C2 RID: 194
		private Vector3 lastPOS;

		// Token: 0x040000C3 RID: 195
		private Quaternion lastRotation;

		// Token: 0x040000C4 RID: 196
		public int SpawnType;

		// Token: 0x040000C5 RID: 197
		public bool IsTextObjectScaleStatic;

		// Token: 0x040000C6 RID: 198
		private static WaitForEndOfFrame k_WaitForEndOfFrame;

		// Token: 0x040000C7 RID: 199
		private static WaitForSeconds[] k_WaitForSecondsRandom;
	}
}
