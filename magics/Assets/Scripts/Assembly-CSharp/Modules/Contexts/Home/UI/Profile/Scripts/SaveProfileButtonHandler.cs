using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200073B RID: 1851
	public class SaveProfileButtonHandler : MonoBehaviour
	{
		// Token: 0x06003A0F RID: 14863 RVA: 0x000132AD File Offset: 0x000114AD
		private void Awake()
		{
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x000132AF File Offset: 0x000114AF
		private void OnDestroy()
		{
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000132B1 File Offset: 0x000114B1
		private void OnButtonClick()
		{
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000132B3 File Offset: 0x000114B3
		private bool IsNameInputValid(string name)
		{
			return false;
		}

		// Token: 0x0400213A RID: 8506
		[SerializeField]
		private Button _button;

		// Token: 0x0400213B RID: 8507
		[SerializeField]
		private ProfileSpriteSelectionContainer _spriteSelectionContainer;

		// Token: 0x0400213C RID: 8508
		[SerializeField]
		private ProfileTokenSelectionContainer _tokenSelectionContainer;

		// Token: 0x0400213D RID: 8509
		[SerializeField]
		private ProfileFrameSelectionContainer _frameSelectionContainer;

		// Token: 0x0400213E RID: 8510
		[SerializeField]
		private ProfileNameStyleSelectionContainer _nameStyleSelectionContainer;

		// Token: 0x0400213F RID: 8511
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x04002140 RID: 8512
		private const string profile_name_warning_localization_term = "ProfileNameWarning";

		// Token: 0x04002141 RID: 8513
		private const string profile_picture_warning_localization_term = "ProfilePictureWarning";
	}
}
