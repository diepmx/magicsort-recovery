using System;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C19 RID: 3097
	public class BanStateService : IInitializable
	{
		// Token: 0x06006CB5 RID: 27829 RVA: 0x00022DD2 File Offset: 0x00020FD2
		public void Initialize()
		{
		}

		// Token: 0x06006CB6 RID: 27830 RVA: 0x00022DD4 File Offset: 0x00020FD4
		public bool ShouldFetchBanState()
		{
			return false;
		}

		// Token: 0x06006CB7 RID: 27831 RVA: 0x00022DD7 File Offset: 0x00020FD7
		public bool UserBanned()
		{
			return false;
		}

		// Token: 0x06006CB8 RID: 27832 RVA: 0x00022DDA File Offset: 0x00020FDA
		public void SetState(BanState state)
		{
		}

		// Token: 0x06006CB9 RID: 27833 RVA: 0x00022DDC File Offset: 0x00020FDC
		public bool ShouldShowBanPopup()
		{
			return false;
		}

		// Token: 0x04003E2F RID: 15919
		private BanState _banState;
	}
}
