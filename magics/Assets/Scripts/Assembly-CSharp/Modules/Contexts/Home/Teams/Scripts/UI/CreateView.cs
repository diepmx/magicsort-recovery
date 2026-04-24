using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000566 RID: 1382
	public class CreateView : MonoBehaviour
	{
		// Token: 0x060029BA RID: 10682 RVA: 0x0000E09B File Offset: 0x0000C29B
		public void Show()
		{
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x0000E09D File Offset: 0x0000C29D
		public void Hide()
		{
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0000E09F File Offset: 0x0000C29F
		public void Initialize()
		{
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x0000E0A1 File Offset: 0x0000C2A1
		public void Dispose()
		{
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0000E0A3 File Offset: 0x0000C2A3
		private void OnChooseButtonSelected()
		{
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x0000E0A5 File Offset: 0x0000C2A5
		private void OnNameInputSelected()
		{
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x0000E0A7 File Offset: 0x0000C2A7
		private void OnDescriptionInputSelected()
		{
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0000E0A9 File Offset: 0x0000C2A9
		private void OnCreateButtonSelected()
		{
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x0000E0AB File Offset: 0x0000C2AB
		private void OnRequiredLevelLeftButtonSelected()
		{
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x0000E0AD File Offset: 0x0000C2AD
		private void OnRequiredLevelRightButtonSelected()
		{
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x0000E0AF File Offset: 0x0000C2AF
		private void ResetInputs()
		{
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x0000E0B1 File Offset: 0x0000C2B1
		private void OnSelectedBadgeUpdated(int badgeId)
		{
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x0000E0B3 File Offset: 0x0000C2B3
		private void OnNameInputChanged(string value)
		{
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x0000E0B5 File Offset: 0x0000C2B5
		private void OnDescriptionInputChanged(string description)
		{
		}

		// Token: 0x04001676 RID: 5750
		[SerializeField]
		private TMP_InputField _nameInput;

		// Token: 0x04001677 RID: 5751
		[SerializeField]
		private TMP_InputField _descriptionInput;

		// Token: 0x04001678 RID: 5752
		[SerializeField]
		private TMP_Text _nameInputPlaceholder;

		// Token: 0x04001679 RID: 5753
		[SerializeField]
		private TMP_Text _descriptionInputPlaceholder;

		// Token: 0x0400167A RID: 5754
		[SerializeField]
		private Button _chooseBadgeButton;

		// Token: 0x0400167B RID: 5755
		[SerializeField]
		private Button _nameInputActivator;

		// Token: 0x0400167C RID: 5756
		[SerializeField]
		private Button _descriptionInputActivator;

		// Token: 0x0400167D RID: 5757
		[SerializeField]
		private Button _requiredLevelLeftButton;

		// Token: 0x0400167E RID: 5758
		[SerializeField]
		private Button _requiredLevelRightButton;

		// Token: 0x0400167F RID: 5759
		[SerializeField]
		private TMP_Text _requiredLevelText;

		// Token: 0x04001680 RID: 5760
		[SerializeField]
		private TMP_Text _costText;

		// Token: 0x04001681 RID: 5761
		[SerializeField]
		private Button _createButton;

		// Token: 0x04001682 RID: 5762
		[SerializeField]
		private SpriteRenderer _selectedBadge;

		// Token: 0x04001683 RID: 5763
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x04001684 RID: 5764
		[SerializeField]
		private TeamTypeToggleView _toggleView;

		// Token: 0x04001685 RID: 5765
		[SerializeField]
		private BadgeSelectionView _badgeSelectionView;

		// Token: 0x04001686 RID: 5766
		private IPlayerService _playerService;

		// Token: 0x04001687 RID: 5767
		private InventoryService _inventoryService;

		// Token: 0x04001688 RID: 5768
		private TeamsService _teamsService;

		// Token: 0x04001689 RID: 5769
		private int _requiredLevel;

		// Token: 0x0400168A RID: 5770
		private int _selectedBadgeId;

		// Token: 0x0400168B RID: 5771
		private int _levelStep;
	}
}
