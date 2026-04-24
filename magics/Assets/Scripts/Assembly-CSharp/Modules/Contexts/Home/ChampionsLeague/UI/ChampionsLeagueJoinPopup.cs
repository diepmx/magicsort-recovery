using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB2 RID: 2738
	public class ChampionsLeagueJoinPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005CE7 RID: 23783 RVA: 0x0001E471 File Offset: 0x0001C671
		private void Awake()
		{
		}

		// Token: 0x06005CE8 RID: 23784 RVA: 0x0001E473 File Offset: 0x0001C673
		private void OnDestroy()
		{
		}

		// Token: 0x06005CE9 RID: 23785 RVA: 0x0001E475 File Offset: 0x0001C675
		private void OnEnterButtonClicked()
		{
		}

		// Token: 0x06005CEA RID: 23786 RVA: 0x0001E477 File Offset: 0x0001C677
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005CEB RID: 23787 RVA: 0x0001E479 File Offset: 0x0001C679
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005CEC RID: 23788 RVA: 0x0001E47C File Offset: 0x0001C67C
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005CED RID: 23789 RVA: 0x0001E47F File Offset: 0x0001C67F
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003607 RID: 13831
		[SerializeField]
		private Button _enterButton;

		// Token: 0x04003608 RID: 13832
		[SerializeField]
		private GameObject _enterButtonGameObject;

		// Token: 0x04003609 RID: 13833
		[SerializeField]
		private GameObject _closeButtonGameObject;

		// Token: 0x0400360A RID: 13834
		[SerializeField]
		private Animation _animation;

		// Token: 0x0400360B RID: 13835
		[SerializeField]
		private string _entranceAnimationName;

		// Token: 0x0400360C RID: 13836
		[SerializeField]
		private string _idleAnimationName;

		// Token: 0x0400360D RID: 13837
		[SerializeField]
		private UIElementScaler _uIElementScalerForBackground;

		// Token: 0x0400360E RID: 13838
		[SerializeField]
		private SpriteRenderer _cupSpriteRenderer;

		// Token: 0x0400360F RID: 13839
		[SerializeField]
		private List<Sprite> _cupSprites;

		// Token: 0x04003610 RID: 13840
		private ChampionsLeagueService _championsLeagueService;

		// Token: 0x04003611 RID: 13841
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
