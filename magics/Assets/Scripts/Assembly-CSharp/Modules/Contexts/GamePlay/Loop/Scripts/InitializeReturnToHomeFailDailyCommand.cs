using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000353 RID: 851
	public class InitializeReturnToHomeFailDailyCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x00006928 File Offset: 0x00004B28
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0000692B File Offset: 0x00004B2B
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0000692E File Offset: 0x00004B2E
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x00006936 File Offset: 0x00004B36
		public bool IsShowed { get; private set; }

		// Token: 0x0600120F RID: 4623 RVA: 0x0000693F File Offset: 0x00004B3F
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00006941 File Offset: 0x00004B41
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00006944 File Offset: 0x00004B44
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00006947 File Offset: 0x00004B47
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x0000694A File Offset: 0x00004B4A
		private void PrepareHomeUi()
		{
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0000694C File Offset: 0x00004B4C
		public void Dispose()
		{
		}
	}
}
