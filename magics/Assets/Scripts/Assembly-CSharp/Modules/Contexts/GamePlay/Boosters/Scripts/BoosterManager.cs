using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.GamePlay.Systems.Scripts.WinOrStuck;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003BC RID: 956
	public class BoosterManager
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x00007774 File Offset: 0x00005974
		public BoosterStats BoosterStats
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00007777 File Offset: 0x00005977
		public BoosterManager(SelectionSystem selectionSystem, BottleCollections bottleCollections, GameplayInputSystem gameplayInputSystem, LevelWinOrStuckSystem levelWinOrStuckSystem)
		{
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0000777F File Offset: 0x0000597F
		private bool CanUseUndo()
		{
			return false;
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x00007782 File Offset: 0x00005982
		private bool CanUseShuffleOrReveal()
		{
			return false;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x00007785 File Offset: 0x00005985
		private bool CanUseExtraBottleBooster()
		{
			return false;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00007788 File Offset: 0x00005988
		private bool CanUseMegaShuffle()
		{
			return false;
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0000778B File Offset: 0x0000598B
		private bool IsBoardStopped()
		{
			return false;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0000778E File Offset: 0x0000598E
		private void Undo()
		{
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00007790 File Offset: 0x00005990
		private void Shuffle()
		{
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00007792 File Offset: 0x00005992
		private void Reveal()
		{
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x00007794 File Offset: 0x00005994
		private void OnSelectionBackgroundShowStarted(InputMode inputMode)
		{
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x00007796 File Offset: 0x00005996
		private void OnSelectionBackgroundHideStarted()
		{
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x00007798 File Offset: 0x00005998
		private void OnSelectionBackgroundHideEnd()
		{
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0000779A File Offset: 0x0000599A
		private bool HasBottleCanShuffle()
		{
			return false;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0000779D File Offset: 0x0000599D
		private bool HasBottleCanReveal()
		{
			return false;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000077A0 File Offset: 0x000059A0
		public static bool CanUseRevealBooster(BottleItem bottleItem)
		{
			return false;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x000077A3 File Offset: 0x000059A3
		public static bool CanUseShuffleBooster(BottleItem bottleItem)
		{
			return false;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000077A6 File Offset: 0x000059A6
		private Task UseShuffleBooster(BottleItem selectedBottle)
		{
			return null;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000077A9 File Offset: 0x000059A9
		private Task UseRevealBooster(BottleItem selectedBottle)
		{
			return null;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000077AC File Offset: 0x000059AC
		private void AddExtraBottle()
		{
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x000077AE File Offset: 0x000059AE
		private void UseMegaShuffle()
		{
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x000077B0 File Offset: 0x000059B0
		public bool TryUseBooster(CurrencyType currencyType)
		{
			return false;
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000077B3 File Offset: 0x000059B3
		private bool CanUseBooster(CurrencyType currencyType)
		{
			return false;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x000077B6 File Offset: 0x000059B6
		private void UseBooster(CurrencyType currencyType)
		{
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x000077B8 File Offset: 0x000059B8
		public void TryIntroduceNewBooster()
		{
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000077BA File Offset: 0x000059BA
		private bool ShouldShowRevealTutorial()
		{
			return false;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x000077BD File Offset: 0x000059BD
		private void StartRevealTutorial()
		{
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x000077BF File Offset: 0x000059BF
		private bool ShouldShowMegaShuffleTutorial()
		{
			return false;
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000077C2 File Offset: 0x000059C2
		private void StartMegaShuffleTutorial()
		{
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x000077C4 File Offset: 0x000059C4
		public void Deinitialize()
		{
		}

		// Token: 0x04000B73 RID: 2931
		private readonly SelectionSystem _selectionSystem;

		// Token: 0x04000B74 RID: 2932
		private readonly BottleCollections _bottleCollections;

		// Token: 0x04000B75 RID: 2933
		private readonly GameplayInputSystem _gameplayInputSystem;

		// Token: 0x04000B76 RID: 2934
		private readonly LevelWinOrStuckSystem _levelWinOrStuckSystem;

		// Token: 0x04000B77 RID: 2935
		private readonly BoosterStats _boosterStats;

		// Token: 0x04000B78 RID: 2936
		private readonly MegaShuffleManager _megaShuffleManager;
	}
}
