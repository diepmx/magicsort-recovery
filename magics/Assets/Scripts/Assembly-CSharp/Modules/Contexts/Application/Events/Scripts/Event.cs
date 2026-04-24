using System;
using System.Collections.Generic;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BEB RID: 3051
	public class Event
	{
		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x060069C7 RID: 27079 RVA: 0x00022674 File Offset: 0x00020874
		// (set) Token: 0x060069C8 RID: 27080 RVA: 0x0002267C File Offset: 0x0002087C
		public string Name { get; private set; }

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x060069C9 RID: 27081 RVA: 0x00022685 File Offset: 0x00020885
		// (set) Token: 0x060069CA RID: 27082 RVA: 0x0002268D File Offset: 0x0002088D
		public Dictionary<string, object> Data { get; private set; }

		// Token: 0x060069CB RID: 27083 RVA: 0x00022696 File Offset: 0x00020896
		public Event(string name)
		{
		}

		// Token: 0x060069CC RID: 27084 RVA: 0x0002269E File Offset: 0x0002089E
		public void AddData(string key, object value)
		{
		}

		// Token: 0x060069CD RID: 27085 RVA: 0x000226A0 File Offset: 0x000208A0
		public void AddDatas(Dictionary<string, object> dictionary)
		{
		}
	}
}
