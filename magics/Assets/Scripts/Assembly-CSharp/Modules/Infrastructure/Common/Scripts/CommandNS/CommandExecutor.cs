using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002BE RID: 702
	public static class CommandExecutor
	{
		// Token: 0x06000CBC RID: 3260 RVA: 0x00005061 File Offset: 0x00003261
		public static void QueueCommand(ICommand command)
		{
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00005063 File Offset: 0x00003263
		private static void ExecuteNextCommand()
		{
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00005065 File Offset: 0x00003265
		public static bool IsExecuting()
		{
			return false;
		}

		// Token: 0x040005F7 RID: 1527
		private static readonly Queue<ICommand> _commandQueue;

		// Token: 0x040005F8 RID: 1528
		private static bool _isExecuting;
	}
}
