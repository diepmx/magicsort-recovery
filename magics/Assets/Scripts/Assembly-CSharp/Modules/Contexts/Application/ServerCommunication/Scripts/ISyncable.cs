using System;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B69 RID: 2921
	public interface ISyncable
	{
		// Token: 0x06006425 RID: 25637
		bool IsDataChangedSinceLastSave();

		// Token: 0x06006426 RID: 25638
		void DataSynced();

		// Token: 0x06006427 RID: 25639
		string SerializeModelForSync();

		// Token: 0x06006428 RID: 25640
		string GetSyncName();

		// Token: 0x06006429 RID: 25641
		void OverwriteModelFromSync(string data);
	}
}
