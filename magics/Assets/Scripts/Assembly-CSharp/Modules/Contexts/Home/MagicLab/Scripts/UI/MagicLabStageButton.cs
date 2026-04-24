using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000937 RID: 2359
	public class MagicLabStageButton : Button
	{
		// Token: 0x06004E96 RID: 20118 RVA: 0x00019A08 File Offset: 0x00017C08
		public void Initialize(int stageId)
		{
		}

		// Token: 0x06004E97 RID: 20119 RVA: 0x00019A0A File Offset: 0x00017C0A
		public void ShowSelectedView()
		{
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x00019A0C File Offset: 0x00017C0C
		public void ShowLockedView()
		{
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x00019A0E File Offset: 0x00017C0E
		public void ShowUnlockedView()
		{
		}

		// Token: 0x04002D3D RID: 11581
		[SerializeField]
		private GameObject _selectedView;

		// Token: 0x04002D3E RID: 11582
		[SerializeField]
		private GameObject _lockedView;

		// Token: 0x04002D3F RID: 11583
		[SerializeField]
		private GameObject _unlockedView;

		// Token: 0x04002D40 RID: 11584
		[SerializeField]
		private TextMeshPro _textMeshPro;

		// Token: 0x04002D41 RID: 11585
		private const string stage_localization_term = "Stage";
	}
}
