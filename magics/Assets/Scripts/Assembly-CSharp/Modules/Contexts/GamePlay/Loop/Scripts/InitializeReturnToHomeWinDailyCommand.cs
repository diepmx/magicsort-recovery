using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000355 RID: 853
	public class InitializeReturnToHomeWinDailyCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00006984 File Offset: 0x00004B84
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x00006987 File Offset: 0x00004B87
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0000698A File Offset: 0x00004B8A
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x00006992 File Offset: 0x00004B92
		public bool IsShowed { get; private set; }

		// Token: 0x06001225 RID: 4645 RVA: 0x0000699B File Offset: 0x00004B9B
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0000699D File Offset: 0x00004B9D
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x000069A0 File Offset: 0x00004BA0
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x000069A3 File Offset: 0x00004BA3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x000069A6 File Offset: 0x00004BA6
		private void PrepareHomeUi()
		{
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000069A8 File Offset: 0x00004BA8
		public void Dispose()
		{
		}
	}
}
