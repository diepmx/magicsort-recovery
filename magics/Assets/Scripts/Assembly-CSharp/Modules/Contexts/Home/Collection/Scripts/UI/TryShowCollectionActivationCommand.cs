using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA7 RID: 2727
	public class TryShowCollectionActivationCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06005CBA RID: 23738 RVA: 0x0001E380 File Offset: 0x0001C580
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06005CBB RID: 23739 RVA: 0x0001E383 File Offset: 0x0001C583
		// (set) Token: 0x06005CBC RID: 23740 RVA: 0x0001E38B File Offset: 0x0001C58B
		public bool IsShowed { get; private set; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06005CBD RID: 23741 RVA: 0x0001E394 File Offset: 0x0001C594
		public bool IsShowPopup { get; }

		// Token: 0x06005CBE RID: 23742 RVA: 0x0001E39C File Offset: 0x0001C59C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005CBF RID: 23743 RVA: 0x0001E39E File Offset: 0x0001C59E
		public void Dispose()
		{
		}

		// Token: 0x06005CC0 RID: 23744 RVA: 0x0001E3A0 File Offset: 0x0001C5A0
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005CC1 RID: 23745 RVA: 0x0001E3A3 File Offset: 0x0001C5A3
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005CC2 RID: 23746 RVA: 0x0001E3A6 File Offset: 0x0001C5A6
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x040035EB RID: 13803
		private CollectionService _service;
	}
}
