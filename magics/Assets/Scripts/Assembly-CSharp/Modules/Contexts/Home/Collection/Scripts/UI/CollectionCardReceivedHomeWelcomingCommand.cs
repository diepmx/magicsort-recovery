using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8A RID: 2698
	public class CollectionCardReceivedHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06005B9F RID: 23455 RVA: 0x0001DEEE File Offset: 0x0001C0EE
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06005BA0 RID: 23456 RVA: 0x0001DEF1 File Offset: 0x0001C0F1
		// (set) Token: 0x06005BA1 RID: 23457 RVA: 0x0001DEF9 File Offset: 0x0001C0F9
		public bool IsShowed { get; private set; }

		// Token: 0x06005BA2 RID: 23458 RVA: 0x0001DF02 File Offset: 0x0001C102
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005BA3 RID: 23459 RVA: 0x0001DF04 File Offset: 0x0001C104
		public void Dispose()
		{
		}

		// Token: 0x06005BA4 RID: 23460 RVA: 0x0001DF06 File Offset: 0x0001C106
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005BA5 RID: 23461 RVA: 0x0001DF09 File Offset: 0x0001C109
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005BA6 RID: 23462 RVA: 0x0001DF0C File Offset: 0x0001C10C
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x040034C9 RID: 13513
		private CollectionService _service;
	}
}
