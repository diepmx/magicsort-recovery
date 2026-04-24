using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI.Install;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.LevelEditor.WaterSort.Common.Loop;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.Loop
{
	// Token: 0x02000077 RID: 119
	public class EditorContextInstaller : MonoInstaller
	{
		// Token: 0x06000230 RID: 560 RVA: 0x000029A7 File Offset: 0x00000BA7
		public override void Install()
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000029A9 File Offset: 0x00000BA9
		public override void OnInstallComplete()
		{
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000029AB File Offset: 0x00000BAB
		public override void Dispose()
		{
		}

		// Token: 0x040001C9 RID: 457
		[SerializeField]
		private EditorItemFactory _itemFactory;

		// Token: 0x040001CA RID: 458
		[SerializeField]
		private EditorManager _editorManager;

		// Token: 0x040001CB RID: 459
		[SerializeField]
		private CanvasUIRoot _canvasUIRoot;

		// Token: 0x040001CC RID: 460
		[SerializeField]
		private GridRenderer _gridRenderer;

		// Token: 0x040001CD RID: 461
		[SerializeField]
		private ReturnToEditorSceneButton _returnToEditorSceneButton;

		// Token: 0x040001CE RID: 462
		[SerializeField]
		private CameraController _cameraController;

		// Token: 0x040001CF RID: 463
		[SerializeField]
		private ColorService _colorService;

		// Token: 0x040001D0 RID: 464
		[SerializeField]
		private EditorItemPairs _editorItemPairs;

		// Token: 0x040001D1 RID: 465
		[SerializeField]
		private GameplayAssets _gameplayAssets;
	}
}
