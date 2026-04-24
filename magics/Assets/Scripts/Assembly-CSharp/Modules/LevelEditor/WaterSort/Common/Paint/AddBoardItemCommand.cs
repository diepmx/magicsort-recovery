using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Paint
{
	// Token: 0x02000069 RID: 105
	public class AddBoardItemCommand : IUndoableCommand, ICommand
	{
		// Token: 0x060001AD RID: 429 RVA: 0x000027D3 File Offset: 0x000009D3
		public AddBoardItemCommand(Vector2 position, int layer, Color color, int id)
		{
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000027DB File Offset: 0x000009DB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000027DE File Offset: 0x000009DE
		public void Undo()
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000027E0 File Offset: 0x000009E0
		public void Dispose()
		{
		}

		// Token: 0x04000187 RID: 391
		private Vector2 _position;

		// Token: 0x04000188 RID: 392
		private int _layer;

		// Token: 0x04000189 RID: 393
		private Color _color;

		// Token: 0x0400018A RID: 394
		private int _id;
	}
}
