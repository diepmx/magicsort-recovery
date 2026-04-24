using System;
using System.Runtime.CompilerServices;
using EasyButtons;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200054D RID: 1357
	public class TeamsAskCardViewButton : MonoBehaviour
	{
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06002900 RID: 10496 RVA: 0x0000DE4D File Offset: 0x0000C04D
		// (remove) Token: 0x06002901 RID: 10497 RVA: 0x0000DE4F File Offset: 0x0000C04F
		public event Action<CollectionCardData, TeamsAskCardViewButton> OnTeamsAskCardViewButtonSelected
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

		// Token: 0x06002902 RID: 10498 RVA: 0x0000DE51 File Offset: 0x0000C051
		private void OnEnable()
		{
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x0000DE53 File Offset: 0x0000C053
		private void OnDisable()
		{
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0000DE55 File Offset: 0x0000C055
		private void OnButtonSelected()
		{
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x0000DE57 File Offset: 0x0000C057
		public void Deselect()
		{
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0000DE59 File Offset: 0x0000C059
		public void Select()
		{
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x0000DE5B File Offset: 0x0000C05B
		[Button]
		private void Init()
		{
		}

		// Token: 0x040015D9 RID: 5593
		[SerializeField]
		private CollectionCardView _cardView;

		// Token: 0x040015DA RID: 5594
		[SerializeField]
		private Button _button;

		// Token: 0x040015DB RID: 5595
		[SerializeField]
		private GameObject _selectionHighlight;

		// Token: 0x040015DC RID: 5596
		[SerializeField]
		private GameObject _notSelectedTint;
	}
}
