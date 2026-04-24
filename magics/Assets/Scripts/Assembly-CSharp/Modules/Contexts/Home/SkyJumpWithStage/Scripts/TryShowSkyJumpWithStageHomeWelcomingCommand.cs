using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200067F RID: 1663
	public class TryShowSkyJumpWithStageHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000108A4 File Offset: 0x0000EAA4
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000108A7 File Offset: 0x0000EAA7
		// (set) Token: 0x06003236 RID: 12854 RVA: 0x000108AF File Offset: 0x0000EAAF
		public bool IsShowed { get; private set; }

		// Token: 0x06003237 RID: 12855 RVA: 0x000108B8 File Offset: 0x0000EAB8
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x000108BA File Offset: 0x0000EABA
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000108BD File Offset: 0x0000EABD
		public void Dispose()
		{
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000108BF File Offset: 0x0000EABF
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x000108C2 File Offset: 0x0000EAC2
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
