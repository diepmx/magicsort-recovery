using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000846 RID: 2118
	public class TryShowMiniGamePopUpOpenCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x0600445C RID: 17500 RVA: 0x00016818 File Offset: 0x00014A18
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x0600445D RID: 17501 RVA: 0x0001681B File Offset: 0x00014A1B
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x0600445E RID: 17502 RVA: 0x0001681E File Offset: 0x00014A1E
		// (set) Token: 0x0600445F RID: 17503 RVA: 0x00016826 File Offset: 0x00014A26
		public bool IsShowed { get; private set; }

		// Token: 0x06004460 RID: 17504 RVA: 0x0001682F File Offset: 0x00014A2F
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x00016831 File Offset: 0x00014A31
		public void Dispose()
		{
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x00016833 File Offset: 0x00014A33
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x00016836 File Offset: 0x00014A36
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x00016839 File Offset: 0x00014A39
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x040026FD RID: 9981
		private MiniGameService _service;
	}
}
