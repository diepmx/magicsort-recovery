using System;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002CE RID: 718
	public interface ITryAgainCommand : ICommand
	{
		// Token: 0x06000CFE RID: 3326
		void Initialize();

		// Token: 0x06000CFF RID: 3327
		bool ShouldTerminateTheFlow();

		// Token: 0x06000D00 RID: 3328
		int GetPriority();
	}
}
