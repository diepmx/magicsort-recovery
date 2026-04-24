using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CF RID: 1999
	public class SpecialOfferStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003FD9 RID: 16345 RVA: 0x00014FF7 File Offset: 0x000131F7
		public SpecialOfferStateService(SpecialOfferService specialOfferService, RemoteConfigs remoteConfigs, IPopUpService popUpService, IPlayerService playerService)
		{
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x00014FFF File Offset: 0x000131FF
		public void Initialize()
		{
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x00015001 File Offset: 0x00013201
		public void Dispose()
		{
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x00015003 File Offset: 0x00013203
		public SpecialOfferConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x00029CAC File Offset: 0x00027EAC
		private SpecialOfferState GetState()
		{
			return SpecialOfferState.Disable;
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x00015006 File Offset: 0x00013206
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x00015009 File Offset: 0x00013209
		public bool CanShowSpecialOffer()
		{
			return false;
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x0001500C File Offset: 0x0001320C
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x0001500F File Offset: 0x0001320F
		public bool IsDataWrong()
		{
			return false;
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x00015012 File Offset: 0x00013212
		public void UpdateState()
		{
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x00015014 File Offset: 0x00013214
		public bool ShouldDownloadAssets()
		{
			return false;
		}

		// Token: 0x04002467 RID: 9319
		private SpecialOfferService _specialOfferService;

		// Token: 0x04002468 RID: 9320
		private IPlayerService _playerService;

		// Token: 0x04002469 RID: 9321
		private RemoteConfigs _remoteConfigs;

		// Token: 0x0400246A RID: 9322
		private IPopUpService _popUpService;

		// Token: 0x0400246B RID: 9323
		private SpecialOfferState _lastState;
	}
}
