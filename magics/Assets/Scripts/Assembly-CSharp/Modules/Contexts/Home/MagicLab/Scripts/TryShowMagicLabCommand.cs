using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200092A RID: 2346
	public class TryShowMagicLabCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06004E38 RID: 20024 RVA: 0x000198BA File Offset: 0x00017ABA
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06004E39 RID: 20025 RVA: 0x000198BD File Offset: 0x00017ABD
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06004E3A RID: 20026 RVA: 0x000198C0 File Offset: 0x00017AC0
		// (set) Token: 0x06004E3B RID: 20027 RVA: 0x000198C8 File Offset: 0x00017AC8
		public bool IsShowed { get; private set; }

		// Token: 0x06004E3D RID: 20029 RVA: 0x000198D9 File Offset: 0x00017AD9
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004E3E RID: 20030 RVA: 0x000198DB File Offset: 0x00017ADB
		public void Dispose()
		{
		}

		// Token: 0x06004E3F RID: 20031 RVA: 0x000198DD File Offset: 0x00017ADD
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004E40 RID: 20032 RVA: 0x000198E0 File Offset: 0x00017AE0
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004E41 RID: 20033 RVA: 0x000198E3 File Offset: 0x00017AE3
		private bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06004E42 RID: 20034 RVA: 0x000198E6 File Offset: 0x00017AE6
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04002CF5 RID: 11509
		private MagicLabService _magicLabService;
	}
}
