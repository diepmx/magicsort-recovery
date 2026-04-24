using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts.Commands
{
	// Token: 0x02000773 RID: 1907
	public class TryShowWelcomeBackReturnToHomeCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06003C15 RID: 15381 RVA: 0x00013C53 File Offset: 0x00011E53
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003C16 RID: 15382 RVA: 0x00013C56 File Offset: 0x00011E56
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06003C17 RID: 15383 RVA: 0x00013C59 File Offset: 0x00011E59
		// (set) Token: 0x06003C18 RID: 15384 RVA: 0x00013C61 File Offset: 0x00011E61
		public bool IsShowed { get; private set; }

		// Token: 0x06003C19 RID: 15385 RVA: 0x00013C6A File Offset: 0x00011E6A
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x00013C6C File Offset: 0x00011E6C
		public void Dispose()
		{
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x00013C6E File Offset: 0x00011E6E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x00013C71 File Offset: 0x00011E71
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x00013C74 File Offset: 0x00011E74
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04002287 RID: 8839
		private WelcomeBackService _welcomeBackService;
	}
}
