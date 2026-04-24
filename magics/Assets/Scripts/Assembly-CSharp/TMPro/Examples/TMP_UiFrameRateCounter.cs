using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x0200002D RID: 45
	public class TMP_UiFrameRateCounter : MonoBehaviour
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00002377 File Offset: 0x00000577
		private void Awake()
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002379 File Offset: 0x00000579
		private void Start()
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000237B File Offset: 0x0000057B
		private void Update()
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000237D File Offset: 0x0000057D
		private void Set_FrameCounter_Position(TMP_UiFrameRateCounter.FpsCounterAnchorPositions anchor_position)
		{
		}

		// Token: 0x040000F7 RID: 247
		public float UpdateInterval;

		// Token: 0x040000F8 RID: 248
		private float m_LastInterval;

		// Token: 0x040000F9 RID: 249
		private int m_Frames;

		// Token: 0x040000FA RID: 250
		public TMP_UiFrameRateCounter.FpsCounterAnchorPositions AnchorPosition;

		// Token: 0x040000FB RID: 251
		private string htmlColorTag;

		// Token: 0x040000FC RID: 252
		private const string fpsLabel = "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS";

		// Token: 0x040000FD RID: 253
		private TextMeshProUGUI m_TextMeshPro;

		// Token: 0x040000FE RID: 254
		private RectTransform m_frameCounter_transform;

		// Token: 0x040000FF RID: 255
		private TMP_UiFrameRateCounter.FpsCounterAnchorPositions last_AnchorPosition;

		// Token: 0x02000D34 RID: 3380
		public enum FpsCounterAnchorPositions
		{
			// Token: 0x040040D6 RID: 16598
			TopLeft,
			// Token: 0x040040D7 RID: 16599
			BottomLeft,
			// Token: 0x040040D8 RID: 16600
			TopRight,
			// Token: 0x040040D9 RID: 16601
			BottomRight
		}
	}
}
