using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.Objective;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Curtain
{
	// Token: 0x020000A3 RID: 163
	public class EditorCurtainView : EditorAItemView
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00002F5A File Offset: 0x0000115A
		public ObjectiveView ObjectiveView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00002F5D File Offset: 0x0000115D
		public override void Initialize()
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00002F5F File Offset: 0x0000115F
		public void Prepare(Sorting sorting, Color color)
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00002F61 File Offset: 0x00001161
		public override void Spawn()
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00002F63 File Offset: 0x00001163
		public void SetColor(Color color)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00002F65 File Offset: 0x00001165
		public override void Hide()
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00002F67 File Offset: 0x00001167
		public override void Show()
		{
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00002F69 File Offset: 0x00001169
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00002F6B File Offset: 0x0000116B
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00002F6D File Offset: 0x0000116D
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00002F70 File Offset: 0x00001170
		public override void Recycle()
		{
		}

		// Token: 0x0400025D RID: 605
		[SerializeField]
		private SpriteRenderer _curtainSpriteRenderer;

		// Token: 0x0400025E RID: 606
		[SerializeField]
		private ObjectiveView _objectiveView;
	}
}
