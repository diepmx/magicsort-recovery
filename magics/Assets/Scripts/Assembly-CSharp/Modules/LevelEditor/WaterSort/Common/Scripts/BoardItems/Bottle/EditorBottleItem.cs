using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Water;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle
{
	// Token: 0x020000A8 RID: 168
	public class EditorBottleItem : EditorAItem
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00002FF7 File Offset: 0x000011F7
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00002FFF File Offset: 0x000011FF
		public int Height { get; private set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00003008 File Offset: 0x00001208
		public bool IsLongBottle
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0000300B File Offset: 0x0000120B
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000300D File Offset: 0x0000120D
		protected override void OnSpawn()
		{
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000300F File Offset: 0x0000120F
		public void Prepare(int height, bool isCompletable, EditorBottleCollection bottleCollection)
		{
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00003011 File Offset: 0x00001211
		protected override void OnRecycle()
		{
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00003013 File Offset: 0x00001213
		public override void Show()
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00003015 File Offset: 0x00001215
		public override void Hide()
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00003017 File Offset: 0x00001217
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00003019 File Offset: 0x00001219
		public bool IsIntersect(Vector3 position)
		{
			return false;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000301C File Offset: 0x0000121C
		public void SetLeftBottle(EditorBottleItem leftBottle)
		{
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0000301E File Offset: 0x0000121E
		public void SetRightBottle(EditorBottleItem rightBottle)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0002794C File Offset: 0x00025B4C
		public ColorId GetTopWaterColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00003020 File Offset: 0x00001220
		[CanBeNull]
		public ColorAndColorId GetTopWaterColorAndColorId()
		{
			return null;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00003023 File Offset: 0x00001223
		public int GetTopWaterHeight()
		{
			return 0;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00003026 File Offset: 0x00001226
		[CanBeNull]
		public EditorWaterItem GetTopWater()
		{
			return null;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00003029 File Offset: 0x00001229
		public void SetWaterItem(int index, int height, EditorWaterItem waterItem)
		{
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000302B File Offset: 0x0000122B
		public void UpdateWaterOrderComponents()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000302D File Offset: 0x0000122D
		public bool IsEmpty()
		{
			return false;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00003030 File Offset: 0x00001230
		private bool IsFull()
		{
			return false;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00003033 File Offset: 0x00001233
		public void HideBottle()
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00003035 File Offset: 0x00001235
		[CanBeNull]
		public EditorCell GetCell(int index)
		{
			return null;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00003038 File Offset: 0x00001238
		public List<EditorCell> GetCells()
		{
			return null;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000303B File Offset: 0x0000123B
		public int GetQuestionMarkCount()
		{
			return 0;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000303E File Offset: 0x0000123E
		public void UpdateBounds()
		{
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00003040 File Offset: 0x00001240
		public bool HasLeftBottle()
		{
			return false;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00027964 File Offset: 0x00025B64
		public Bounds GetBounds()
		{
			return default(Bounds);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00003043 File Offset: 0x00001243
		public bool HasOverlayBlocker()
		{
			return false;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00003046 File Offset: 0x00001246
		public bool HasAnyBlocker()
		{
			return false;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00003049 File Offset: 0x00001249
		public bool HasBlocker(ItemType itemType)
		{
			return false;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000304C File Offset: 0x0000124C
		public bool TryRemoveFromCell(int index)
		{
			return false;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000304F File Offset: 0x0000124F
		public bool TryRemoveOverItem(int index)
		{
			return false;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00003052 File Offset: 0x00001252
		public bool TryRemoveQuestionMark(int index)
		{
			return false;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00003055 File Offset: 0x00001255
		public bool TryRemoveWaterItem(int index)
		{
			return false;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00003058 File Offset: 0x00001258
		private void RemoveBlocker(EditorABlockerItem item)
		{
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000305A File Offset: 0x0000125A
		public void RemoveBlocker()
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000305C File Offset: 0x0000125C
		public void SetBottleRowIndex(int rowIndex)
		{
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000305E File Offset: 0x0000125E
		public int GetBottleRowIndex()
		{
			return 0;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00003061 File Offset: 0x00001261
		public void UpdateFillAmountsWithoutAnimation()
		{
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00003063 File Offset: 0x00001263
		public void AddBlocker(EditorABlockerItem curtainItem)
		{
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00003065 File Offset: 0x00001265
		public void AddOutItem(EditorABlockerItem generatorItem)
		{
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00003067 File Offset: 0x00001267
		public List<EditorABlockerItem> GetBlockers()
		{
			return null;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000306A File Offset: 0x0000126A
		public List<EditorABlockerItem> GetOutItems()
		{
			return null;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000306D File Offset: 0x0000126D
		public int GetWaterCount()
		{
			return 0;
		}

		// Token: 0x04000268 RID: 616
		private bool _isCompletable;

		// Token: 0x04000269 RID: 617
		private EditorBottleView _bottleView;

		// Token: 0x0400026A RID: 618
		private EditorBottleItem _leftBottle;

		// Token: 0x0400026B RID: 619
		private EditorBottleItem _rightBottle;

		// Token: 0x0400026C RID: 620
		private Bounds _bounds;

		// Token: 0x0400026D RID: 621
		private List<EditorCell> _cells;

		// Token: 0x0400026E RID: 622
		private List<EditorABlockerItem> _blockers;

		// Token: 0x0400026F RID: 623
		private List<EditorABlockerItem> _outItems;

		// Token: 0x04000270 RID: 624
		private EditorBottleCollection _bottleCollection;

		// Token: 0x04000271 RID: 625
		private int _bottleRowIndex;

		// Token: 0x04000272 RID: 626
		private SortingService _sortingService;
	}
}
