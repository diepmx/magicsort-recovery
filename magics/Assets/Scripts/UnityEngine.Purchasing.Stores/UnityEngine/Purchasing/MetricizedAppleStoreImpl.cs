using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Uniject;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	internal class MetricizedAppleStoreImpl : AppleStoreImpl
	{
		private readonly ITelemetryMetricsService m_TelemetryMetricsService;

		public MetricizedAppleStoreImpl(IUtil util, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService)
			: base(null, null)
		{
		}

		public override void FetchStorePromotionOrder(Action<List<Product>> successCallback, Action errorCallback)
		{
		}

		public override void FetchStorePromotionVisibility(Product product, Action<string, AppleStorePromotionVisibility> successCallback, Action errorCallback)
		{
		}

		public override void SetStorePromotionOrder(List<Product> products)
		{
		}

		[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
		public override void RestoreTransactions(Action<bool>? callback)
		{
		}

		public override void RestoreTransactions(Action<bool, string?>? callback)
		{
		}

		public override void RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback)
		{
		}

		public override void ContinuePromotionalPurchases()
		{
		}

		public override void PresentCodeRedemptionSheet()
		{
		}

		public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
		}

		public override void Purchase(ProductDefinition product, string developerPayload)
		{
		}
	}
}
