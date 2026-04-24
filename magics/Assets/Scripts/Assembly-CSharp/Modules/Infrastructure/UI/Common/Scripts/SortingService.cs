using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.MagicSeal;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x02000159 RID: 345
	public class SortingService : IService, IInitializable, IDisposable
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x00003E18 File Offset: 0x00002018
		public void Initialize()
		{
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00003E1A File Offset: 0x0000201A
		public void Dispose()
		{
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00003E1C File Offset: 0x0000201C
		public int GetBottleBackSortOrder()
		{
			return 0;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00003E1F File Offset: 0x0000201F
		public int GetBackWaterSortOrder(int indexOfWater)
		{
			return 0;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00027BA4 File Offset: 0x00025DA4
		public Sorting GetWaterSortOrderForEditor(int index)
		{
			return default(Sorting);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00003E22 File Offset: 0x00002022
		public int GetEclipseSortOrder(int indexOfWater)
		{
			return 0;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00003E25 File Offset: 0x00002025
		public int GetTopEclipseSortOrder(int indexOfWater)
		{
			return 0;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00003E28 File Offset: 0x00002028
		public int GetQuestionMarkSortOrder(int indexOfWater)
		{
			return 0;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00003E2B File Offset: 0x0000202B
		public int GetOverBoardItemsSortOrder()
		{
			return 0;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00003E2E File Offset: 0x0000202E
		public int GetBottleFrontSortOrder()
		{
			return 0;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00027BBC File Offset: 0x00025DBC
		public Sorting GetSorting(Sorting sorting, int offset)
		{
			return default(Sorting);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00027BD4 File Offset: 0x00025DD4
		public Sorting GetSelectedBottleOriginSorting(int offset = 0)
		{
			return default(Sorting);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00027BEC File Offset: 0x00025DEC
		public Sorting GetSelectedBottleTargetSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00027C04 File Offset: 0x00025E04
		public Sorting GetBottleSittingSorting(int offset = 0)
		{
			return default(Sorting);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00027C1C File Offset: 0x00025E1C
		public Sorting GetBottleAnimatingSorting(int offset = 0)
		{
			return default(Sorting);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00027C34 File Offset: 0x00025E34
		public Sorting GetBlockerFrontSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00027C4C File Offset: 0x00025E4C
		public Sorting GetBlockerBackSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00027C64 File Offset: 0x00025E64
		public Sorting GetIceFillingSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00027C7C File Offset: 0x00025E7C
		public Sorting GetWoodBoxKeyMovingSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00027C94 File Offset: 0x00025E94
		public Sorting GetWoodBoxKeyIdleSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00027CAC File Offset: 0x00025EAC
		public Sorting GetWoodBoxAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00027CC4 File Offset: 0x00025EC4
		public Sorting GetGeneratorAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00027CDC File Offset: 0x00025EDC
		public Sorting GetSnitchItemIdleSorting(int offset = 0)
		{
			return default(Sorting);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00027CF4 File Offset: 0x00025EF4
		public Sorting GetSnitchItemAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00027D0C File Offset: 0x00025F0C
		public Sorting GetSnitchBoxTutorialSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00027D24 File Offset: 0x00025F24
		public Sorting GetSnitchBoxAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00027D3C File Offset: 0x00025F3C
		public Sorting GetSnitchOutOfBottleAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00027D54 File Offset: 0x00025F54
		public Sorting GetSnitchWaterSitSortOrder()
		{
			return default(Sorting);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00027D6C File Offset: 0x00025F6C
		public SealViewSorting GetSealSorting(int eclipseSortOrder, bool isTopCell, bool isBottomCell, int bottleHeight)
		{
			return default(SealViewSorting);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00027D84 File Offset: 0x00025F84
		public SealViewSorting GetSealDisappearSorting(bool isBottomCell, int bottleHeight)
		{
			return default(SealViewSorting);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00027D9C File Offset: 0x00025F9C
		public Sorting GetDuckItemHideSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00027DB4 File Offset: 0x00025FB4
		public ToggleItemSorting GetToggleItemSorting()
		{
			return default(ToggleItemSorting);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00027DCC File Offset: 0x00025FCC
		public Sorting GetSafeAnimationSorting()
		{
			return default(Sorting);
		}

		// Token: 0x0400045F RID: 1119
		private const string DefaultSortingLayer = "Default";

		// Token: 0x04000460 RID: 1120
		private const string BottleSittingSortingLayer = "BottlesSitting";

		// Token: 0x04000461 RID: 1121
		private const string BottleAnimatingSortingLayer = "BottlesAnimating";

		// Token: 0x04000462 RID: 1122
		private const string BottleSelectedSortingLayer = "BottlesClicked";

		// Token: 0x04000463 RID: 1123
		private const string PopUpSortingLayer = "PopUp";

		// Token: 0x04000464 RID: 1124
		private const int BottleBackFirstSortOrder = 1;

		// Token: 0x04000465 RID: 1125
		private const int WaterFirstSortOrder = 200;

		// Token: 0x04000466 RID: 1126
		private const int BlockerFrontSortOrder = 3000;

		// Token: 0x04000467 RID: 1127
		private const int SnitchSortOrder = 3100;

		// Token: 0x04000468 RID: 1128
		private const int BlockerBackSortOrder = 500;

		// Token: 0x04000469 RID: 1129
		private const int BottleFrontFirstSortOrder = 2000;

		// Token: 0x0400046A RID: 1130
		private const int SelectedBottleOriginSortOrder = 1500;

		// Token: 0x0400046B RID: 1131
		private const int SelectedBottleTargetSortOrder = 1000;

		// Token: 0x0400046C RID: 1132
		private const int BottleSittingSortOrder = 1000;

		// Token: 0x0400046D RID: 1133
		private const int BottleAnimatingSortOrder = 1000;
	}
}
