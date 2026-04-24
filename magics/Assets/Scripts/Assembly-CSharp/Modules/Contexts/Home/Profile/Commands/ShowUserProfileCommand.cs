using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Profile.Commands
{
	// Token: 0x0200074D RID: 1869
	public class ShowUserProfileCommand : ICommand
	{
		// Token: 0x06003AB6 RID: 15030 RVA: 0x000135EF File Offset: 0x000117EF
		public ShowUserProfileCommand(string userPublicId, ShowProfileCommandSource source, bool canShowAddFriend)
		{
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x000135F7 File Offset: 0x000117F7
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x000135FA File Offset: 0x000117FA
		public void Dispose()
		{
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x000135FC File Offset: 0x000117FC
		private Task<UserProfileModel> FetchUserProfile()
		{
			return null;
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x000135FF File Offset: 0x000117FF
		private void ShowUserProfilePopup()
		{
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x00013601 File Offset: 0x00011801
		private void ShowOtherUserProfilePopup(UserProfileModel profile)
		{
		}

		// Token: 0x040021B6 RID: 8630
		private readonly string _userPublicId;

		// Token: 0x040021B7 RID: 8631
		private readonly IPopUpService _popUpService;

		// Token: 0x040021B8 RID: 8632
		private readonly ProfileSpriteCacheService _cacheService;

		// Token: 0x040021B9 RID: 8633
		private readonly ShowProfileCommandSource _source;

		// Token: 0x040021BA RID: 8634
		private readonly bool _canShowAddFriend;
	}
}
