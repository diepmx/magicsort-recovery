using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI.FreeLives
{
	// Token: 0x02000593 RID: 1427
	public class FreeLiveView : BasicView
	{
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002B0F RID: 11023 RVA: 0x0000E591 File Offset: 0x0000C791
		// (set) Token: 0x06002B10 RID: 11024 RVA: 0x0000E599 File Offset: 0x0000C799
		public override int Id { get; set; }

		// Token: 0x06002B11 RID: 11025 RVA: 0x0000E5A2 File Offset: 0x0000C7A2
		public void SetViewModel(FreeLiveViewModel viewModel)
		{
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x0000E5A4 File Offset: 0x0000C7A4
		public override void Initialize()
		{
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x0000E5A6 File Offset: 0x0000C7A6
		public override void Recycle()
		{
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000294CC File Offset: 0x000276CC
		public Vector3 GetSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
		private void Awake()
		{
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x0000E5AA File Offset: 0x0000C7AA
		private void OnDestroy()
		{
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0000E5AC File Offset: 0x0000C7AC
		private void OnAddButtonSelect()
		{
		}

		// Token: 0x040017A0 RID: 6048
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x040017A1 RID: 6049
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040017A2 RID: 6050
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x040017A3 RID: 6051
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x040017A4 RID: 6052
		[SerializeField]
		private TMP_Text _userName;

		// Token: 0x040017A5 RID: 6053
		[SerializeField]
		private Button _addButton;

		// Token: 0x040017A7 RID: 6055
		private FreeLiveViewModel _viewModel;

		// Token: 0x040017A8 RID: 6056
		private TeamsService _teamsService;

		// Token: 0x040017A9 RID: 6057
		private InventoryService _inventoryService;
	}
}
