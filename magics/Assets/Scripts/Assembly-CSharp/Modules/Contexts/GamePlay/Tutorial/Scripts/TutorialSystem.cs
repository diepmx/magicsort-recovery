using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.GamePlay.UI.Common.Scripts;

namespace Modules.Contexts.GamePlay.Tutorial.Scripts
{
	// Token: 0x0200032C RID: 812
	public class TutorialSystem
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x000058F6 File Offset: 0x00003AF6
		public TutorialSystem(BottleCollections bottleCollections, SelectionSystem selectionSystem)
		{
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000058FE File Offset: 0x00003AFE
		private void OnPlayLevelEntranceAnimationSignal(int _)
		{
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00005900 File Offset: 0x00003B00
		private void OnBottleCollectionsEntranceCompleted()
		{
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00005902 File Offset: 0x00003B02
		private void StartFirstTutorial()
		{
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00005904 File Offset: 0x00003B04
		private void OnSelectedOriginBottleForFirstTutorial(BottleItem selectedBottle)
		{
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00005906 File Offset: 0x00003B06
		private void OnSelectedTargetForFirstTutorial()
		{
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00005908 File Offset: 0x00003B08
		private void CompleteFirstTutorial()
		{
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0000590A File Offset: 0x00003B0A
		private void StartSecondTutorialAsync()
		{
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0000590C File Offset: 0x00003B0C
		private void RecalculateSelections(BottleItem selectedBottle)
		{
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0000590E File Offset: 0x00003B0E
		private void RecalculateSelections()
		{
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00005910 File Offset: 0x00003B10
		private void CompleteSecondTutorial()
		{
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00005912 File Offset: 0x00003B12
		public void Deinitialize()
		{
		}

		// Token: 0x04000860 RID: 2144
		private GamePlayUI _gamePlayUI;

		// Token: 0x04000861 RID: 2145
		private SelectionView _selectionView;

		// Token: 0x04000862 RID: 2146
		private InLevelTextDisplayer _inLevelTextDisplayer;

		// Token: 0x04000863 RID: 2147
		private BottleCollections _bottleCollections;

		// Token: 0x04000864 RID: 2148
		private SelectionSystem _selectionSystem;

		// Token: 0x04000865 RID: 2149
		private bool _inFirstTutorial;

		// Token: 0x04000866 RID: 2150
		private bool _inSecondTutorial;
	}
}
