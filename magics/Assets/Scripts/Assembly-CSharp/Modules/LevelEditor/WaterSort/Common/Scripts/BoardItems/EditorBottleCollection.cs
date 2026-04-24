using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Generator;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems
{
	// Token: 0x0200007C RID: 124
	public class EditorBottleCollection
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00002A3C File Offset: 0x00000C3C
		public int BottleRowCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00002A3F File Offset: 0x00000C3F
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00002A47 File Offset: 0x00000C47
		public OptimizedGameObject BoardParent { get; private set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00002A50 File Offset: 0x00000C50
		public List<List<EditorBottleItem>> board { get; }

		// Token: 0x06000262 RID: 610 RVA: 0x00002A60 File Offset: 0x00000C60
		private List<List<BottleItemModel>> SortBottleModels(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002A63 File Offset: 0x00000C63
		private int FindMaxBottleHeight(List<List<BottleItemModel>> bottleModelRows)
		{
			return 0;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002A66 File Offset: 0x00000C66
		private List<ColorId> GetColorsInLevel(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002A69 File Offset: 0x00000C69
		public void GenerateBottles(List<BottleItemModel> bottlesModels, bool remapColors)
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002A6B File Offset: 0x00000C6B
		public void AddWaterItem(EditorBottleItem bottle, int height, int index, ColorId colorId)
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00002A6D File Offset: 0x00000C6D
		public void AddQuestionMarkItem(EditorBottleItem bottle, int index)
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002A6F File Offset: 0x00000C6F
		private void AddCurtainItem(EditorBottleItem bottle, ColorAndColorId colorId)
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002A71 File Offset: 0x00000C71
		private void AddPlasterItem(EditorBottleItem bottle)
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002A73 File Offset: 0x00000C73
		private void AddClayItem(EditorBottleItem bottle)
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002A75 File Offset: 0x00000C75
		private void AddTagItem(EditorBottleItem bottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002A77 File Offset: 0x00000C77
		private void AddGeneratorItem(EditorBottleItem bottle, GeneratorItemModel generatorItemModel)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002A79 File Offset: 0x00000C79
		private void AddIceItem(EditorBottleItem bottle, int id)
		{
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002A7B File Offset: 0x00000C7B
		private void AddWoodboxItem(EditorBottleItem bottle, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002A7D File Offset: 0x00000C7D
		private void AddWoodboxKeyItem(EditorBottleItem bottle, int index, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002A7F File Offset: 0x00000C7F
		private void AddCarpetItem(EditorBottleItem bottle, int id)
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002A81 File Offset: 0x00000C81
		private void AddToggleItem(EditorBottleItem bottle, bool isOn)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002A83 File Offset: 0x00000C83
		private void AddIvyItem(EditorBottleItem bottle, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002A85 File Offset: 0x00000C85
		private void AddFrogItem(EditorBottleItem bottle, int id)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002A87 File Offset: 0x00000C87
		private void AddMagicSealItem(EditorBottleItem bottle, int index)
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002A89 File Offset: 0x00000C89
		private void AddDuckItem(EditorBottleItem bottle, int index, DuckType duckType)
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002A8B File Offset: 0x00000C8B
		private void AddDuckHouseItem(EditorBottleItem bottle, DuckType duckType)
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002A8D File Offset: 0x00000C8D
		private void AddSafeItem(EditorBottleItem bottle, int requiredAmount, SafeType safeType)
		{
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00002A8F File Offset: 0x00000C8F
		public EditorBottleItem AddBottle(Vector3 position, int bottleHeight)
		{
			return null;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002A92 File Offset: 0x00000C92
		private void AddBlocker(EditorABlockerItem item)
		{
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00002A94 File Offset: 0x00000C94
		public bool GetIntersectedBottle(Vector2 worldPosition, out EditorBottleItem intersectedBottle)
		{
			intersectedBottle = null;
			return false;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00002A9A File Offset: 0x00000C9A
		public int GetBottleCount()
		{
			return 0;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00002A9D File Offset: 0x00000C9D
		public void Deinitialize()
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002A9F File Offset: 0x00000C9F
		public int GetWaterCount()
		{
			return 0;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00002AA2 File Offset: 0x00000CA2
		public void RemoveBoardItem(Vector2 position)
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002AA4 File Offset: 0x00000CA4
		public void RemoveBottle(Vector3 position)
		{
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002AA6 File Offset: 0x00000CA6
		public void AddWaterForEditor(Vector3 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002AA8 File Offset: 0x00000CA8
		public void AddQuestionMarkFromEditor(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00002AAA File Offset: 0x00000CAA
		public void AddCurtain(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00002AAC File Offset: 0x00000CAC
		public void AddPlaster(Vector2 position)
		{
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00002AAE File Offset: 0x00000CAE
		public void AddClay(Vector2 position)
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public void AddTag(Vector2 position, ColorAndColorId colorId)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002AB2 File Offset: 0x00000CB2
		public void AddIce(Vector2 position, int id)
		{
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public void AddGeneratorItem(Vector2 position)
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002AB6 File Offset: 0x00000CB6
		public void AddWoodbox(Vector2 position, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public void AddWoodboxKey(Vector2 position, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00002ABA File Offset: 0x00000CBA
		public void AddCarpet(Vector2 position, int id)
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002ABC File Offset: 0x00000CBC
		public void AddToggle(Vector2 position)
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002ABE File Offset: 0x00000CBE
		public void AddIvy(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public void AddFrog(Vector2 position, int id)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002AC2 File Offset: 0x00000CC2
		public void AddMagicSeal(Vector2 position)
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public void AddDuck(Vector2 position, DuckType duckType)
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002AC6 File Offset: 0x00000CC6
		public void AddDuckHouse(Vector2 position, DuckType duckType)
		{
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public void AddSafe(Vector2 position, SafeType safeType)
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002ACA File Offset: 0x00000CCA
		private int GetRequiredAmountBySafeType(SafeType safeType)
		{
			return 0;
		}

		// Token: 0x040001D8 RID: 472
		public static readonly int DefaultBottleHeight;

		// Token: 0x040001DB RID: 475
		private readonly List<EditorABlockerItem> _blockers;

		// Token: 0x040001DC RID: 476
		private readonly EditorItemFactory _itemFactory;

		// Token: 0x040001DD RID: 477
		private readonly ColorService _colorService;

		// Token: 0x040001DE RID: 478
		private readonly GameplayConfigService _gamePlayConfigService;

		// Token: 0x040001DF RID: 479
		private readonly SortingService _sortingService;

		// Token: 0x040001E0 RID: 480
		private int _maxBottleCount;

		// Token: 0x040001E1 RID: 481
		private List<ColorId> _colorsInLevel;
	}
}
