using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Modules.LevelEditor.WaterSort.Common.Scripts
{
	// Token: 0x02000074 RID: 116
	public class EditorManager : MonoBehaviour
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000028D9 File Offset: 0x00000AD9
		public EditorBottleCollection BottleCollection
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x000028DC File Offset: 0x00000ADC
		public LevelModel CachedLevelModel
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000028DF File Offset: 0x00000ADF
		public bool IsLevelEdited
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000028E2 File Offset: 0x00000AE2
		public void Awake()
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000028E4 File Offset: 0x00000AE4
		public string GetLevelJsonAsString(string levelName)
		{
			return null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000028E7 File Offset: 0x00000AE7
		private int GetUniqueColorCount()
		{
			return 0;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000028EA File Offset: 0x00000AEA
		public int GetNonHiddenUniqColorCount()
		{
			return 0;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000028ED File Offset: 0x00000AED
		public int GetTotalUniqColorCount()
		{
			return 0;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000028F0 File Offset: 0x00000AF0
		public LevelModel GetCurrentLevelModel()
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000028F3 File Offset: 0x00000AF3
		public void DrawBottle(Vector3 position, int height)
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000028F5 File Offset: 0x00000AF5
		public void DrawDeterBottle(Vector2 position, int height)
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000028F7 File Offset: 0x00000AF7
		public void DrawLuckBottle(Vector2 position, int height)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000028F9 File Offset: 0x00000AF9
		public void DrawPartialLuckBottle(Vector2 position, int height)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000028FB File Offset: 0x00000AFB
		public void RemoveBottle(Vector3 position)
		{
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000028FD File Offset: 0x00000AFD
		public void DrawWater(Vector3 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000028FF File Offset: 0x00000AFF
		public void DrawQuestionMark(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002901 File Offset: 0x00000B01
		public void DrawCurtain(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002903 File Offset: 0x00000B03
		public void DrawPlaster(Vector2 position)
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002905 File Offset: 0x00000B05
		public void DrawClay(Vector2 position)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002907 File Offset: 0x00000B07
		public void DrawTag(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002909 File Offset: 0x00000B09
		public void DrawIce(Vector2 position, int id)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000290B File Offset: 0x00000B0B
		public void DrawGenerator(Vector2 position)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000290D File Offset: 0x00000B0D
		public void DrawWoodbox(Vector2 position, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000290F File Offset: 0x00000B0F
		public void DrawWoodenBoxKey(Vector2 position, WoodboxKeyType woodboxKeyType)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002911 File Offset: 0x00000B11
		public void DrawCarpet(Vector2 position, int id)
		{
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002913 File Offset: 0x00000B13
		public void DrawToggle(Vector2 position)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002915 File Offset: 0x00000B15
		public void DrawIvy(Vector2 position, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002917 File Offset: 0x00000B17
		public void DrawFrog(Vector2 position, int id)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002919 File Offset: 0x00000B19
		public void DrawMagicSeal(Vector2 position)
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000291B File Offset: 0x00000B1B
		public void DrawDuck(Vector2 position, DuckType duckType)
		{
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000291D File Offset: 0x00000B1D
		public void DrawDuckHouse(Vector2 position, DuckType duckType)
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000291F File Offset: 0x00000B1F
		public void DrawSafe(Vector2 position, SafeType safeType)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002921 File Offset: 0x00000B21
		public void RemoveBoardItem(Vector2 position)
		{
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002923 File Offset: 0x00000B23
		public void MoveBottle(AItem willMoveBottleItem, Vector2 snapPosition)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002925 File Offset: 0x00000B25
		private void OnLevelEdited()
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002927 File Offset: 0x00000B27
		public void CreateEmptyLevel()
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002929 File Offset: 0x00000B29
		public void LoadLevel(string content)
		{
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000292B File Offset: 0x00000B2B
		public void OnLevelOpen(LevelModel levelModel = null)
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000292D File Offset: 0x00000B2D
		public void ClearLevel()
		{
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000292F File Offset: 0x00000B2F
		public bool IsLevelValid()
		{
			return false;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002932 File Offset: 0x00000B32
		public void CacheLevel()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002934 File Offset: 0x00000B34
		public void ReturnToCachedLevel()
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002936 File Offset: 0x00000B36
		public void SetBackgroundPath(string backgroundPath)
		{
		}

		// Token: 0x040001B5 RID: 437
		private EditorInputSystem _editorInputSystem;

		// Token: 0x040001B6 RID: 438
		[SerializeField]
		private EventSystem _eventSystem;

		// Token: 0x040001B7 RID: 439
		private CommandHistoryManager _commandHistoryManager;

		// Token: 0x040001B8 RID: 440
		private string _fileName;

		// Token: 0x040001B9 RID: 441
		[SerializeField]
		private Button _returnToEditorButton;

		// Token: 0x040001BA RID: 442
		[SerializeField]
		private Camera _camera;

		// Token: 0x040001BB RID: 443
		private EditorBottleCollection _bottleCollection;

		// Token: 0x040001BC RID: 444
		public GridRenderer GridRenderer;

		// Token: 0x040001BD RID: 445
		private EditorItemFactory _editorItemFactory;

		// Token: 0x040001BE RID: 446
		private LevelModel _cachedLevelModel;

		// Token: 0x040001BF RID: 447
		private bool _isLevelEdited;

		// Token: 0x040001C0 RID: 448
		[SerializeField]
		private TMP_InputField _uniqueCurtainColorCountInputField;

		// Token: 0x040001C1 RID: 449
		[SerializeField]
		private TMP_InputField _nonHiddenUniqColorCountInputField;

		// Token: 0x040001C2 RID: 450
		[SerializeField]
		private TMP_InputField _totalUniqColorCountInputField;

		// Token: 0x040001C3 RID: 451
		private ColorService _colorService;
	}
}
