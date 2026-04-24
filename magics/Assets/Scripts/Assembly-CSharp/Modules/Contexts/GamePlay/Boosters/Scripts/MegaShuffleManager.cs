using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C0 RID: 960
	public class MegaShuffleManager
	{
		// Token: 0x06001568 RID: 5480 RVA: 0x000077F4 File Offset: 0x000059F4
		public Task<bool> TryShuffleBoard(BottleCollections bottleCollections)
		{
			return null;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000077F7 File Offset: 0x000059F7
		public bool CanUseMegaShuffle(BottleCollections bottleCollections)
		{
			return false;
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000286E4 File Offset: 0x000268E4
		public ValueTuple<MegaShuffleManager.MegaShuffleBoard, List<BottleItem>> GetInitialColorBlocks(BottleCollections bottleCollections)
		{
			return default(ValueTuple<MegaShuffleManager.MegaShuffleBoard, List<BottleItem>>);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000077FA File Offset: 0x000059FA
		public void ApplyInitialBoard(MegaShuffleManager.MegaShuffleBoard initialBoard, List<BottleItem> availableBottles)
		{
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000077FC File Offset: 0x000059FC
		private Task<bool> ShuffleBoard(List<BottleItem> availableBottles, BottleCollection bottleCollection)
		{
			return null;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000077FF File Offset: 0x000059FF
		private List<ValueTuple<int, bool>> GetBottleSizes(List<BottleItem> availableBottles, HashSet<ColorId> movableColors)
		{
			return null;
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00007802 File Offset: 0x00005A02
		private HashSet<ColorId> GetValidMoveColors(BottleCollection bottleCollection)
		{
			return null;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00007805 File Offset: 0x00005A05
		private void PlaceShuffledBottles(List<BottleItem> candidates, MegaShuffleManager.MegaShuffleBoard finalBoard)
		{
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00007807 File Offset: 0x00005A07
		private void AddExcludedColors(MegaShuffleManager.MegaShuffleBoard board, List<BottleItem> candidates, HashSet<ColorId> duplicatedTopColors)
		{
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00007809 File Offset: 0x00005A09
		private List<BottleItem> FindAvailableBottleForMegaShuffle(BottleCollection bottleCollection)
		{
			return null;
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0000780C File Offset: 0x00005A0C
		private List<MegaShuffleManager.ColorBlock> GetColorBlocks(List<BottleItem> bottles, HashSet<ColorId> duplicatedTopColors)
		{
			return null;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0000780F File Offset: 0x00005A0F
		private bool IsColorSameAsTagColor(BottleItem bottleItem, ColorId colorId)
		{
			return false;
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00007812 File Offset: 0x00005A12
		private void BuildVirtualBoardFromColorBlocksRandom(MegaShuffleManager.MegaShuffleBoard board, List<MegaShuffleManager.ColorBlock> colorBlocks, List<ValueTuple<int, bool>> bottleSizes)
		{
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00007814 File Offset: 0x00005A14
		private void ShuffleBlocksInBottle(MegaShuffleManager.MegaShuffleBottle bottle)
		{
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00007816 File Offset: 0x00005A16
		private void ShuffleColorBlocks(List<MegaShuffleManager.ColorBlock> list)
		{
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00007818 File Offset: 0x00005A18
		private void BuildVirtualBoardFromColorBlocks(MegaShuffleManager.MegaShuffleBoard board, List<MegaShuffleManager.ColorBlock> colorBlocks, List<ValueTuple<int, bool>> bottleSizes)
		{
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0000781A File Offset: 0x00005A1A
		private static bool MinimizeOneBottle(List<ValueTuple<int, bool>> bottleSizesCopy, int maxCapacity)
		{
			return false;
		}

		// Token: 0x04000B8A RID: 2954
		private int _shuffleRetryCount;

		// Token: 0x04000B8B RID: 2955
		private const bool _megaShuffleUseNewAlgorithm = true;

		// Token: 0x04000B8C RID: 2956
		private const bool _megaShuffleEmptyOneBottle = true;

		// Token: 0x04000B8D RID: 2957
		private bool _shouldEmptyOneBottle;

		// Token: 0x02000E37 RID: 3639
		public class MegaShuffleBoard
		{
			// Token: 0x170016DD RID: 5853
			// (get) Token: 0x06007BF0 RID: 31728 RVA: 0x00025580 File Offset: 0x00023780
			public List<MegaShuffleManager.MegaShuffleBottle> Bottles { get; }

			// Token: 0x06007BF1 RID: 31729 RVA: 0x00025588 File Offset: 0x00023788
			public MegaShuffleBoard(int initialCapacity = 0)
			{
			}

			// Token: 0x06007BF2 RID: 31730 RVA: 0x00025590 File Offset: 0x00023790
			public void Clear()
			{
			}

			// Token: 0x06007BF3 RID: 31731 RVA: 0x00025592 File Offset: 0x00023792
			public void CopyFrom(MegaShuffleManager.MegaShuffleBoard other)
			{
			}

			// Token: 0x06007BF4 RID: 31732 RVA: 0x00025594 File Offset: 0x00023794
			public int GetBoardScore(bool useNewAlgorithm)
			{
				return 0;
			}

			// Token: 0x06007BF5 RID: 31733 RVA: 0x00025597 File Offset: 0x00023797
			private int GetTotalColorBlockCountScore()
			{
				return 0;
			}

			// Token: 0x06007BF6 RID: 31734 RVA: 0x0002559A File Offset: 0x0002379A
			private int GetGreedyBoardScore()
			{
				return 0;
			}

			// Token: 0x06007BF7 RID: 31735 RVA: 0x0002559D File Offset: 0x0002379D
			public bool AreBoardsEqual(MegaShuffleManager.MegaShuffleBoard b)
			{
				return false;
			}
		}

		// Token: 0x02000E38 RID: 3640
		public class MegaShuffleBottle
		{
			// Token: 0x170016DE RID: 5854
			// (get) Token: 0x06007BF8 RID: 31736 RVA: 0x000255A0 File Offset: 0x000237A0
			public List<ColorId> Colors { get; }

			// Token: 0x06007BF9 RID: 31737 RVA: 0x000255A8 File Offset: 0x000237A8
			public void AddColorBlock(MegaShuffleManager.ColorBlock block)
			{
			}

			// Token: 0x06007BFA RID: 31738 RVA: 0x000255AA File Offset: 0x000237AA
			public void ClearColors()
			{
			}

			// Token: 0x06007BFB RID: 31739 RVA: 0x000255AC File Offset: 0x000237AC
			public void SetColors(List<ColorId> newColors)
			{
			}

			// Token: 0x06007BFC RID: 31740 RVA: 0x000255AE File Offset: 0x000237AE
			public int GetColorBlockCount()
			{
				return 0;
			}

			// Token: 0x06007BFD RID: 31741 RVA: 0x000255B1 File Offset: 0x000237B1
			public int GetScore()
			{
				return 0;
			}

			// Token: 0x06007BFE RID: 31742 RVA: 0x000255B4 File Offset: 0x000237B4
			private int GetBlockScore(int height)
			{
				return 0;
			}

			// Token: 0x06007BFF RID: 31743 RVA: 0x000255B7 File Offset: 0x000237B7
			public void PrependColor(ColorId colorId, int height)
			{
			}

			// Token: 0x06007C00 RID: 31744 RVA: 0x000255B9 File Offset: 0x000237B9
			public void AppendColor(ColorId colorId, int height)
			{
			}
		}

		// Token: 0x02000E39 RID: 3641
		public class ColorBlock
		{
			// Token: 0x170016DF RID: 5855
			// (get) Token: 0x06007C02 RID: 31746 RVA: 0x000255C3 File Offset: 0x000237C3
			// (set) Token: 0x06007C03 RID: 31747 RVA: 0x000255CB File Offset: 0x000237CB
			public ColorId ColorId { get; set; }

			// Token: 0x170016E0 RID: 5856
			// (get) Token: 0x06007C04 RID: 31748 RVA: 0x000255D4 File Offset: 0x000237D4
			// (set) Token: 0x06007C05 RID: 31749 RVA: 0x000255DC File Offset: 0x000237DC
			public int Height { get; set; }

			// Token: 0x06007C06 RID: 31750 RVA: 0x000255E5 File Offset: 0x000237E5
			public ColorBlock(ColorId colorId, int height)
			{
			}
		}
	}
}
