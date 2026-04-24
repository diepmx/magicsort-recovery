using System;
using System.Threading;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002C2 RID: 706
	public interface IReturnToHomeSequenceCommand : ICommand
	{
		// Token: 0x06000CCA RID: 3274
		void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel);

		// Token: 0x06000CCB RID: 3275
		bool IsSkippable();

		// Token: 0x06000CCC RID: 3276
		bool ShouldTerminateTheFlow();

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000CCD RID: 3277
		bool ShouldShowForce { get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000CCE RID: 3278
		bool IsShowed { get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000CCF RID: 3279
		bool IsShowPopup { get; }
	}
}
