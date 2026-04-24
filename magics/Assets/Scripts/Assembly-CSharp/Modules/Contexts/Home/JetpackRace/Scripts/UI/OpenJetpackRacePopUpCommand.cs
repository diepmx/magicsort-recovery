using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009D2 RID: 2514
	public class OpenJetpackRacePopUpCommand : ICommand
	{
		// Token: 0x0600551B RID: 21787 RVA: 0x0001BCA7 File Offset: 0x00019EA7
		public OpenJetpackRacePopUpCommand(JetpackRaceImpressionSource impressionSource)
		{
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x0001BCAF File Offset: 0x00019EAF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x0001BCB2 File Offset: 0x00019EB2
		public void Dispose()
		{
		}

		// Token: 0x040030DE RID: 12510
		private readonly JetpackRaceImpressionSource _impressionSource;
	}
}
