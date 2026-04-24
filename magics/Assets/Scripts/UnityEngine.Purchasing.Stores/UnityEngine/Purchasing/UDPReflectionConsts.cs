using System.Runtime.InteropServices;

namespace UnityEngine.Purchasing
{
	[StructLayout((LayoutKind)0, Size = 1)]
	internal struct UDPReflectionConsts
	{
		private const string k_UdpEngineNamespace = "UnityEngine.UDP";

		internal const string k_AppStoreSettingsType = "UnityEngine.UDP.AppStoreSettings";

		internal const string k_BuildConfigType = "UnityEngine.UDP.BuildConfig";

		internal const string k_InventoryType = "UnityEngine.UDP.Inventory";

		internal const string k_ProductInfoType = "UnityEngine.UDP.ProductInfo";

		internal const string k_StoreServiceType = "UnityEngine.UDP.StoreService";

		internal const string k_UdpIapBridgeType = "UnityEngine.UDP.UdpIapBridge";

		internal const string k_UserInfoType = "UnityEngine.UDP.UserInfo";

		internal const string k_AppStoreSettingsClientIDField = "UnityClientID";

		internal const string k_AppStoreSettingsAppSlugField = "AppSlug";

		internal const string k_AppStoreSettingsAssetPathField = "appStoreSettingsAssetPath";

		internal const string k_BuildConfigApiEndpointField = "API_ENDPOINT";

		internal const string k_BuildConfigIdEndpointField = "ID_ENDPOINT";

		internal const string k_BuildConfigUdpEndpointField = "UDP_ENDPOINT";

		internal const string k_BuildConfigVersionField = "VERSION";

		internal const string k_InventoryGetProductListMethod = "GetProductList";

		internal const string k_InventoryGetPurchaseInfoMethod = "GetPurchaseInfo";

		internal const string k_InventoryHasPurchaseMethod = "HasPurchase";

		internal const string k_ProductInfoCurrencyProp = "Currency";

		internal const string k_ProductInfoDescProp = "Description";

		internal const string k_ProductInfoPriceProp = "Price";

		internal const string k_ProductnfoPriceAmountMicrosProp = "PriceAmountMicros";

		internal const string k_ProductInfoIdProp = "ProductId";

		internal const string k_ProductInfoTitleProp = "Title";

		internal const string k_StoreServiceNameProp = "StoreName";

		internal const string k_StoreServiceEnableDebugLoggingMethod = "EnableDebugLogging";

		internal const string k_UdpIapBridgeInitMethod = "Initialize";

		internal const string k_UdpIapBridgePurchaseMethod = "Purchase";

		internal const string k_UdpIapBridgeRetrieveProductsMethod = "RetrieveProducts";

		internal const string k_UdpIapBridgeFinishTransactionMethod = "FinishTransaction";

		internal const string k_UserInfoChannelProp = "Channel";

		internal const string k_UserInfoIdProp = "UserId";

		internal const string k_UserInfoLoginTokenProp = "UserLoginToken";
	}
}
