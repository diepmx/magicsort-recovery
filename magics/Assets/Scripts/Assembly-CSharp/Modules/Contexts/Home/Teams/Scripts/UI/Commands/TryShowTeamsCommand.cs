using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x020005A0 RID: 1440
	public class TryShowTeamsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x06002B57 RID: 11095 RVA: 0x0000E67B File Offset: 0x0000C87B
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x0000E67D File Offset: 0x0000C87D
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x0000E680 File Offset: 0x0000C880
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x0000E683 File Offset: 0x0000C883
		// (set) Token: 0x06002B5B RID: 11099 RVA: 0x0000E68B File Offset: 0x0000C88B
		public bool IsShowed { get; private set; }

		// Token: 0x06002B5C RID: 11100 RVA: 0x0000E694 File Offset: 0x0000C894
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x0000E697 File Offset: 0x0000C897
		public void Dispose()
		{
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0000E699 File Offset: 0x0000C899
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0000E69C File Offset: 0x0000C89C
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
