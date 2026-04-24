using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.Systems.Scripts.WinOrStuck;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000337 RID: 823
	public class SelectionSystem : IFrameUpdate
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00005A1E File Offset: 0x00003C1E
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00005A26 File Offset: 0x00003C26
		public LevelStats LevelStats { get; set; }

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00005A2F File Offset: 0x00003C2F
		public SelectionSystem(LevelWinOrStuckSystem levelWinOrStuckSystem, bool isDaily)
		{
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00005A37 File Offset: 0x00003C37
		public void OnSelectionInput(BottleCollection bottleCollection, BottleItem bottleItem)
		{
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00005A39 File Offset: 0x00003C39
		public bool HasSelectionHistory()
		{
			return false;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00005A3C File Offset: 0x00003C3C
		public void ResetSelectionHistory()
		{
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00005A3E File Offset: 0x00003C3E
		public Tween ReverseLastSelection()
		{
			return null;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00005A41 File Offset: 0x00003C41
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00005A43 File Offset: 0x00003C43
		public void TryCancelAllSelections()
		{
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00005A45 File Offset: 0x00003C45
		public List<Selection> GetRunningSelections()
		{
			return null;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00005A48 File Offset: 0x00003C48
		public bool IsSelectionRunning()
		{
			return false;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00005A4B File Offset: 0x00003C4B
		public void Deinitialize()
		{
		}

		// Token: 0x04000894 RID: 2196
		private Selection _currentSelection;

		// Token: 0x04000895 RID: 2197
		private readonly List<Selection> _selectionsRunning;

		// Token: 0x04000896 RID: 2198
		private readonly List<Selection> _selectionHistory;

		// Token: 0x04000897 RID: 2199
		private readonly LevelWinOrStuckSystem _levelWinOrStuckSystem;

		// Token: 0x04000898 RID: 2200
		private readonly bool _isDaily;

		// Token: 0x04000899 RID: 2201
		private readonly CustomUpdater _customUpdater;

		// Token: 0x0400089A RID: 2202
		private bool _isFirstClicked;
	}
}
