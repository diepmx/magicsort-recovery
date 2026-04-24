using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C2 RID: 962
	public class NewBoosterIntroductionPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600157B RID: 5499 RVA: 0x0000782D File Offset: 0x00005A2D
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0000782F File Offset: 0x00005A2F
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x00007832 File Offset: 0x00005A32
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00007835 File Offset: 0x00005A35
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04000B90 RID: 2960
		[SerializeField]
		private TextMeshPro _titleText;

		// Token: 0x04000B91 RID: 2961
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04000B92 RID: 2962
		[SerializeField]
		private GameObject _revealButton;

		// Token: 0x04000B93 RID: 2963
		[SerializeField]
		private GameObject _megaShuffleButton;

		// Token: 0x04000B94 RID: 2964
		private const string mega_shuffle_title_localization_term = "MegaShuffleTitle";

		// Token: 0x04000B95 RID: 2965
		private const string mega_shuffle_description_localization_term = "MegaShuffleDescription";

		// Token: 0x04000B96 RID: 2966
		private const string reveal_title_localization_term = "RevealTitle";

		// Token: 0x04000B97 RID: 2967
		private const string reveal_description_localization_term = "RevealDescription";

		// Token: 0x04000B98 RID: 2968
		private readonly Vector3 buttonPositionFor2Row;

		// Token: 0x04000B99 RID: 2969
		private readonly Vector3 buttonPositionFor3Row;
	}
}
