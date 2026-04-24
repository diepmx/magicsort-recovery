using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002BF RID: 703
	public class CommandHistoryManager
	{
		// Token: 0x06000CC1 RID: 3265 RVA: 0x00005072 File Offset: 0x00003272
		public void ExecuteCommand(IUndoableCommand command)
		{
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00005074 File Offset: 0x00003274
		public void Undo()
		{
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00005076 File Offset: 0x00003276
		public void Redo()
		{
		}

		// Token: 0x040005F9 RID: 1529
		private readonly Stack<IUndoableCommand> _executedCommands;

		// Token: 0x040005FA RID: 1530
		private readonly Stack<IUndoableCommand> _undoneCommands;
	}
}
