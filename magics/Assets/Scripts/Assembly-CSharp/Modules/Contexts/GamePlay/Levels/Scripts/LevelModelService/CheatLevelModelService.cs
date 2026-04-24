using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x0200039D RID: 925
	public class CheatLevelModelService : IService, IInitializable, IDisposable
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x000071ED File Offset: 0x000053ED
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x000071F5 File Offset: 0x000053F5
		public string LevelId { get; set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x000071FE File Offset: 0x000053FE
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x00007206 File Offset: 0x00005406
		public int Variant { get; set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0000720F File Offset: 0x0000540F
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x00007217 File Offset: 0x00005417
		public int Difficulty { get; set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x00007220 File Offset: 0x00005420
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x00007228 File Offset: 0x00005428
		public LevelModel LevelModel { get; private set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x00007231 File Offset: 0x00005431
		// (set) Token: 0x0600143F RID: 5183 RVA: 0x00007239 File Offset: 0x00005439
		public bool IsCheatEnabled { get; set; }

		// Token: 0x06001440 RID: 5184 RVA: 0x00007242 File Offset: 0x00005442
		public CheatLevelModelService(IPlayerService playerService, LevelModelRemoteService levelModelRemoveService, LevelModelPersistenceService levelModelPersistenceService)
		{
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0000724A File Offset: 0x0000544A
		public void Initialize()
		{
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0000724C File Offset: 0x0000544C
		public void EnableCheat(string levelId)
		{
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0000724E File Offset: 0x0000544E
		public void EnableCheat(LevelModel levelModel)
		{
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00007250 File Offset: 0x00005450
		public void Dispose()
		{
		}

		// Token: 0x04000ADE RID: 2782
		private IPlayerService _playerService;

		// Token: 0x04000ADF RID: 2783
		private LevelModelRemoteService _levelModelRemoveService;

		// Token: 0x04000AE0 RID: 2784
		private LevelModelPersistenceService _levelModelPersistenceService;
	}
}
