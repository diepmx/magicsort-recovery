using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.Commands
{
	// Token: 0x020007B5 RID: 1973
	public class TryShowTreasureDrillOnLowProgressCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x00014B0E File Offset: 0x00012D0E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06003EDF RID: 16095 RVA: 0x00014B11 File Offset: 0x00012D11
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x00014B14 File Offset: 0x00012D14
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x00014B1C File Offset: 0x00012D1C
		public bool IsShowed { get; private set; }

		// Token: 0x06003EE2 RID: 16098 RVA: 0x00014B25 File Offset: 0x00012D25
		public TryShowTreasureDrillOnLowProgressCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x00014B2D File Offset: 0x00012D2D
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x00014B2F File Offset: 0x00012D2F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x00014B32 File Offset: 0x00012D32
		private bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x00014B35 File Offset: 0x00012D35
		public void Dispose()
		{
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x00014B37 File Offset: 0x00012D37
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x00014B3A File Offset: 0x00012D3A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040023EF RID: 9199
		private TreasureDrillService _treasureDrillService;

		// Token: 0x040023F0 RID: 9200
		private readonly ReturnToHomeSequenceService _returnHomeService;

		// Token: 0x040023F1 RID: 9201
		private bool _isSkippable;
	}
}
