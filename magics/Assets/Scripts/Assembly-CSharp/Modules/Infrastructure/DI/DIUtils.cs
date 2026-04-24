using System;
using System.Collections.Generic;
using System.Reflection;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Infrastructure.DI
{
	// Token: 0x02000127 RID: 295
	public static class DIUtils
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x00003C23 File Offset: 0x00001E23
		public static FieldInfo[] GetFields(Type type)
		{
			return null;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00003C26 File Offset: 0x00001E26
		public static PropertyInfo[] GetProperties(Type type)
		{
			return null;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00003C29 File Offset: 0x00001E29
		public static FieldInfo[] GetFieldsByFieldType(FieldInfo[] fields, Type type)
		{
			return null;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00003C2C File Offset: 0x00001E2C
		public static PropertyInfo[] GetPropertiesByPropertyType(PropertyInfo[] properties, Type type)
		{
			return null;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00003C2F File Offset: 0x00001E2F
		public static FieldInfo[] GetFieldsThatHasInjectAttributeAndNoId(FieldInfo[] fieldInfos)
		{
			return null;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00003C32 File Offset: 0x00001E32
		public static FieldInfo[] GetFieldsThatHasAttribute(FieldInfo[] fieldInfos, Type attributeType)
		{
			return null;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00003C35 File Offset: 0x00001E35
		public static FieldInfo[] GetFieldsThatHasInjectAttributeAndId(FieldInfo[] fieldInfos)
		{
			return null;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00003C38 File Offset: 0x00001E38
		public static PropertyInfo[] GetPropertiesThatHasInjectAttributeAndNoId(PropertyInfo[] propertyInfos)
		{
			return null;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00003C3B File Offset: 0x00001E3B
		public static PropertyInfo[] GetPropertiesThatHasInjectAttributeAndId(PropertyInfo[] propertyInfos)
		{
			return null;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00003C3E File Offset: 0x00001E3E
		public static ParameterInfo[] GetParameterInfosThatHasAttributeAndId(ConstructorInfo constructorInfo)
		{
			return null;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00003C41 File Offset: 0x00001E41
		public static ParameterInfo[] GetParameterInfosThatHasNoAttributeAndId(ConstructorInfo constructorInfo)
		{
			return null;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00003C44 File Offset: 0x00001E44
		public static ConstructorInfo GetConstructorInfoThatHasMaxParameter(UnresolvedType unResolvedType)
		{
			return null;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00003C47 File Offset: 0x00001E47
		public static void FillAllPropertiesAndFieldsWithInstance(Type type, object instance)
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00003C49 File Offset: 0x00001E49
		private static Type GetOneConcreteTypeIfItIsInterfaceOrAbstract(Type type)
		{
			return null;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00003C4C File Offset: 0x00001E4C
		public static bool IsInheritedFromUnity(Type type)
		{
			return false;
		}

		// Token: 0x04000429 RID: 1065
		private static Dictionary<Type, FieldInfo[]> _fieldInfoCache;

		// Token: 0x0400042A RID: 1066
		private static Dictionary<Type, PropertyInfo[]> _propertyInfoCache;
	}
}
