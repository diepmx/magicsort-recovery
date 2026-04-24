using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA0 RID: 2720
	public class CollectionThemeView : MonoBehaviour
	{
		// Token: 0x06005C7C RID: 23676 RVA: 0x0001E1E7 File Offset: 0x0001C3E7
		public void Initialize(CollectionThemeData themeData, CollectionViewModel viewModel)
		{
		}

		// Token: 0x06005C7D RID: 23677 RVA: 0x0001E1E9 File Offset: 0x0001C3E9
		private void UpdateProgress()
		{
		}

		// Token: 0x06005C7E RID: 23678 RVA: 0x0001E1EB File Offset: 0x0001C3EB
		private void UpdateNewCardCount()
		{
		}

		// Token: 0x06005C7F RID: 23679 RVA: 0x0001E1ED File Offset: 0x0001C3ED
		private void OnThemeSelected()
		{
		}

		// Token: 0x040035AF RID: 13743
		[SerializeField]
		private SpriteRenderer _icon;

		// Token: 0x040035B0 RID: 13744
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x040035B1 RID: 13745
		[SerializeField]
		private TextMeshPro _newCardText;

		// Token: 0x040035B2 RID: 13746
		[SerializeField]
		private Transform _newCardIconParent;

		// Token: 0x040035B3 RID: 13747
		[SerializeField]
		private CollectionProgressView _progressView;

		// Token: 0x040035B4 RID: 13748
		[SerializeField]
		private Button _button;

		// Token: 0x040035B5 RID: 13749
		private CollectionThemeData _themeData;

		// Token: 0x040035B6 RID: 13750
		private CollectionViewModel _viewModel;
	}
}
