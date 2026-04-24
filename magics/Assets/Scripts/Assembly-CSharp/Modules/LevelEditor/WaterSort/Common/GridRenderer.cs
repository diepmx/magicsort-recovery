using System;
using Shapes;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common
{
	// Token: 0x02000068 RID: 104
	public class GridRenderer : ImmediateModeShapeDrawer
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x000027BE File Offset: 0x000009BE
		public void Show()
		{
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000027C0 File Offset: 0x000009C0
		public void Hide()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00027814 File Offset: 0x00025A14
		public Vector2 GetRoundedSnapPosition(Vector2 position)
		{
			return default(Vector2);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0002782C File Offset: 0x00025A2C
		public Vector2 GetFloorSnapPosition(Vector2 position)
		{
			return default(Vector2);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000027C2 File Offset: 0x000009C2
		public float GetCellSize()
		{
			return 0f;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000027C9 File Offset: 0x000009C9
		public override void DrawShapes(Camera cam)
		{
		}

		// Token: 0x04000182 RID: 386
		[SerializeField]
		private int _gridSize;

		// Token: 0x04000183 RID: 387
		[SerializeField]
		private float _cellSize;

		// Token: 0x04000184 RID: 388
		[SerializeField]
		private Color _gridColor;

		// Token: 0x04000185 RID: 389
		[SerializeField]
		private float _lineWidth;

		// Token: 0x04000186 RID: 390
		[SerializeField]
		private bool _isActive;
	}
}
