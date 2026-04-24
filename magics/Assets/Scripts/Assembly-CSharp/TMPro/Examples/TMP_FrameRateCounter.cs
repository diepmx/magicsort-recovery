using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000028 RID: 40
	public class TMP_FrameRateCounter : MonoBehaviour
	{
		// Token: 0x0600009A RID: 154 RVA: 0x0000231D File Offset: 0x0000051D
		private void Awake()
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000231F File Offset: 0x0000051F
		private void Start()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002321 File Offset: 0x00000521
		private void Update()
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002323 File Offset: 0x00000523
		private void Set_FrameCounter_Position(TMP_FrameRateCounter.FpsCounterAnchorPositions anchor_position)
		{
		}

		// Token: 0x040000D7 RID: 215
		public float UpdateInterval;

		// Token: 0x040000D8 RID: 216
		private float m_LastInterval;

		// Token: 0x040000D9 RID: 217
		private int m_Frames;

		// Token: 0x040000DA RID: 218
		public TMP_FrameRateCounter.FpsCounterAnchorPositions AnchorPosition;

		// Token: 0x040000DB RID: 219
		private string htmlColorTag;

		// Token: 0x040000DC RID: 220
		private const string fpsLabel = "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS";

		// Token: 0x040000DD RID: 221
		private TextMeshPro m_TextMeshPro;

		// Token: 0x040000DE RID: 222
		private Transform m_frameCounter_transform;

		// Token: 0x040000DF RID: 223
		private Camera m_camera;

		// Token: 0x040000E0 RID: 224
		private TMP_FrameRateCounter.FpsCounterAnchorPositions last_AnchorPosition;

		// Token: 0x02000D33 RID: 3379
		public enum FpsCounterAnchorPositions
		{
			// Token: 0x040040D1 RID: 16593
			TopLeft,
			// Token: 0x040040D2 RID: 16594
			BottomLeft,
			// Token: 0x040040D3 RID: 16595
			TopRight,
			// Token: 0x040040D4 RID: 16596
			BottomRight
		}
	}
}
