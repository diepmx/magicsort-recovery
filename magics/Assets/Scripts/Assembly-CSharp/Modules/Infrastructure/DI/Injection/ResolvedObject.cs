using System;
using System.Reflection;

namespace Modules.Infrastructure.DI.Injection
{
	// Token: 0x0200014C RID: 332
	public class ResolvedObject
	{
		// Token: 0x060007FC RID: 2044 RVA: 0x00003D7A File Offset: 0x00001F7A
		public ResolvedObject(Type type, object o, PropertyInfo propertyInfo, FieldInfo fieldInfo)
		{
		}

		// Token: 0x04000445 RID: 1093
		public Type Type;

		// Token: 0x04000446 RID: 1094
		public object Object;

		// Token: 0x04000447 RID: 1095
		public PropertyInfo PropertyInfo;

		// Token: 0x04000448 RID: 1096
		public FieldInfo FieldInfo;
	}
}
