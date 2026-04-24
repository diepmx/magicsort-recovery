using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000026 RID: 38
	public class TMPro_InstructionOverlay : MonoBehaviour
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00002305 File Offset: 0x00000505
		private void Awake()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002307 File Offset: 0x00000507
		private void Set_FrameCounter_Position(TMPro_InstructionOverlay.FpsCounterAnchorPositions anchor_position)
		{
		}

		// Token: 0x040000CC RID: 204
		public TMPro_InstructionOverlay.FpsCounterAnchorPositions AnchorPosition;

		// Token: 0x040000CD RID: 205
		private const string instructions = "Camera Control - <#ffff00>Shift + RMB\n</color>Zoom - <#ffff00>Mouse wheel.";

		// Token: 0x040000CE RID: 206
		private TextMeshPro m_TextMeshPro;

		// Token: 0x040000CF RID: 207
		private TextContainer m_textContainer;

		// Token: 0x040000D0 RID: 208
		private Transform m_frameCounter_transform;

		// Token: 0x040000D1 RID: 209
		private Camera m_camera;

		// Token: 0x02000D31 RID: 3377
		public enum FpsCounterAnchorPositions
		{
			// Token: 0x040040C9 RID: 16585
			TopLeft,
			// Token: 0x040040CA RID: 16586
			BottomLeft,
			// Token: 0x040040CB RID: 16587
			TopRight,
			// Token: 0x040040CC RID: 16588
			BottomRight
		}
	}
}
