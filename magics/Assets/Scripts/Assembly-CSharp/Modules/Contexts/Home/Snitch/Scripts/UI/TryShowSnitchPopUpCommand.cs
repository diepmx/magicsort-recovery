using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000669 RID: 1641
	public class TryShowSnitchPopUpCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x000102B1 File Offset: 0x0000E4B1
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x000102B4 File Offset: 0x0000E4B4
		// (set) Token: 0x06003128 RID: 12584 RVA: 0x000102BC File Offset: 0x0000E4BC
		public bool IsShowed { get; set; }

		// Token: 0x06003129 RID: 12585 RVA: 0x000102C5 File Offset: 0x0000E4C5
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x000102C7 File Offset: 0x0000E4C7
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000102CA File Offset: 0x0000E4CA
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x000102CD File Offset: 0x0000E4CD
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x000102D0 File Offset: 0x0000E4D0
		public void Dispose()
		{
		}

		// Token: 0x04001BE5 RID: 7141
		private SnitchService _service;

		// Token: 0x04001BE6 RID: 7142
		private IPopUpService _popUpService;
	}
}
