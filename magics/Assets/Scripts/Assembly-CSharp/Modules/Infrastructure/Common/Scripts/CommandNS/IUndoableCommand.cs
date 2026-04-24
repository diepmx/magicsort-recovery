using System;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002C3 RID: 707
	public interface IUndoableCommand : ICommand
	{
		// Token: 0x06000CD0 RID: 3280
		void Undo();
	}
}
