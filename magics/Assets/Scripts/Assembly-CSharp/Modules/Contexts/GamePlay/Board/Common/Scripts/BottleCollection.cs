using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Frog;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Generator;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Tag;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Curtain;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Snitch.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x02000489 RID: 1161
	public class BottleCollection
	{
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x0000AE86 File Offset: 0x00009086
		public int BottleRowCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x0000AE89 File Offset: 0x00009089
		// (set) Token: 0x06001FF5 RID: 8181 RVA: 0x0000AE91 File Offset: 0x00009091
		public OptimizedGameObject BoardParent { get; private set; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x0000AE9A File Offset: 0x0000909A
		public List<List<BottleItem>> board { get; }

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0000AEA2 File Offset: 0x000090A2
		public BottleCollection(bool isFirstLevels, bool isDaily)
		{
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0000AEAA File Offset: 0x000090AA
		private BottleCollectionCameraConfig GetBottleCollectionCameraConfig(bool is3Row, bool isFirstLevels, bool isDaily)
		{
			return null;
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0000AEAD File Offset: 0x000090AD
		private List<List<BottleItemModel>> SortBottleModels(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x0000AEB0 File Offset: 0x000090B0
		private int FindMaxBottleHeight(List<List<BottleItemModel>> bottleModelRows)
		{
			return 0;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0000AEB3 File Offset: 0x000090B3
		private int GetWaterHeight(BottleItemModel bottleItemModel, int i, ColorId currentColorId, bool isQuestionMark)
		{
			return 0;
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0000AEB6 File Offset: 0x000090B6
		public Dictionary<ColorId, int> GetColorAmountsInLevel(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x0000AEB9 File Offset: 0x000090B9
		public List<ColorId> GetColorsInLevel(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0000AEBC File Offset: 0x000090BC
		private Dictionary<ColorId, int> GetColorCountsInLevel(List<BottleItemModel> bottlesModels)
		{
			return null;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0000AEBF File Offset: 0x000090BF
		public Dictionary<ColorId, int> GetNonHiddenColorAmountsInLevel(List<BottleItemModel> bottleModels)
		{
			return null;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x0000AEC2 File Offset: 0x000090C2
		private ColorAndColorId GetColorAndColorId(ColorId colorId)
		{
			return null;
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x0000AEC5 File Offset: 0x000090C5
		private List<ColorId> ConvertColorIds(List<ColorId> colorIds)
		{
			return null;
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0000AEC8 File Offset: 0x000090C8
		public void GenerateBottles(List<BottleItemModel> bottlesModels, bool remapColors, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0000AECA File Offset: 0x000090CA
		private void AddShelvesIfNeeded(LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x0000AECC File Offset: 0x000090CC
		public void AddWaterItem(BottleItem bottle, int height, ColorId colorId, int variant, bool isVisible, int index)
		{
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0000AECE File Offset: 0x000090CE
		public void AddQuestionMarkItem(BottleItem bottle, int index, bool isDaily)
		{
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0000AED0 File Offset: 0x000090D0
		private void AddCurtainItem(BottleItem bottle, CurtainItemModel curtainItemModel, int blockerVariant)
		{
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0000AED2 File Offset: 0x000090D2
		private void AddPlasterItem(BottleItem bottle, int blockerVariant)
		{
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0000AED4 File Offset: 0x000090D4
		private void AddClayItem(BottleItem bottle, int blockerVariant)
		{
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0000AED6 File Offset: 0x000090D6
		private void AddTagItem(BottleItem bottle, TagItemModel tagItemModel)
		{
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0000AED8 File Offset: 0x000090D8
		private void AddGeneratorItem(BottleItem bottle, GeneratorItemModel generatorItemModel)
		{
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x0000AEDA File Offset: 0x000090DA
		private void AddIceItem(int id, List<BottleItem> bottles)
		{
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0000AEDC File Offset: 0x000090DC
		private void AddWoodboxKeyItem(WoodboxKeyType woodboxKeyType, WoodboxKeyPair pair, int blockerVariant)
		{
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0000AEDE File Offset: 0x000090DE
		private void AddCarpetItem(int id, List<BottleItem> bottles, int blockerVariant)
		{
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0000AEE0 File Offset: 0x000090E0
		public void AddSnitchItem(SnitchSpawnInfo spawnInfo)
		{
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0000AEE2 File Offset: 0x000090E2
		private void AddToggleItem(BottleItem bottle, bool isOn)
		{
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0000AEE4 File Offset: 0x000090E4
		private void AddIvyItem(BottleItem bottle, ColorId colorId)
		{
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0000AEE6 File Offset: 0x000090E6
		private void AddFrogItem(List<BottleItem> bottles, FrogType frogType)
		{
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0000AEE8 File Offset: 0x000090E8
		private void AddMagicSealItem(BottleItem bottle, int index)
		{
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0000AEEA File Offset: 0x000090EA
		private void AddDuckAndDuckHouseItem(DuckType duckType, DuckHouseKeyPair duckHouseKeyPair)
		{
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0000AEEC File Offset: 0x000090EC
		private void AddSafeItem(SafeType safeType, SafePair safePair)
		{
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0000AEEE File Offset: 0x000090EE
		public BottleItem AddBottleAsMagicBottle()
		{
			return null;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0000AEF1 File Offset: 0x000090F1
		public void AddExtraBottle(float delay)
		{
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0000AEF3 File Offset: 0x000090F3
		public void AddBottleWithCustomHeight(float delay, int height)
		{
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x0000AEF5 File Offset: 0x000090F5
		private bool HasRowLongBottle(int rowIndex)
		{
			return false;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00028F8C File Offset: 0x0002718C
		private ValueTuple<int, int> GetExtraBottleIndex()
		{
			return default(ValueTuple<int, int>);
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0000AEF8 File Offset: 0x000090F8
		private BottleItem AddBottle(int x, int y, int bottleHeight)
		{
			return null;
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x0000AEFB File Offset: 0x000090FB
		private void AddBlocker(ABlockerItem item)
		{
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0000AEFD File Offset: 0x000090FD
		public void OnBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x0000AEFF File Offset: 0x000090FF
		public void OnAnyMoveStarted(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x0000AF01 File Offset: 0x00009101
		public void OnAnyMoveFinished()
		{
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x0000AF03 File Offset: 0x00009103
		public void OnReverseSelection(BottleItem originBottle, BottleItem targetBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x0000AF05 File Offset: 0x00009105
		public bool GetIntersectedBottle(Vector2 worldPosition, InputMode inputMode, out BottleItem intersectedBottle)
		{
			intersectedBottle = null;
			return false;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x0000AF0B File Offset: 0x0000910B
		private int GetMaxBottleCountInRow()
		{
			return 0;
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x0000AF0E File Offset: 0x0000910E
		private int GetRowIndexWithLeastBottle()
		{
			return 0;
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00028FA4 File Offset: 0x000271A4
		public Bounds GetBounds()
		{
			return default(Bounds);
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x0000AF11 File Offset: 0x00009111
		public int GetQuestionMarkCount()
		{
			return 0;
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x0000AF14 File Offset: 0x00009114
		public int GetBlockerCount(ItemType itemType)
		{
			return 0;
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x0000AF17 File Offset: 0x00009117
		public int GetBottleCount()
		{
			return 0;
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x0000AF1A File Offset: 0x0000911A
		public int GetEmptyBottleCount()
		{
			return 0;
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x0000AF1D File Offset: 0x0000911D
		public int GetCompletedBottleCount()
		{
			return 0;
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x0000AF20 File Offset: 0x00009120
		public bool IsBottlesCountReachedMax()
		{
			return false;
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x0000AF23 File Offset: 0x00009123
		public bool HasDifferentBottleWithClayAndSameColor(BottleItem originBottle, BottleItem targetBottle)
		{
			return false;
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0000AF26 File Offset: 0x00009126
		public bool HasDifferentBottleWithIceAndSameColor(BottleItem originBottle, BottleItem targetBottle)
		{
			return false;
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x0000AF29 File Offset: 0x00009129
		public int GetBottleAndWaterVariant()
		{
			return 0;
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x0000AF2C File Offset: 0x0000912C
		public bool GetIsNewParticlesEnabled()
		{
			return false;
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x0000AF2F File Offset: 0x0000912F
		private int GetBlockerVariant()
		{
			return 0;
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x0000AF32 File Offset: 0x00009132
		public BottleItem GetBottomLeftBottle()
		{
			return null;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x0000AF35 File Offset: 0x00009135
		public BottleItem GetBottomSecondLeftBottle()
		{
			return null;
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x00028FBC File Offset: 0x000271BC
		public ValueTuple<int, int> GetBottleIndex(BottleItem bottleItem)
		{
			return default(ValueTuple<int, int>);
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x0000AF38 File Offset: 0x00009138
		public int GetBottleLinearIndex(BottleItem bottleItem)
		{
			return 0;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x0000AF3B File Offset: 0x0000913B
		public int GetBottleLinearIndexFromTopLeftToRightDown(BottleItem bottleItem)
		{
			return 0;
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x0000AF3E File Offset: 0x0000913E
		public void Deinitialize()
		{
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x0000AF40 File Offset: 0x00009140
		public List<ABlockerItem> GetBlockers()
		{
			return null;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x0000AF43 File Offset: 0x00009143
		public List<SnitchSpawnInfo> GetSnitchSpawnInfos()
		{
			return null;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x0000AF46 File Offset: 0x00009146
		public bool HasBoardLongBottles()
		{
			return false;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0000AF49 File Offset: 0x00009149
		public int GetColorCount(ColorId colorId)
		{
			return 0;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x0000AF4C File Offset: 0x0000914C
		public bool AreBottlesWithoutBlockersSingleColored()
		{
			return false;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x0000AF4F File Offset: 0x0000914F
		public bool AreBottlesWithoutBlockersSorted()
		{
			return false;
		}

		// Token: 0x04001143 RID: 4419
		private readonly List<ABlockerItem> _blockers;

		// Token: 0x04001144 RID: 4420
		private readonly ItemFactory _itemFactory;

		// Token: 0x04001145 RID: 4421
		private readonly ItemPartFactory _itemPartFactory;

		// Token: 0x04001146 RID: 4422
		private readonly ColorService _colorService;

		// Token: 0x04001147 RID: 4423
		private readonly GameplayConfigService _gamePlayConfigService;

		// Token: 0x04001148 RID: 4424
		private readonly RootLevelConfigModel _rootLevelConfigModel;

		// Token: 0x04001149 RID: 4425
		private readonly SortingService _sortingService;

		// Token: 0x0400114A RID: 4426
		private readonly bool _isDaily;

		// Token: 0x0400114B RID: 4427
		private readonly bool _isFirstLevels;

		// Token: 0x0400114C RID: 4428
		private readonly int _defaultBottleHeight;

		// Token: 0x0400114D RID: 4429
		private readonly int _distanceBetweenRowsAsUnit;

		// Token: 0x0400114E RID: 4430
		private int _maxBottleCount;

		// Token: 0x0400114F RID: 4431
		private List<ColorId> _colorsInLevel;

		// Token: 0x04001150 RID: 4432
		private Dictionary<ColorId, int> _colorCounts;

		// Token: 0x04001151 RID: 4433
		private List<SnitchSpawnInfo> _snitchSpawnInfos;

		// Token: 0x04001152 RID: 4434
		private SnitchInGameManager _snitchInGameManager;

		// Token: 0x04001153 RID: 4435
		private List<ShelfItem> _shelves;
	}
}
