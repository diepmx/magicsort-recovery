using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts.Commands
{
	// Token: 0x02000772 RID: 1906
	public class TryShowWelcomeBackHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x00013C2A File Offset: 0x00011E2A
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x00013C2D File Offset: 0x00011E2D
		// (set) Token: 0x06003C0E RID: 15374 RVA: 0x00013C35 File Offset: 0x00011E35
		public bool IsShowed { get; private set; }

		// Token: 0x06003C0F RID: 15375 RVA: 0x00013C3E File Offset: 0x00011E3E
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x00013C40 File Offset: 0x00011E40
		public void Dispose()
		{
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x00013C42 File Offset: 0x00011E42
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x00013C45 File Offset: 0x00011E45
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x00013C48 File Offset: 0x00011E48
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04002285 RID: 8837
		private WelcomeBackService _welcomeBackService;
	}
}
