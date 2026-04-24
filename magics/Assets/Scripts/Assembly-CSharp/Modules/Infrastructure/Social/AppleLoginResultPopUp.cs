using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000CE RID: 206
	public class AppleLoginResultPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x00003306 File Offset: 0x00001506
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00003308 File Offset: 0x00001508
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0000330B File Offset: 0x0000150B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0000330E File Offset: 0x0000150E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00003311 File Offset: 0x00001511
		private void SetupPopupBasedOnResult(AppleLoginResultPopupKind resultKind)
		{
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00003313 File Offset: 0x00001513
		private void ActivateSignOut()
		{
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00003315 File Offset: 0x00001515
		private void ActivateSuccess()
		{
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00003317 File Offset: 0x00001517
		private void ActivateFail()
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00003319 File Offset: 0x00001519
		private void ActivateCancel()
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0000331B File Offset: 0x0000151B
		private void SetHeaderText(string text)
		{
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0000331D File Offset: 0x0000151D
		private void SetDescriptionText(string text)
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000331F File Offset: 0x0000151F
		private void SetFunctionButtonText(string text)
		{
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00003321 File Offset: 0x00001521
		private void Awake()
		{
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00003323 File Offset: 0x00001523
		private void OnDestroy()
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00003325 File Offset: 0x00001525
		private void ClosePopup()
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00003327 File Offset: 0x00001527
		private void OnFunctionButtonClick()
		{
		}

		// Token: 0x040002C9 RID: 713
		[SerializeField]
		private Button closeButton;

		// Token: 0x040002CA RID: 714
		[SerializeField]
		private Button functionButton;

		// Token: 0x040002CB RID: 715
		[SerializeField]
		private GameObject successImage;

		// Token: 0x040002CC RID: 716
		[SerializeField]
		private GameObject failImage;

		// Token: 0x040002CD RID: 717
		[SerializeField]
		private TextMeshPro headerText;

		// Token: 0x040002CE RID: 718
		[SerializeField]
		private TextMeshPro descriptionText;

		// Token: 0x040002CF RID: 719
		[SerializeField]
		private TextMeshPro functionButtonText;

		// Token: 0x040002D0 RID: 720
		private const string FailHeaderKey = "Fail!";

		// Token: 0x040002D1 RID: 721
		private const string FailDescriptionKey = "AppleLoginResultPopupFailInfo";

		// Token: 0x040002D2 RID: 722
		private const string FailFunctionButtonKey = "TryAgain";

		// Token: 0x040002D3 RID: 723
		private const string SuccessHeaderKey = "Successful!";

		// Token: 0x040002D4 RID: 724
		private const string SuccessDescriptionKey = "AppleLoginResultPopupSuccessInfo";

		// Token: 0x040002D5 RID: 725
		private const string SuccessFunctionButtonKey = "Continue";

		// Token: 0x040002D6 RID: 726
		private const string CancelHeaderKey = "Cancelled!";

		// Token: 0x040002D7 RID: 727
		private const string CancelDescriptionKey = "AppleLoginResultPopupCancelInfo";

		// Token: 0x040002D8 RID: 728
		private const string CancelFunctionButtonKey = "TryAgain";

		// Token: 0x040002D9 RID: 729
		private const string SignOutHeaderKey = "Disconnected!";

		// Token: 0x040002DA RID: 730
		private const string SignOutDescriptionKey = "AppleLoginResultPopupSignOutInfo";

		// Token: 0x040002DB RID: 731
		private const string SignOutFunctionButtonKey = "Continue";

		// Token: 0x040002DC RID: 732
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040002DD RID: 733
		private AppleLoginResultPopupKind _popupKind;
	}
}
