using System;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000827 RID: 2087
	public class ChooseOneSpecialOfferStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004318 RID: 17176 RVA: 0x0001620B File Offset: 0x0001440B
		public ChooseOneSpecialOfferStateService(ChooseOneSpecialOfferService ChooseOneSpecialOfferService, RemoteConfigs remoteConfigs, IPopUpService popUpService, IPlayerService playerService, AdService adService)
		{
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x00016213 File Offset: 0x00014413
		public void Initialize()
		{
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x00016215 File Offset: 0x00014415
		public void Dispose()
		{
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x00016217 File Offset: 0x00014417
		private ChooseOneSpecialOfferConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x00029DB4 File Offset: 0x00027FB4
		private ChooseOneSpecialOfferState GetState()
		{
			return ChooseOneSpecialOfferState.Disable;
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x0001621A File Offset: 0x0001441A
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x0001621D File Offset: 0x0001441D
		public bool CanShowChooseOneSpecialOffer()
		{
			return false;
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x00016220 File Offset: 0x00014420
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x00016223 File Offset: 0x00014423
		public bool IsDataWrong()
		{
			return false;
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x00016226 File Offset: 0x00014426
		public void UpdateState()
		{
		}

		// Token: 0x0400261F RID: 9759
		private ChooseOneSpecialOfferService _ChooseOneSpecialOfferService;

		// Token: 0x04002620 RID: 9760
		private IPlayerService _playerService;

		// Token: 0x04002621 RID: 9761
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002622 RID: 9762
		private IPopUpService _popUpService;

		// Token: 0x04002623 RID: 9763
		private ChooseOneSpecialOfferState _lastState;

		// Token: 0x04002624 RID: 9764
		private AdService _adService;
	}
}
