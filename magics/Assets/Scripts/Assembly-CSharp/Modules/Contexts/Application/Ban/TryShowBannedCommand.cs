using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C1A RID: 3098
	public class TryShowBannedCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x06006CBB RID: 27835 RVA: 0x00022DE7 File Offset: 0x00020FE7
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x06006CBC RID: 27836 RVA: 0x00022DEA File Offset: 0x00020FEA
		// (set) Token: 0x06006CBD RID: 27837 RVA: 0x00022DF2 File Offset: 0x00020FF2
		public bool IsShowed { get; private set; }

		// Token: 0x06006CBE RID: 27838 RVA: 0x00022DFB File Offset: 0x00020FFB
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06006CBF RID: 27839 RVA: 0x00022DFD File Offset: 0x00020FFD
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006CC0 RID: 27840 RVA: 0x00022E00 File Offset: 0x00021000
		public void Dispose()
		{
		}

		// Token: 0x06006CC1 RID: 27841 RVA: 0x00022E02 File Offset: 0x00021002
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06006CC2 RID: 27842 RVA: 0x00022E05 File Offset: 0x00021005
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04003E31 RID: 15921
		private BanService _banService;

		// Token: 0x04003E32 RID: 15922
		private IPopUpService _popUpService;
	}
}
