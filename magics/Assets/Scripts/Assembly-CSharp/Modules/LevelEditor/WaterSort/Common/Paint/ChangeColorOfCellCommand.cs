using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Paint
{
	// Token: 0x0200006A RID: 106
	public abstract class ChangeColorOfCellCommand : IUndoableCommand, ICommand
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x000027E2 File Offset: 0x000009E2
		public ChangeColorOfCellCommand(Vector2 position, int layer, Color color, int id, Color nextColor)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000027EA File Offset: 0x000009EA
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000027ED File Offset: 0x000009ED
		public void Undo()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000027EF File Offset: 0x000009EF
		private void ChangeColorOfCell(Color color)
		{
		}

		// Token: 0x060001B5 RID: 437
		public abstract void SetCellColor(Color color);

		// Token: 0x060001B6 RID: 438 RVA: 0x000027F1 File Offset: 0x000009F1
		public void Dispose()
		{
		}

		// Token: 0x0400018B RID: 395
		private Vector2 _position;

		// Token: 0x0400018C RID: 396
		private int _layer;

		// Token: 0x0400018D RID: 397
		private Color _color;

		// Token: 0x0400018E RID: 398
		private int _id;

		// Token: 0x0400018F RID: 399
		private readonly Color _nextColor;

		// Token: 0x04000190 RID: 400
		private Color _previousColor;
	}
}
