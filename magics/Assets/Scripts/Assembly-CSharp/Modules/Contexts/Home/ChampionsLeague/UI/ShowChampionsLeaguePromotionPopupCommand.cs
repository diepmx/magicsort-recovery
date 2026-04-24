using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AD5 RID: 2773
	public class ShowChampionsLeaguePromotionPopupCommand : ICommand
	{
		// Token: 0x06005DAF RID: 23983 RVA: 0x0001E77C File Offset: 0x0001C97C
		public ShowChampionsLeaguePromotionPopupCommand(PromotionInfo promotionInfo, int rank, string eloName, int promotionCountOfElo)
		{
		}

		// Token: 0x06005DB0 RID: 23984 RVA: 0x0001E784 File Offset: 0x0001C984
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005DB1 RID: 23985 RVA: 0x0001E787 File Offset: 0x0001C987
		private Task Open()
		{
			return null;
		}

		// Token: 0x06005DB2 RID: 23986 RVA: 0x0001E78A File Offset: 0x0001C98A
		public void Dispose()
		{
		}

		// Token: 0x040036A8 RID: 13992
		private readonly string _eloName;

		// Token: 0x040036A9 RID: 13993
		private readonly PromotionInfo _promotionInfo;

		// Token: 0x040036AA RID: 13994
		private readonly int _rank;

		// Token: 0x040036AB RID: 13995
		private readonly int _promotionCountOfElo;
	}
}
