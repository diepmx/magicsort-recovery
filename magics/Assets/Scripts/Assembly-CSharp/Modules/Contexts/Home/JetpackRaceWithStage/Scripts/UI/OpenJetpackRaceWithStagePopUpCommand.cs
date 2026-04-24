using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x020009A4 RID: 2468
	public class OpenJetpackRaceWithStagePopUpCommand : ICommand
	{
		// Token: 0x060052F3 RID: 21235 RVA: 0x0001B093 File Offset: 0x00019293
		public OpenJetpackRaceWithStagePopUpCommand(JetpackRaceWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x0001B09B File Offset: 0x0001929B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x0001B09E File Offset: 0x0001929E
		public void Dispose()
		{
		}

		// Token: 0x04002FBE RID: 12222
		private readonly JetpackRaceWithStageImpressionSource _impressionSource;
	}
}
