using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002FB RID: 763
	public class LevelFailedIterateAreYouSureContainersCommand : ICommand
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x000054DD File Offset: 0x000036DD
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x000054E5 File Offset: 0x000036E5
		public List<AreYouSureContainer> AreYouSureContainers { get; set; }

		// Token: 0x06000E02 RID: 3586 RVA: 0x000054EE File Offset: 0x000036EE
		private bool IsThereAnyContainerToShow(int index, int shownContainerCount)
		{
			return false;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x000054F1 File Offset: 0x000036F1
		private void InitializeAreYouSureContainers()
		{
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x000054F3 File Offset: 0x000036F3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x000054F6 File Offset: 0x000036F6
		public void Dispose()
		{
		}

		// Token: 0x04000709 RID: 1801
		private const int _maxShowContainerCount = 2;
	}
}
