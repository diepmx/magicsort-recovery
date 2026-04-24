using System;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C17 RID: 3095
	public class BanService : IRestartableService, IService, IInitializable, IDisposable, ISecondUpdate
	{
		// Token: 0x06006CAF RID: 27823 RVA: 0x00022DBF File Offset: 0x00020FBF
		public BanService(CustomUpdater customUpdater, BanRemoteService remoteService, BanStateService stateService)
		{
		}

		// Token: 0x06006CB0 RID: 27824 RVA: 0x00022DC7 File Offset: 0x00020FC7
		public void Initialize()
		{
		}

		// Token: 0x06006CB1 RID: 27825 RVA: 0x00022DC9 File Offset: 0x00020FC9
		public void Dispose()
		{
		}

		// Token: 0x06006CB2 RID: 27826 RVA: 0x00022DCB File Offset: 0x00020FCB
		public void SecondUpdate()
		{
		}

		// Token: 0x06006CB3 RID: 27827 RVA: 0x00022DCD File Offset: 0x00020FCD
		public void FetchBanState()
		{
		}

		// Token: 0x06006CB4 RID: 27828 RVA: 0x00022DCF File Offset: 0x00020FCF
		public bool ShouldShowBanPopup()
		{
			return false;
		}

		// Token: 0x04003E26 RID: 15910
		private CustomUpdater _customUpdater;

		// Token: 0x04003E27 RID: 15911
		private BanRemoteService _remoteService;

		// Token: 0x04003E28 RID: 15912
		private BanStateService _stateService;

		// Token: 0x04003E29 RID: 15913
		private NetworkReachability _reachability;

		// Token: 0x04003E2A RID: 15914
		private bool _fetching;
	}
}
