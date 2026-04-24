using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Generator
{
	// Token: 0x0200009A RID: 154
	public class EditorGeneratorView : EditorAItemView
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060003BE RID: 958 RVA: 0x00002E2C File Offset: 0x0000102C
		// (remove) Token: 0x060003BF RID: 959 RVA: 0x00002E2E File Offset: 0x0000102E
		public event Action<int> OnAmountTextChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00002E30 File Offset: 0x00001030
		public override void Initialize()
		{
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00002E32 File Offset: 0x00001032
		public void ShowCanvas()
		{
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00002E34 File Offset: 0x00001034
		public void OnSetTextFromEditor()
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00002E36 File Offset: 0x00001036
		public void SetText(string toString)
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00002E38 File Offset: 0x00001038
		public override void Spawn()
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00002E3A File Offset: 0x0000103A
		public void HideStaticView()
		{
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00002E3C File Offset: 0x0000103C
		public override void Hide()
		{
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00002E3E File Offset: 0x0000103E
		public override void Show()
		{
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00002E40 File Offset: 0x00001040
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00002E42 File Offset: 0x00001042
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00002E44 File Offset: 0x00001044
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00002E47 File Offset: 0x00001047
		public override void Recycle()
		{
		}

		// Token: 0x0400023C RID: 572
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400023D RID: 573
		[SerializeField]
		private TMP_InputField _textMeshPro;

		// Token: 0x0400023E RID: 574
		[SerializeField]
		private GameObject _canvas;
	}
}
