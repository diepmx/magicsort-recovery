using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.Commands
{
	// Token: 0x0200080E RID: 2062
	public class EndlessPortalHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x00015D7F File Offset: 0x00013F7F
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x0600423E RID: 16958 RVA: 0x00015D82 File Offset: 0x00013F82
		// (set) Token: 0x0600423F RID: 16959 RVA: 0x00015D8A File Offset: 0x00013F8A
		public bool IsShowed { get; set; }

		// Token: 0x06004240 RID: 16960 RVA: 0x00015D93 File Offset: 0x00013F93
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x00015D96 File Offset: 0x00013F96
		public void Dispose()
		{
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x00015D98 File Offset: 0x00013F98
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x00015D9A File Offset: 0x00013F9A
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x00015D9D File Offset: 0x00013F9D
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
