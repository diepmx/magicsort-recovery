using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D9 RID: 217
	public class FacebookLoginResultPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x0000343E File Offset: 0x0000163E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00003441 File Offset: 0x00001641
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00003444 File Offset: 0x00001644
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00003446 File Offset: 0x00001646
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00003449 File Offset: 0x00001649
		private void SetupPopupBasedOnResult(FacebookLoginResultPopupKind resultKind)
		{
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0000344B File Offset: 0x0000164B
		private void ActivateSignOut()
		{
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000344D File Offset: 0x0000164D
		private void ActivateSuccess()
		{
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000344F File Offset: 0x0000164F
		private void ActivateFail()
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00003451 File Offset: 0x00001651
		private void ActivateCancel()
		{
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00003453 File Offset: 0x00001653
		private void SetHeaderText(string text)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00003455 File Offset: 0x00001655
		private void SetDescriptionText(string text)
		{
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00003457 File Offset: 0x00001657
		private void SetFunctionButtonText(string text)
		{
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00003459 File Offset: 0x00001659
		private void Awake()
		{
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0000345B File Offset: 0x0000165B
		private void OnDestroy()
		{
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000345D File Offset: 0x0000165D
		private void ClosePopup()
		{
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000345F File Offset: 0x0000165F
		private void OnFunctionButtonClick()
		{
		}

		// Token: 0x040002FD RID: 765
		[SerializeField]
		private Button closeButton;

		// Token: 0x040002FE RID: 766
		[SerializeField]
		private Button functionButton;

		// Token: 0x040002FF RID: 767
		[SerializeField]
		private GameObject successImage;

		// Token: 0x04000300 RID: 768
		[SerializeField]
		private GameObject failImage;

		// Token: 0x04000301 RID: 769
		[SerializeField]
		private TextMeshPro headerText;

		// Token: 0x04000302 RID: 770
		[SerializeField]
		private TextMeshPro descriptionText;

		// Token: 0x04000303 RID: 771
		[SerializeField]
		private TextMeshPro functionButtonText;

		// Token: 0x04000304 RID: 772
		private const string FailHeaderKey = "Fail!";

		// Token: 0x04000305 RID: 773
		private const string FailDescriptionKey = "FacebookLoginResultPopupFailInfo";

		// Token: 0x04000306 RID: 774
		private const string FailFunctionButtonKey = "TryAgain";

		// Token: 0x04000307 RID: 775
		private const string SuccessHeaderKey = "Successful!";

		// Token: 0x04000308 RID: 776
		private const string SuccessDescriptionKey = "FacebookLoginResultPopupSuccessInfo";

		// Token: 0x04000309 RID: 777
		private const string SuccessFunctionButtonKey = "Continue";

		// Token: 0x0400030A RID: 778
		private const string CancelHeaderKey = "Cancelled!";

		// Token: 0x0400030B RID: 779
		private const string CancelDescriptionKey = "FacebookLoginResultPopupCancelInfo";

		// Token: 0x0400030C RID: 780
		private const string CancelFunctionButtonKey = "TryAgain";

		// Token: 0x0400030D RID: 781
		private const string SignOutHeaderKey = "Disconnected!";

		// Token: 0x0400030E RID: 782
		private const string SignOutDescriptionKey = "FacebookLoginResultPopupSignOutInfo";

		// Token: 0x0400030F RID: 783
		private const string SignOutFunctionButtonKey = "Continue";

		// Token: 0x04000310 RID: 784
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x04000311 RID: 785
		private FacebookLoginResultPopupKind _popupKind;
	}
}
