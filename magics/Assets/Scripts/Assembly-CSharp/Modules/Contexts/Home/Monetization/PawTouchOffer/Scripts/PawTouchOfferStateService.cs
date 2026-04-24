using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007C2 RID: 1986
	public class PawTouchOfferStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06003F56 RID: 16214 RVA: 0x00014D97 File Offset: 0x00012F97
		private PawTouchOfferService Service { get; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06003F57 RID: 16215 RVA: 0x00014D9F File Offset: 0x00012F9F
		private PawTouchOfferDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x00014DA2 File Offset: 0x00012FA2
		public PawTouchOfferStateService(PawTouchOfferService service, IPlayerService playerService, InventoryService inventoryService)
		{
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x00014DAA File Offset: 0x00012FAA
		public void Initialize()
		{
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x00014DAC File Offset: 0x00012FAC
		public void Dispose()
		{
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x00014DAE File Offset: 0x00012FAE
		public void UpdateState()
		{
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x00029C4C File Offset: 0x00027E4C
		private PawTouchOfferStateService.PawTouchOfferState GetState()
		{
			return PawTouchOfferStateService.PawTouchOfferState.Disabled;
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x00029C64 File Offset: 0x00027E64
		private PawTouchOfferStateService.PawTouchOfferContainerState GetContainerState()
		{
			return PawTouchOfferStateService.PawTouchOfferContainerState.NotVisible;
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x00014DB0 File Offset: 0x00012FB0
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00014DB3 File Offset: 0x00012FB3
		public bool ShouldShowPlayOnContainer()
		{
			return false;
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x00014DB6 File Offset: 0x00012FB6
		public bool CanPurchaseOffer()
		{
			return false;
		}

		// Token: 0x06003F61 RID: 16225 RVA: 0x00014DB9 File Offset: 0x00012FB9
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x0400241A RID: 9242
		private const int MaxCoinAmountToShow = 2000;

		// Token: 0x0400241C RID: 9244
		private readonly IPlayerService _playerService;

		// Token: 0x0400241D RID: 9245
		private readonly InventoryService _inventoryService;

		// Token: 0x0400241E RID: 9246
		private PawTouchOfferStateService.PawTouchOfferState _lastState;

		// Token: 0x02000FE6 RID: 4070
		private enum PawTouchOfferState
		{
			// Token: 0x04004B19 RID: 19225
			Disabled,
			// Token: 0x04004B1A RID: 19226
			Active,
			// Token: 0x04004B1B RID: 19227
			Claimed,
			// Token: 0x04004B1C RID: 19228
			WaitForInvalidation,
			// Token: 0x04004B1D RID: 19229
			InvalidEvent
		}

		// Token: 0x02000FE7 RID: 4071
		private enum PawTouchOfferContainerState
		{
			// Token: 0x04004B1F RID: 19231
			NotVisible,
			// Token: 0x04004B20 RID: 19232
			Visible
		}
	}
}
