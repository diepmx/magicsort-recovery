using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.Commands
{
	// Token: 0x02000835 RID: 2101
	public class ChooseOneSpecialOfferHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x0600437D RID: 17277 RVA: 0x000163F2 File Offset: 0x000145F2
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x0600437E RID: 17278 RVA: 0x000163F5 File Offset: 0x000145F5
		// (set) Token: 0x0600437F RID: 17279 RVA: 0x000163FD File Offset: 0x000145FD
		public bool IsShowed { get; private set; }

		// Token: 0x06004380 RID: 17280 RVA: 0x00016406 File Offset: 0x00014606
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x00016409 File Offset: 0x00014609
		public void Dispose()
		{
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x0001640B File Offset: 0x0001460B
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x0001640D File Offset: 0x0001460D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x00016410 File Offset: 0x00014610
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
