using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x0200094F RID: 2383
	public class TryPlayMagicBottleCongratsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06004FA0 RID: 20384 RVA: 0x00019FA0 File Offset: 0x000181A0
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06004FA1 RID: 20385 RVA: 0x00019FA3 File Offset: 0x000181A3
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x00019FA6 File Offset: 0x000181A6
		// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x00019FAE File Offset: 0x000181AE
		public bool IsShowed { get; private set; }

		// Token: 0x06004FA4 RID: 20388 RVA: 0x00019FB7 File Offset: 0x000181B7
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x00019FB9 File Offset: 0x000181B9
		public void Dispose()
		{
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x00019FBB File Offset: 0x000181BB
		private bool ShouldOpenCongratsPopup()
		{
			return false;
		}

		// Token: 0x06004FA7 RID: 20391 RVA: 0x00019FBE File Offset: 0x000181BE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x00019FC1 File Offset: 0x000181C1
		private Task PlayMagicBottleCongrats()
		{
			return null;
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x00019FC4 File Offset: 0x000181C4
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x00019FC7 File Offset: 0x000181C7
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04002DCA RID: 11722
		private MagicBottleService _magicBottleService;

		// Token: 0x04002DCB RID: 11723
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfigModel;
	}
}
