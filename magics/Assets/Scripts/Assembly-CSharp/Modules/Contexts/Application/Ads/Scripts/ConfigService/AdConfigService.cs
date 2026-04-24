using System;
using Modules.Contexts.Application.Player.Scripts;

namespace Modules.Contexts.Application.Ads.Scripts.ConfigService
{
	// Token: 0x02000C2B RID: 3115
	public class AdConfigService
	{
		// Token: 0x06006DC1 RID: 28097 RVA: 0x00023472 File Offset: 0x00021672
		public AdConfigService(AdConfigRemoteService adConfigRemoteService, IPlayerService playerService)
		{
		}

		// Token: 0x06006DC2 RID: 28098 RVA: 0x0002347A File Offset: 0x0002167A
		public void Initialize()
		{
		}

		// Token: 0x06006DC3 RID: 28099 RVA: 0x0002347C File Offset: 0x0002167C
		public bool IsFirebaseAdConfigModelSet()
		{
			return false;
		}

		// Token: 0x06006DC4 RID: 28100 RVA: 0x0002347F File Offset: 0x0002167F
		public void SetAdConfigModels(AdConfigModel firebaseAdConfigModel, AdConfigModelFromBackend adConfigModelFromBackend)
		{
		}

		// Token: 0x06006DC5 RID: 28101 RVA: 0x00023481 File Offset: 0x00021681
		public void OnAttributionModelChanged()
		{
		}

		// Token: 0x06006DC6 RID: 28102 RVA: 0x00023483 File Offset: 0x00021683
		public void OnCpmChanged()
		{
		}

		// Token: 0x06006DC7 RID: 28103 RVA: 0x00023485 File Offset: 0x00021685
		private void SendGetRequest()
		{
		}

		// Token: 0x06006DC8 RID: 28104 RVA: 0x00023487 File Offset: 0x00021687
		public AdConfigModel GetAdConfigModel()
		{
			return null;
		}

		// Token: 0x06006DC9 RID: 28105 RVA: 0x0002348A File Offset: 0x0002168A
		private void CacheAdConfigs(AdConfigModel adConfigModel)
		{
		}

		// Token: 0x06006DCA RID: 28106 RVA: 0x0002348C File Offset: 0x0002168C
		private bool TryGetCachedAdConfig(out AdConfigModel adConfigModel)
		{
			adConfigModel = null;
			return false;
		}

		// Token: 0x06006DCB RID: 28107 RVA: 0x00023492 File Offset: 0x00021692
		private void Cache<T>(T model, string fileName)
		{
		}

		// Token: 0x06006DCC RID: 28108 RVA: 0x0002AD74 File Offset: 0x00028F74
		private T LoadCachedConfig<T>(string fileName)
		{
			return default(T);
		}

		// Token: 0x06006DCD RID: 28109 RVA: 0x00023494 File Offset: 0x00021694
		private bool IsCached(string fileName)
		{
			return false;
		}

		// Token: 0x06006DCE RID: 28110 RVA: 0x00023497 File Offset: 0x00021697
		private void DeleteCachedConfig(string fileName)
		{
		}

		// Token: 0x04003EC9 RID: 16073
		private const string CachedDirectoryName = "GrandConfigs";

		// Token: 0x04003ECA RID: 16074
		private const string CachedFileName = "GrandCachedAdConfig";

		// Token: 0x04003ECB RID: 16075
		private AdConfigRemoteService _adConfigRemoteService;

		// Token: 0x04003ECC RID: 16076
		private AdConfigModel _grandAdConfigModel;

		// Token: 0x04003ECD RID: 16077
		private AdConfigModel _firebaseAdConfigModel;

		// Token: 0x04003ECE RID: 16078
		private AdConfigModelFromBackend _firebaseAdConfigModelFromBackend;

		// Token: 0x04003ECF RID: 16079
		private IPlayerService _playerService;
	}
}
