using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.EditorDuck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Carpet;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Clay;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Curtain;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Duck;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Frog;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Generator;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ice;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ivy;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.MagicSeal;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Plaster;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.QuestionMark;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Safe;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Tag;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Toggle;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Water;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Woodbox;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories
{
	// Token: 0x0200009D RID: 157
	public class EditorItemFactory : IService, IInitializable, IDisposable
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x00002E8C File Offset: 0x0000108C
		public EditorItemFactory(EditorItemPairs itemPairs)
		{
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00002E94 File Offset: 0x00001094
		public void Initialize()
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00002E96 File Offset: 0x00001096
		public EditorBottleItem GetBottleItem(ITransform parent, Vector3 localPosition, int height, EditorBottleCollection bottleCollection)
		{
			return null;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00002E99 File Offset: 0x00001099
		public EditorWaterItem GetWaterItem(ITransform parent, int height, int index, ColorAndColorId colorAndColorId, Sorting sorting)
		{
			return null;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00002E9C File Offset: 0x0000109C
		public EditorQuestionMarkItem GetQuestionMarkItem(ITransform parent, Vector3 localPosition, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00002E9F File Offset: 0x0000109F
		public EditorCurtainItem GetCurtainItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002EA2 File Offset: 0x000010A2
		public EditorPlasterItem GetPlasterItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle)
		{
			return null;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00002EA5 File Offset: 0x000010A5
		public EditorClayItem GetClayItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle)
		{
			return null;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00002EA8 File Offset: 0x000010A8
		public EditorTagItem GetTagItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00002EAB File Offset: 0x000010AB
		public EditorIceItem GetIceItem(ITransform parent, Vector3 localPosition, EditorBottleItem belongingBottle, Sorting sorting, int id)
		{
			return null;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002EAE File Offset: 0x000010AE
		public EditorGeneratorItem GetGeneratorItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, List<ColorId> colorIds)
		{
			return null;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00002EB1 File Offset: 0x000010B1
		public EditorWoodboxItem GetWoodboxItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, WoodboxKeyType woodboxKeyType)
		{
			return null;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00002EB4 File Offset: 0x000010B4
		public EditorWoodboxKeyItem GetWoodboxKeyItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorCell belongingCell, EditorBottleItem belongingBottle, WoodboxKeyType woodboxKeyType)
		{
			return null;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00002EB7 File Offset: 0x000010B7
		public EditorCarpetItem GetCarpetItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, int id)
		{
			return null;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002EBA File Offset: 0x000010BA
		public EditorToggleItem GetToggleItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, bool isOn)
		{
			return null;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00002EBD File Offset: 0x000010BD
		public EditorIvyItem GetIvyItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, ColorAndColorId colorAndColorId)
		{
			return null;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00002EC0 File Offset: 0x000010C0
		public EditorFrogItem GetFrogItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, int id)
		{
			return null;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00002EC3 File Offset: 0x000010C3
		public EditorMagicSealItem GetMagicSeal(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, EditorCell belongingCell)
		{
			return null;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002EC6 File Offset: 0x000010C6
		public EditorDuckItem GetDuckItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, EditorCell belongingCell, DuckType duckType)
		{
			return null;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00002EC9 File Offset: 0x000010C9
		public EditorDuckHouseItem GetDuckHouseItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, DuckType duckType)
		{
			return null;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002ECC File Offset: 0x000010CC
		public EditorSafeItem GetSafeItem(ITransform parent, Vector3 localPosition, Sorting sorting, EditorBottleItem belongingBottle, int requiredAmount, SafeType safeType)
		{
			return null;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00002ECF File Offset: 0x000010CF
		private EditorAItem GetItem(ItemType itemType, ITransform parent, Vector3 localPosition)
		{
			return null;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00002ED2 File Offset: 0x000010D2
		private void ReturnItem(EditorAItem item)
		{
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00002ED4 File Offset: 0x000010D4
		public void Dispose()
		{
		}

		// Token: 0x04000248 RID: 584
		public static readonly Vector3 FarPosition;

		// Token: 0x04000249 RID: 585
		private readonly EditorItemPairs _itemPairs;

		// Token: 0x0400024A RID: 586
		private Dictionary<ItemType, IPool<EditorAItem>> _itemPools;

		// Token: 0x0400024B RID: 587
		private BasicGameObject _itemPoolsParent;
	}
}
