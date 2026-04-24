using System;
using System.Threading;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000351 RID: 849
	public interface IHomeWelcomingSequenceCommand : ICommand
	{
		// Token: 0x060011FB RID: 4603
		void Initialize(CancellationToken cancellationToken);

		// Token: 0x060011FC RID: 4604
		bool IsSkippable();

		// Token: 0x060011FD RID: 4605
		bool ShouldTerminateTheFlow();

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060011FE RID: 4606
		bool ShouldShowForce { get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060011FF RID: 4607
		bool IsShowed { get; }
	}
}
