using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000B02 RID: 2818
	public class OpenBroomStreakPopUpCommand : ICommand
	{
		// Token: 0x060060A0 RID: 24736 RVA: 0x0001F83B File Offset: 0x0001DA3B
		public OpenBroomStreakPopUpCommand(BroomStreakSource impressionSource)
		{
		}

		// Token: 0x060060A1 RID: 24737 RVA: 0x0001F843 File Offset: 0x0001DA43
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060060A2 RID: 24738 RVA: 0x0001F846 File Offset: 0x0001DA46
		public void Dispose()
		{
		}

		// Token: 0x040037D8 RID: 14296
		private readonly BroomStreakSource _impressionSource;
	}
}
