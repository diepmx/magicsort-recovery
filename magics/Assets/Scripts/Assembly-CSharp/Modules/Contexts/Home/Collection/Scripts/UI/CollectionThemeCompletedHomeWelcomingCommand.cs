using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A99 RID: 2713
	public class CollectionThemeCompletedHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06005C36 RID: 23606 RVA: 0x0001E0C6 File Offset: 0x0001C2C6
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06005C37 RID: 23607 RVA: 0x0001E0C9 File Offset: 0x0001C2C9
		// (set) Token: 0x06005C38 RID: 23608 RVA: 0x0001E0D1 File Offset: 0x0001C2D1
		public bool IsShowed { get; private set; }

		// Token: 0x06005C39 RID: 23609 RVA: 0x0001E0DA File Offset: 0x0001C2DA
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005C3A RID: 23610 RVA: 0x0001E0DC File Offset: 0x0001C2DC
		public void Dispose()
		{
		}

		// Token: 0x06005C3B RID: 23611 RVA: 0x0001E0DE File Offset: 0x0001C2DE
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005C3C RID: 23612 RVA: 0x0001E0E1 File Offset: 0x0001C2E1
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005C3D RID: 23613 RVA: 0x0001E0E4 File Offset: 0x0001C2E4
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04003585 RID: 13701
		private CollectionService _service;
	}
}
