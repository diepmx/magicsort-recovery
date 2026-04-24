using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.LevelQuitPopUpNS.Scripts
{
	// Token: 0x020002F5 RID: 757
	public class LevelQuitIterateAreYouSureContainersCommand : ICommand
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0000545A File Offset: 0x0000365A
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00005462 File Offset: 0x00003662
		public List<AreYouSureContainer> AreYouSureContainers { get; set; }

		// Token: 0x06000DDF RID: 3551 RVA: 0x0000546B File Offset: 0x0000366B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0000546E File Offset: 0x0000366E
		public void Dispose()
		{
		}

		// Token: 0x040006F6 RID: 1782
		private const int _maxShowContainerCount = 2;
	}
}
