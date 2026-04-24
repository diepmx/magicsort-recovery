using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Contexts.Home.Daily.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.DailyLevels
{
	// Token: 0x020003B3 RID: 947
	public class DailyLevelManager : ILevelManager, IService, IInitializable, IDisposable
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x000286CC File Offset: 0x000268CC
		public LevelState LevelState
		{
			get
			{
				return LevelState.None;
			}
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000075F7 File Offset: 0x000057F7
		public DailyLevelManager(AdService adService, ILevelModelService levelModelService, IPlayerService playerService, DailyService dailyService)
		{
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x000075FF File Offset: 0x000057FF
		public void Initialize()
		{
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00007601 File Offset: 0x00005801
		public void StartLevel()
		{
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x00007603 File Offset: 0x00005803
		public void PauseLevel()
		{
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00007605 File Offset: 0x00005805
		public void ResumeLevel()
		{
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00007607 File Offset: 0x00005807
		public void StuckLevel(StuckType stuckType)
		{
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00007609 File Offset: 0x00005809
		public void PlayOnLevel(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x0000760B File Offset: 0x0000580B
		public void LoseLevel()
		{
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x0000760D File Offset: 0x0000580D
		public void QuitLevel()
		{
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0000760F File Offset: 0x0000580F
		public void WinLevel()
		{
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00007611 File Offset: 0x00005811
		public ALevel GetLevel()
		{
			return null;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00007614 File Offset: 0x00005814
		public void TryIntroduceNewBlocker()
		{
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x00007616 File Offset: 0x00005816
		public bool HasNewBlockerToIntroduce()
		{
			return false;
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x00007619 File Offset: 0x00005819
		public void EndLevel()
		{
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0000761B File Offset: 0x0000581B
		public void Dispose()
		{
		}

		// Token: 0x04000B54 RID: 2900
		private readonly ILevelModelService _levelModelService;

		// Token: 0x04000B55 RID: 2901
		private readonly IPlayerService _playerService;

		// Token: 0x04000B56 RID: 2902
		private readonly AdService _adService;

		// Token: 0x04000B57 RID: 2903
		private readonly DailyService _dailyService;

		// Token: 0x04000B58 RID: 2904
		private ALevel _level;

		// Token: 0x04000B59 RID: 2905
		private LevelState _levelState;

		// Token: 0x04000B5A RID: 2906
		private LevelAndLevelConfigModel _levelAndLevelConfigModel;
	}
}
