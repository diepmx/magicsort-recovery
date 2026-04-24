using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000738 RID: 1848
	public class ProfileTokenEquipPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060039ED RID: 14829 RVA: 0x0001321E File Offset: 0x0001141E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x00013220 File Offset: 0x00011420
		private void CreateToken(GameObject tokenPrefab, Transform parent)
		{
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x00013222 File Offset: 0x00011422
		private void UpdateButtonVisuals()
		{
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x00013224 File Offset: 0x00011424
		private void OnEquipButtonClicked()
		{
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x00013226 File Offset: 0x00011426
		private void OnUnequipButtonClicked()
		{
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x00013228 File Offset: 0x00011428
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x0001322B File Offset: 0x0001142B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x0001322E File Offset: 0x0001142E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002121 RID: 8481
		[SerializeField]
		private TextMeshPro _tokenName;

		// Token: 0x04002122 RID: 8482
		[SerializeField]
		private Transform _tokenParent;

		// Token: 0x04002123 RID: 8483
		[SerializeField]
		private Transform _staticTokenParent;

		// Token: 0x04002124 RID: 8484
		[SerializeField]
		private Transform _tokenUIParent;

		// Token: 0x04002125 RID: 8485
		[SerializeField]
		private Button _equipButton;

		// Token: 0x04002126 RID: 8486
		[SerializeField]
		private Transform _equipButtonActiveParent;

		// Token: 0x04002127 RID: 8487
		[SerializeField]
		private Transform _equipButtonDeactiveParent;

		// Token: 0x04002128 RID: 8488
		[SerializeField]
		private Button _unequipButton;

		// Token: 0x04002129 RID: 8489
		private ProfileTokenSprite _tokenSprite;

		// Token: 0x0400212A RID: 8490
		private bool _isUnequippButtonActive;

		// Token: 0x0400212B RID: 8491
		private bool _isEquipButtonClickable;

		// Token: 0x0400212C RID: 8492
		private ProfileTokenSelectionContainer _tokenSelectionContainer;

		// Token: 0x0400212D RID: 8493
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
