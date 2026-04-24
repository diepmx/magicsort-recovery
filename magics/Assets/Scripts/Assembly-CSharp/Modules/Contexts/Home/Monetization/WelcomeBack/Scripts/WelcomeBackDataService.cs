using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076A RID: 1898
	public class WelcomeBackDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003BCF RID: 15311 RVA: 0x00013B34 File Offset: 0x00011D34
		public WelcomeBackDataService(ISaveLoad<WelcomeBackDataModel> saveLoad)
		{
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x00013B3C File Offset: 0x00011D3C
		public void Initialize()
		{
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x00013B3E File Offset: 0x00011D3E
		public void Dispose()
		{
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x00013B40 File Offset: 0x00011D40
		public void LateUpdate()
		{
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x00013B42 File Offset: 0x00011D42
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x00013B45 File Offset: 0x00011D45
		public void DataSynced()
		{
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x00013B47 File Offset: 0x00011D47
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x00013B4A File Offset: 0x00011D4A
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x00013B4D File Offset: 0x00011D4D
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x00013B4F File Offset: 0x00011D4F
		public void DeleteData()
		{
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x00013B51 File Offset: 0x00011D51
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x00013B53 File Offset: 0x00011D53
		public bool HasWelcomeBack()
		{
			return false;
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x00013B56 File Offset: 0x00011D56
		public bool HasWelcomeBackToClaim()
		{
			return false;
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x00013B59 File Offset: 0x00011D59
		[CanBeNull]
		public WelcomeBackPackage GetWelcomeBackToClaim()
		{
			return null;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x00013B5C File Offset: 0x00011D5C
		[CanBeNull]
		public WelcomeBackPackage GetWelcomeBackToSendClaimRequest()
		{
			return null;
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x00013B5F File Offset: 0x00011D5F
		public void AddWelcomeBack(WelcomeBackPackage welcomeBack)
		{
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x00013B61 File Offset: 0x00011D61
		public void RemoveWelcomeBack()
		{
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x00013B63 File Offset: 0x00011D63
		public void SetWelcomeBackIsClaimed(bool isClaimed)
		{
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x00013B65 File Offset: 0x00011D65
		public void AddPreviousWelcomeBackId(string welcomeBackId)
		{
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x00013B67 File Offset: 0x00011D67
		public bool ContainsPreviousWelcomeBack(string welcomeBackId)
		{
			return false;
		}

		// Token: 0x04002267 RID: 8807
		private readonly ISaveLoad<WelcomeBackDataModel> _saveLoad;

		// Token: 0x04002268 RID: 8808
		private WelcomeBackDataModel _model;

		// Token: 0x04002269 RID: 8809
		private bool _isMarkedForLateUpdate;

		// Token: 0x0400226A RID: 8810
		private bool _isDataChangedSinceLastSave;
	}
}
