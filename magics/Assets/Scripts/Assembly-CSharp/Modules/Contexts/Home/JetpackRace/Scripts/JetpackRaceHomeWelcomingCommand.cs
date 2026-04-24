using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009AB RID: 2475
	public class JetpackRaceHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x0001B365 File Offset: 0x00019565
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x0600535F RID: 21343 RVA: 0x0001B368 File Offset: 0x00019568
		// (set) Token: 0x06005360 RID: 21344 RVA: 0x0001B370 File Offset: 0x00019570
		public bool IsShowed { get; private set; }

		// Token: 0x06005361 RID: 21345 RVA: 0x0001B379 File Offset: 0x00019579
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x0001B37C File Offset: 0x0001957C
		public void Dispose()
		{
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x0001B37E File Offset: 0x0001957E
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005364 RID: 21348 RVA: 0x0001B380 File Offset: 0x00019580
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005365 RID: 21349 RVA: 0x0001B383 File Offset: 0x00019583
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
