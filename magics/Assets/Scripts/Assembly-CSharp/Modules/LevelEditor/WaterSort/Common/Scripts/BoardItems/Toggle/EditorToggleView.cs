using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Toggle
{
	// Token: 0x02000088 RID: 136
	public class EditorToggleView : EditorAItemView
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00002BE4 File Offset: 0x00000DE4
		public override void Initialize()
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00002BE6 File Offset: 0x00000DE6
		public void UpdateState(bool isOn)
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00002BE8 File Offset: 0x00000DE8
		public override void Spawn()
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002BEA File Offset: 0x00000DEA
		public void Prepare(Sorting sorting)
		{
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002BEC File Offset: 0x00000DEC
		public override void Recycle()
		{
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00002BEE File Offset: 0x00000DEE
		public override void Show()
		{
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00002BF0 File Offset: 0x00000DF0
		public override void Hide()
		{
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00002BF2 File Offset: 0x00000DF2
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04000204 RID: 516
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000205 RID: 517
		[SerializeField]
		private SpriteRenderer _spriteRendererOpened;
	}
}
