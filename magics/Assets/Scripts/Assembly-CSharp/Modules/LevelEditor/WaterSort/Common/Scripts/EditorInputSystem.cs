using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Input;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories;
using Modules.LevelEditor.WaterSort.UI.Scripts.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Modules.LevelEditor.WaterSort.Common.Scripts
{
	// Token: 0x02000072 RID: 114
	public class EditorInputSystem : IInitializable, IDisposable, IInputSystem, ITouchable, IMouseMove
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00002893 File Offset: 0x00000A93
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000289B File Offset: 0x00000A9B
		public int SelectedId { get; set; }

		// Token: 0x060001DA RID: 474 RVA: 0x000028A4 File Offset: 0x00000AA4
		public EditorInputSystem(EditorManager editorManager, EditorItemFactory itemFactory, SortingService sortingService, ColorService colorService)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000028AC File Offset: 0x00000AAC
		public void Initialize()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000028AE File Offset: 0x00000AAE
		private void OnEditorGeneratorItemChanged()
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000028B0 File Offset: 0x00000AB0
		public void Refresh()
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000028B2 File Offset: 0x00000AB2
		private void OnRemoveBoardItemInputEvent()
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000028B4 File Offset: 0x00000AB4
		private void OnColorIsChangedEvent(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000028B6 File Offset: 0x00000AB6
		private void OnDrawBottleInputEvent(int height)
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000028B8 File Offset: 0x00000AB8
		private void OnDrawPresetInputEvent(BottlePresetType bottlePresetType, int height)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000028BA File Offset: 0x00000ABA
		private void OnRemoveBottleInputEvent()
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000028BC File Offset: 0x00000ABC
		private void OnSelectedKeyLockTypeInputSignal(WoodboxKeyType keyLockType)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000028BE File Offset: 0x00000ABE
		private void OnSelectedIdSignal(int id)
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000028C0 File Offset: 0x00000AC0
		private void OnDrawBoardItemInputEvent(ItemType itemType)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000028C2 File Offset: 0x00000AC2
		private void OnChangeBottlePositionInputEvent()
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000028C4 File Offset: 0x00000AC4
		private void RecycleBoardItems()
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000028C6 File Offset: 0x00000AC6
		public void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000028C8 File Offset: 0x00000AC8
		private bool IsPointerOverUIGameObject()
		{
			return false;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000028CB File Offset: 0x00000ACB
		public void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000028CD File Offset: 0x00000ACD
		public void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000028CF File Offset: 0x00000ACF
		public void Activate()
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000028D1 File Offset: 0x00000AD1
		public void Deactivate()
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000028D3 File Offset: 0x00000AD3
		public void MouseMove(Vector2 position)
		{
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000028D5 File Offset: 0x00000AD5
		private void UpdateColorAmounts()
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000028D7 File Offset: 0x00000AD7
		public void Dispose()
		{
		}

		// Token: 0x0400019C RID: 412
		public EditorManager _editorManager;

		// Token: 0x0400019D RID: 413
		private EditorItemFactory _itemFactory;

		// Token: 0x0400019E RID: 414
		private Vector3 _firstTouchPosition;

		// Token: 0x0400019F RID: 415
		public EditorInputType EditorInputType;

		// Token: 0x040001A0 RID: 416
		public BottlePresetType BottlePresetType;

		// Token: 0x040001A1 RID: 417
		public ColorAndColorId SelectedColorAndColorId;

		// Token: 0x040001A2 RID: 418
		public int SelectedBottleHeight;

		// Token: 0x040001A3 RID: 419
		public ItemType SelectedBoardItemId;

		// Token: 0x040001A4 RID: 420
		public WoodboxKeyType SelectedKeyLockType;

		// Token: 0x040001A6 RID: 422
		private EditorAItem _willMoveBottleItem;

		// Token: 0x040001A7 RID: 423
		private EditorAItem _itemForDrawing;

		// Token: 0x040001A8 RID: 424
		private EventSystem _unityEventSystem;

		// Token: 0x040001A9 RID: 425
		private InputService _inputService;

		// Token: 0x040001AA RID: 426
		private SortingService _sortingService;

		// Token: 0x040001AB RID: 427
		private ColorService _colorService;
	}
}
