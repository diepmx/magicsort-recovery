using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BC4 RID: 3012
	public class IAPManager : IDetailedStoreListener, IStoreListener, IService, IInitializable, IDisposable
	{
		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06006825 RID: 26661 RVA: 0x00021B61 File Offset: 0x0001FD61
		public bool PurchaseCompletedForNotRequestedIAP
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06006826 RID: 26662 RVA: 0x00021B64 File Offset: 0x0001FD64
		internal Dictionary<string, IAPModel> IAPModels
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006827 RID: 26663 RVA: 0x00021B67 File Offset: 0x0001FD67
		public IAPManager(IAPPurchaseVerificationService iapPurchaseVerificationService, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06006828 RID: 26664 RVA: 0x00021B6F File Offset: 0x0001FD6F
		public void Initialize()
		{
		}

		// Token: 0x06006829 RID: 26665 RVA: 0x00021B71 File Offset: 0x0001FD71
		public void InitializeUnityServices(Dictionary<string, IAPConfigModel> iapConfigModels)
		{
		}

		// Token: 0x0600682A RID: 26666 RVA: 0x00021B73 File Offset: 0x0001FD73
		private void InitializePurchasing(Dictionary<string, IAPConfigModel> iapConfigModels)
		{
		}

		// Token: 0x0600682B RID: 26667 RVA: 0x00021B75 File Offset: 0x0001FD75
		private void InitializeDefaultStore(Dictionary<string, IAPConfigModel> iapConfigModels)
		{
		}

		// Token: 0x0600682C RID: 26668 RVA: 0x00021B77 File Offset: 0x0001FD77
		private IAPModel ConvertIAPConfigModelToIAPModel(IAPConfigModel iapConfigModel)
		{
			return null;
		}

		// Token: 0x0600682D RID: 26669 RVA: 0x00021B7A File Offset: 0x0001FD7A
		public void Dispose()
		{
		}

		// Token: 0x0600682E RID: 26670 RVA: 0x00021B7C File Offset: 0x0001FD7C
		public bool IsInitialized()
		{
			return false;
		}

		// Token: 0x0600682F RID: 26671 RVA: 0x00021B7F File Offset: 0x0001FD7F
		public Task<PurchaseResult> TryPurchase(string productId, IAPReason iapReason)
		{
			return null;
		}

		// Token: 0x06006830 RID: 26672 RVA: 0x00021B82 File Offset: 0x0001FD82
		private void StartPurchaseProcess(string productId)
		{
		}

		// Token: 0x06006831 RID: 26673 RVA: 0x00021B84 File Offset: 0x0001FD84
		public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
		}

		// Token: 0x06006832 RID: 26674 RVA: 0x00021B86 File Offset: 0x0001FD86
		public void OnInitializeFailed(InitializationFailureReason error)
		{
		}

		// Token: 0x06006833 RID: 26675 RVA: 0x00021B88 File Offset: 0x0001FD88
		public void OnInitializeFailed(InitializationFailureReason error, string text)
		{
		}

		// Token: 0x06006834 RID: 26676 RVA: 0x0002AC54 File Offset: 0x00028E54
		public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
		{
			return PurchaseProcessingResult.Complete;
		}

		// Token: 0x06006835 RID: 26677 RVA: 0x00021B8A File Offset: 0x0001FD8A
		private void ProcessPurchaseWithoutVerification(PurchaseEventArgs args)
		{
		}

		// Token: 0x06006836 RID: 26678 RVA: 0x00021B8C File Offset: 0x0001FD8C
		private void ProcessPurchaseWithVerificationAsync(PurchaseEventArgs args)
		{
		}

		// Token: 0x06006837 RID: 26679 RVA: 0x00021B8E File Offset: 0x0001FD8E
		private bool IsRequested(string productId)
		{
			return false;
		}

		// Token: 0x06006838 RID: 26680 RVA: 0x00021B91 File Offset: 0x0001FD91
		private void CompleteNotRequestedInApp(string productId, bool verified)
		{
		}

		// Token: 0x06006839 RID: 26681 RVA: 0x00021B93 File Offset: 0x0001FD93
		public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
		{
		}

		// Token: 0x0600683A RID: 26682 RVA: 0x00021B95 File Offset: 0x0001FD95
		public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureReason)
		{
		}

		// Token: 0x0600683B RID: 26683 RVA: 0x00021B97 File Offset: 0x0001FD97
		private void CompleteRequestedInApp(string productId, PurchaseResult purchaseResult)
		{
		}

		// Token: 0x0600683C RID: 26684 RVA: 0x00021B99 File Offset: 0x0001FD99
		public void RestorePurchases()
		{
		}

		// Token: 0x0600683D RID: 26685 RVA: 0x00021B9B File Offset: 0x0001FD9B
		private void TryRestoreTransaction(bool result, string errorMessage)
		{
		}

		// Token: 0x0600683E RID: 26686 RVA: 0x00021B9D File Offset: 0x0001FD9D
		private void LogIAP(string message)
		{
		}

		// Token: 0x04003C9A RID: 15514
		private static IStoreController m_StoreController;

		// Token: 0x04003C9B RID: 15515
		private static IExtensionProvider m_StoreExtensionProvider;

		// Token: 0x04003C9C RID: 15516
		private RequestedIAP _requestedIAP;

		// Token: 0x04003C9D RID: 15517
		private bool unityServicesInitialized;

		// Token: 0x04003C9E RID: 15518
		private Dictionary<string, IAPModel> _IAPModels;

		// Token: 0x04003C9F RID: 15519
		private IAPPurchaseVerificationService _iapPurchaseVerificationService;

		// Token: 0x04003CA0 RID: 15520
		private bool _purchaseCompletedForNotRequestedIAP;

		// Token: 0x04003CA1 RID: 15521
		private RemoteConfigs _remoteConfigs;
	}
}
