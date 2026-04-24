using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.Commands
{
	// Token: 0x020007E0 RID: 2016
	public class SpecialOfferHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06004053 RID: 16467 RVA: 0x0001523E File Offset: 0x0001343E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06004054 RID: 16468 RVA: 0x00015241 File Offset: 0x00013441
		// (set) Token: 0x06004055 RID: 16469 RVA: 0x00015249 File Offset: 0x00013449
		public bool IsShowed { get; private set; }

		// Token: 0x06004056 RID: 16470 RVA: 0x00015252 File Offset: 0x00013452
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x00015255 File Offset: 0x00013455
		public void Dispose()
		{
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x00015257 File Offset: 0x00013457
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x00015259 File Offset: 0x00013459
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x0001525C File Offset: 0x0001345C
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
