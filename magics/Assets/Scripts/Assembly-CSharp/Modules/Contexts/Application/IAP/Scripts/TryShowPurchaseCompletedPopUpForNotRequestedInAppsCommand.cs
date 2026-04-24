using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BCE RID: 3022
	public class TryShowPurchaseCompletedPopUpForNotRequestedInAppsCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x0600686E RID: 26734 RVA: 0x00021CD6 File Offset: 0x0001FED6
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x0600686F RID: 26735 RVA: 0x00021CD9 File Offset: 0x0001FED9
		// (set) Token: 0x06006870 RID: 26736 RVA: 0x00021CE1 File Offset: 0x0001FEE1
		public bool IsShowed { get; private set; }

		// Token: 0x06006871 RID: 26737 RVA: 0x00021CEA File Offset: 0x0001FEEA
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06006872 RID: 26738 RVA: 0x00021CEC File Offset: 0x0001FEEC
		public void Dispose()
		{
		}

		// Token: 0x06006873 RID: 26739 RVA: 0x00021CEE File Offset: 0x0001FEEE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006874 RID: 26740 RVA: 0x00021CF1 File Offset: 0x0001FEF1
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06006875 RID: 26741 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04003CDB RID: 15579
		private IAPManager _iapManager;

		// Token: 0x04003CDC RID: 15580
		private IPopUpService _popUpService;
	}
}
