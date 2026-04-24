using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000588 RID: 1416
	public class TeamsWarningPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002AB2 RID: 10930 RVA: 0x0000E3EA File Offset: 0x0000C5EA
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x0000E3EC File Offset: 0x0000C5EC
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x0000E3EF File Offset: 0x0000C5EF
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x0000E3F5 File Offset: 0x0000C5F5
		private void Awake()
		{
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0000E3F7 File Offset: 0x0000C5F7
		private void OnDestroy()
		{
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0000E3F9 File Offset: 0x0000C5F9
		private void ClosePopup()
		{
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0000E3FB File Offset: 0x0000C5FB
		private void SetDescriptionText(int errorCode)
		{
		}

		// Token: 0x04001758 RID: 5976
		[SerializeField]
		private List<Button> closeButtons;

		// Token: 0x04001759 RID: 5977
		[SerializeField]
		private TextMeshPro _descriptionText;
	}
}
