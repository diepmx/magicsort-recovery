using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Paint
{
	// Token: 0x0200006C RID: 108
	public class RemoveBoardItemCommand : IUndoableCommand, ICommand
	{
		// Token: 0x060001BC RID: 444 RVA: 0x00002804 File Offset: 0x00000A04
		public RemoveBoardItemCommand(Vector2 position, int layer, Color color, int id)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000280C File Offset: 0x00000A0C
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000280F File Offset: 0x00000A0F
		public void Undo()
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002811 File Offset: 0x00000A11
		public void Dispose()
		{
		}

		// Token: 0x04000194 RID: 404
		private Vector2 _position;

		// Token: 0x04000195 RID: 405
		private int _layer;

		// Token: 0x04000196 RID: 406
		private Color _color;

		// Token: 0x04000197 RID: 407
		private int _id;
	}
}
