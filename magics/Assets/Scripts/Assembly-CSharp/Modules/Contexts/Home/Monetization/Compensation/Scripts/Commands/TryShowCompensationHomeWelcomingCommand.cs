using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts.Commands
{
	// Token: 0x0200081B RID: 2075
	public class TryShowCompensationHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600429F RID: 17055 RVA: 0x00015F76 File Offset: 0x00014176
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060042A0 RID: 17056 RVA: 0x00015F79 File Offset: 0x00014179
		// (set) Token: 0x060042A1 RID: 17057 RVA: 0x00015F81 File Offset: 0x00014181
		public bool IsShowed { get; private set; }

		// Token: 0x060042A2 RID: 17058 RVA: 0x00015F8A File Offset: 0x0001418A
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x00015F8C File Offset: 0x0001418C
		public void Dispose()
		{
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x00015F8E File Offset: 0x0001418E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x00015F91 File Offset: 0x00014191
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x00015F94 File Offset: 0x00014194
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040025EC RID: 9708
		private CompensationService _compensationService;
	}
}
