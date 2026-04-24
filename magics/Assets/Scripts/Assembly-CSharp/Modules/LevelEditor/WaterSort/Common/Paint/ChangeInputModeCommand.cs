using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.LevelEditor.WaterSort.Common.Scripts;

namespace Modules.LevelEditor.WaterSort.Common.Paint
{
	// Token: 0x0200006B RID: 107
	public class ChangeInputModeCommand : IUndoableCommand, ICommand
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x000027F3 File Offset: 0x000009F3
		public ChangeInputModeCommand(EditorInputSystem editorInputSystem, EditorInputType newEditorInputType)
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000027FB File Offset: 0x000009FB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000027FE File Offset: 0x000009FE
		public void Undo()
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002800 File Offset: 0x00000A00
		private void SetInputMode(EditorInputType editorInputType)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002802 File Offset: 0x00000A02
		public void Dispose()
		{
		}

		// Token: 0x04000191 RID: 401
		private EditorInputType _newEditorInputType;

		// Token: 0x04000192 RID: 402
		private EditorInputType _currentEditorInputType;

		// Token: 0x04000193 RID: 403
		private EditorInputSystem _editorInputSystem;
	}
}
