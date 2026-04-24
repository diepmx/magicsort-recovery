using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000352 RID: 850
	public class InitializeReturnToHomeCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x000068FA File Offset: 0x00004AFA
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x000068FD File Offset: 0x00004AFD
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x00006900 File Offset: 0x00004B00
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x00006908 File Offset: 0x00004B08
		public bool IsShowed { get; private set; }

		// Token: 0x06001204 RID: 4612 RVA: 0x00006911 File Offset: 0x00004B11
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00006913 File Offset: 0x00004B13
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00006916 File Offset: 0x00004B16
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00006919 File Offset: 0x00004B19
		private void PrepareHomeUi()
		{
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0000691B File Offset: 0x00004B1B
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0000691E File Offset: 0x00004B1E
		public void Dispose()
		{
		}
	}
}
