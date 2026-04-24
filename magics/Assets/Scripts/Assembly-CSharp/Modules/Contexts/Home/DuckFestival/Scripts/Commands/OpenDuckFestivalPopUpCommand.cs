using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.DuckFestival.Scripts.Commands
{
	// Token: 0x02000A47 RID: 2631
	public class OpenDuckFestivalPopUpCommand : ICommand
	{
		// Token: 0x0600593F RID: 22847 RVA: 0x0001D366 File Offset: 0x0001B566
		public OpenDuckFestivalPopUpCommand(DuckFestivalPopUpImpressionSource source)
		{
		}

		// Token: 0x06005940 RID: 22848 RVA: 0x0001D36E File Offset: 0x0001B56E
		private PopUpArguments GetPopUpArgumentsFor(DuckFestivalPopupStateType popUpToShow)
		{
			return null;
		}

		// Token: 0x06005941 RID: 22849 RVA: 0x0001D371 File Offset: 0x0001B571
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005942 RID: 22850 RVA: 0x0001D374 File Offset: 0x0001B574
		private Task<bool> TryClaimEvent()
		{
			return null;
		}

		// Token: 0x06005943 RID: 22851 RVA: 0x0001D377 File Offset: 0x0001B577
		private Task TryGiveRewards()
		{
			return null;
		}

		// Token: 0x06005944 RID: 22852 RVA: 0x0001D37A File Offset: 0x0001B57A
		private void UpdateLobbyButton()
		{
		}

		// Token: 0x06005945 RID: 22853 RVA: 0x0001D37C File Offset: 0x0001B57C
		public void Dispose()
		{
		}

		// Token: 0x04003345 RID: 13125
		private readonly DuckFestivalPopUpImpressionSource _source;

		// Token: 0x04003346 RID: 13126
		private DuckFestivalLobbyButton _lobbyButton;

		// Token: 0x04003347 RID: 13127
		private RewardService _rewardService;

		// Token: 0x04003348 RID: 13128
		private DuckFestivalService _service;

		// Token: 0x04003349 RID: 13129
		private IPopUpService _popupService;
	}
}
