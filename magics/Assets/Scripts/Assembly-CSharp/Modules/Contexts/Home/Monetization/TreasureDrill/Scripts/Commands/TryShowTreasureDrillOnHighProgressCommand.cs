using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.Commands
{
	// Token: 0x020007B4 RID: 1972
	public class TryShowTreasureDrillOnHighProgressCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06003ED3 RID: 16083 RVA: 0x00014ADF File Offset: 0x00012CDF
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x00014AE2 File Offset: 0x00012CE2
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06003ED5 RID: 16085 RVA: 0x00014AE5 File Offset: 0x00012CE5
		// (set) Token: 0x06003ED6 RID: 16086 RVA: 0x00014AED File Offset: 0x00012CED
		public bool IsShowed { get; private set; }

		// Token: 0x06003ED7 RID: 16087 RVA: 0x00014AF6 File Offset: 0x00012CF6
		public TryShowTreasureDrillOnHighProgressCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x00014AFE File Offset: 0x00012CFE
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x00014B00 File Offset: 0x00012D00
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x00014B03 File Offset: 0x00012D03
		public void Dispose()
		{
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x00014B05 File Offset: 0x00012D05
		private bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x00014B08 File Offset: 0x00012D08
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x00014B0B File Offset: 0x00012D0B
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040023EB RID: 9195
		private TreasureDrillService _treasureDrillService;

		// Token: 0x040023EC RID: 9196
		private readonly ReturnToHomeSequenceService _returnHomeService;

		// Token: 0x040023ED RID: 9197
		private bool _isSkippable;
	}
}
