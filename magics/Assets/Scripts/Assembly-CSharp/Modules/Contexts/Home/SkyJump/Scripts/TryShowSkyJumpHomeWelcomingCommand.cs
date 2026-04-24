using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B6 RID: 1718
	public class TryShowSkyJumpHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x00011909 File Offset: 0x0000FB09
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600350F RID: 13583 RVA: 0x0001190C File Offset: 0x0000FB0C
		// (set) Token: 0x06003510 RID: 13584 RVA: 0x00011914 File Offset: 0x0000FB14
		public bool IsShowed { get; private set; }

		// Token: 0x06003511 RID: 13585 RVA: 0x0001191D File Offset: 0x0000FB1D
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x0001191F File Offset: 0x0000FB1F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x00011922 File Offset: 0x0000FB22
		public void Dispose()
		{
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x00011924 File Offset: 0x0000FB24
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x00011927 File Offset: 0x0000FB27
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
