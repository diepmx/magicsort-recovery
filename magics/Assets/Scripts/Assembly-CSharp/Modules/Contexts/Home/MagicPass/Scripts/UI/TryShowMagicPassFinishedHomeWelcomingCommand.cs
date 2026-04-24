using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000915 RID: 2325
	public class TryShowMagicPassFinishedHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06004D59 RID: 19801 RVA: 0x00019426 File Offset: 0x00017626
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06004D5A RID: 19802 RVA: 0x00019429 File Offset: 0x00017629
		// (set) Token: 0x06004D5B RID: 19803 RVA: 0x00019431 File Offset: 0x00017631
		public bool IsShowed { get; private set; }

		// Token: 0x06004D5C RID: 19804 RVA: 0x0001943A File Offset: 0x0001763A
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06004D5D RID: 19805 RVA: 0x0001943C File Offset: 0x0001763C
		public void Dispose()
		{
		}

		// Token: 0x06004D5E RID: 19806 RVA: 0x0001943E File Offset: 0x0001763E
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004D5F RID: 19807 RVA: 0x00019441 File Offset: 0x00017641
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004D60 RID: 19808 RVA: 0x00019444 File Offset: 0x00017644
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04002C93 RID: 11411
		private MagicPassService _service;
	}
}
