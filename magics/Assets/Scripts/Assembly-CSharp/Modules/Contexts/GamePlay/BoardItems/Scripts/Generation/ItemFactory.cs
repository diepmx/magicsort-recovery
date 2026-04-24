using System;
using System.Collections.Generic;
using BakedFluid;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Frog;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Generator;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Ice;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Ivy;
using Modules.Contexts.GamePlay.Board.Items.Scripts.MagicSeal;
using Modules.Contexts.GamePlay.Board.Items.Scripts.QuestionMark;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Safe;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Tag;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Clay;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Curtain;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Plaster;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x0200040D RID: 1037
	public class ItemFactory : IService, IInitializable, IDisposable
	{
		// Token: 0x0600194C RID: 6476 RVA: 0x00008B12 File Offset: 0x00006D12
		public ItemFactory(ItemPairs itemPairs)
		{
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00008B1A File Offset: 0x00006D1A
		public void Initialize()
		{
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00008B1C File Offset: 0x00006D1C
		public BottleItem GetBottleItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, int height, int initialSortingOrder, int bottleAndWaterVariant, int frontSortOrder, int backSortOrder, BottleAnimationConfig bottleAnimationConfig, Sorting sorting, bool isCompletable, BottleCollection bottleCollection, bool isLongBottle)
		{
			return null;
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00008B1F File Offset: 0x00006D1F
		public WaterItem GetWaterItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, int frontSortOrder, int backSortOrder, int bottleHeight, int height, int index, ColorAndColorId colorAndColorId, bool isVisible, int bottlesAndWaterVariant, BottleOutlines bottleOutlines)
		{
			return null;
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00008B22 File Offset: 0x00006D22
		public QuestionMarkItem GetQuestionMarkItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, int sortOrder, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x00008B25 File Offset: 0x00006D25
		public CurtainItem GetCurtainItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId, int blockerVariant)
		{
			return null;
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00008B28 File Offset: 0x00006D28
		public PlasterItem GetPlasterItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, int blockerVariant, bool isNewParticleEnabled)
		{
			return null;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00008B2B File Offset: 0x00006D2B
		public ClayItem GetClayItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, int blockerVariant, bool isNewParticleEnabled)
		{
			return null;
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x00008B2E File Offset: 0x00006D2E
		public TagItem GetTagItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x00008B31 File Offset: 0x00006D31
		public IceItem GetIceItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, int width, int id, BottleItem rootBottle, List<BottleItem> belongingBottles, bool useShadow, bool isNewParticleEnabled)
		{
			return null;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00008B34 File Offset: 0x00006D34
		public GeneratorItem GetGeneratorItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting frontSorting, Sorting backSorting, BottleItem belongingBottle, Stack<ColorId> colorIds)
		{
			return null;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00008B37 File Offset: 0x00006D37
		public WoodboxItem GetWoodboxItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, WoodboxKeyType woodboxKeyType, int blockerVariant)
		{
			return null;
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00008B3A File Offset: 0x00006D3A
		public WoodboxKeyItem GetWoodboxKeyItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, Cell belongingCell, WoodboxItem belongingWoodbox, WoodboxKeyType woodboxKeyType, BottleItem bottleOfKey, int blockerVariant)
		{
			return null;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00008B3D File Offset: 0x00006D3D
		public CarpetItem GetCarpetItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, int id, int blockerVariant)
		{
			return null;
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x00008B40 File Offset: 0x00006D40
		public SnitchItem GetSnitchItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, Cell belongingCell, BottleItem belongingBottle, SnitchSpawnInfo snitchInfo)
		{
			return null;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x00008B43 File Offset: 0x00006D43
		public ToggleItem GetToggleItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, BottleItem belongingBottle, bool isOn)
		{
			return null;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00008B46 File Offset: 0x00006D46
		public IvyItem GetIvyItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00008B49 File Offset: 0x00006D49
		public FrogItem GetFrogItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, List<BottleItem> belongingBottles, FrogType frogType)
		{
			return null;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00008B4C File Offset: 0x00006D4C
		public MagicSealItem GetMagicSealItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, BottleItem belongingBottle, Cell belongingCell, int cellIndex)
		{
			return null;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00008B4F File Offset: 0x00006D4F
		public DuckItem GetDuckItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, DuckHouseItem duckHouseItem, Cell belongingCell, BottleItem belongingBottle, DuckType duckType)
		{
			return null;
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00008B52 File Offset: 0x00006D52
		public DuckHouseItem GetDuckHouseItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, DuckType duckType)
		{
			return null;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00008B55 File Offset: 0x00006D55
		public SafeItem GetSafeItem(ITransform parent, Vector3 pivotPosition, Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, int requiredAmount, SafeType safeType)
		{
			return null;
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00008B58 File Offset: 0x00006D58
		public ShelfItem GetShelf(ITransform parent, List<BottleItem> belongingBottles, bool hasBottleLeftSideOfSegment, bool hasBottleRightSideOfSegment, LevelDifficultyType levelDifficultyType)
		{
			return null;
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00008B5B File Offset: 0x00006D5B
		private AItem GetItem(ItemType itemType, ITransform parent, Vector3 pivotPosition)
		{
			return null;
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00008B5E File Offset: 0x00006D5E
		private void ReturnItem(AItem item)
		{
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00008B60 File Offset: 0x00006D60
		public void Dispose()
		{
		}

		// Token: 0x04000DA1 RID: 3489
		public static readonly Vector3 FarPosition;

		// Token: 0x04000DA2 RID: 3490
		private readonly ItemPairs _itemPairs;

		// Token: 0x04000DA3 RID: 3491
		private Dictionary<ItemType, IPool<AItem>> _itemPools;

		// Token: 0x04000DA4 RID: 3492
		private BasicGameObject _itemPoolsParent;
	}
}
