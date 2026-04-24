using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035B RID: 859
	public class TryShowDailyCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00006ABE File Offset: 0x00004CBE
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x00006AC1 File Offset: 0x00004CC1
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x00006AC4 File Offset: 0x00004CC4
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x00006ACC File Offset: 0x00004CCC
		public bool IsShowed { get; private set; }

		// Token: 0x06001275 RID: 4725 RVA: 0x00006AD5 File Offset: 0x00004CD5
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00006AD7 File Offset: 0x00004CD7
		public void Dispose()
		{
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00006AD9 File Offset: 0x00004CD9
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00006ADC File Offset: 0x00004CDC
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00006ADF File Offset: 0x00004CDF
		private bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00006AE2 File Offset: 0x00004CE2
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00006AE5 File Offset: 0x00004CE5
		private Task OpenDailyFirstShow()
		{
			return null;
		}
	}
}
