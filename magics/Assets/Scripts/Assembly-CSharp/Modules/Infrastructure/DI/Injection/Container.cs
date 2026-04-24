using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace Modules.Infrastructure.DI.Injection
{
	// Token: 0x02000141 RID: 321
	public class Container : IDisposable, IAsyncInitializable
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00003CDC File Offset: 0x00001EDC
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x00003CE4 File Offset: 0x00001EE4
		public Container ChildContainer { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00003CED File Offset: 0x00001EED
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00003CF5 File Offset: 0x00001EF5
		public Container ParentContainer { get; set; }

		// Token: 0x060007D2 RID: 2002 RVA: 0x00003CFE File Offset: 0x00001EFE
		public void RegisterSingleton(Type asType, Type realType, bool autoInitialize = true)
		{
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00003D00 File Offset: 0x00001F00
		public void RegisterSingletonWithId(Type asType, object instance, string id, bool autoInitialize = true)
		{
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00003D02 File Offset: 0x00001F02
		public void RegisterSingletonUsingInstance<T>(T instance, bool autoInitialize = true)
		{
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00003D04 File Offset: 0x00001F04
		public void RegisterTransient<T>(Type type)
		{
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00003D06 File Offset: 0x00001F06
		public Task InitializeAsync()
		{
			return null;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00003D09 File Offset: 0x00001F09
		public void InitializeDataInitializables()
		{
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00003D0B File Offset: 0x00001F0B
		public void InitializeLateInitializables()
		{
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00003D0D File Offset: 0x00001F0D
		public void ResolveInstance(object instance)
		{
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00003D0F File Offset: 0x00001F0F
		public void ResolveMono(object instance)
		{
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00003D11 File Offset: 0x00001F11
		private void ResolveInstance(UnresolvedType unResolvedType, object instance)
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00003D13 File Offset: 0x00001F13
		private void ResolveWithConstructor(ConstructorInfo constructorInfo, UnresolvedType unResolvedType, object instance)
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00003D15 File Offset: 0x00001F15
		private void ResolveWithFieldsAndProperties(UnresolvedType unResolvedType, object instance)
		{
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00003D17 File Offset: 0x00001F17
		private static void SetResolvedObjectsToFieldsAndProperties(UnresolvedType unResolvedType, object instance, List<ResolvedObject> resolvedObjects)
		{
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00003D19 File Offset: 0x00001F19
		private bool CanResolveWithoutId(Type type)
		{
			return false;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00003D1C File Offset: 0x00001F1C
		private object ResolveWithoutId(Type type)
		{
			return null;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00003D1F File Offset: 0x00001F1F
		private bool CanResolveWithId(Type type, string key)
		{
			return false;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00003D22 File Offset: 0x00001F22
		private object ResolveWithId(Type type, string key)
		{
			return null;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00027B2C File Offset: 0x00025D2C
		public T GetInstance<T>()
		{
			return default(T);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00003D25 File Offset: 0x00001F25
		public object GetInstanceByKey<T>(string key)
		{
			return null;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00003D28 File Offset: 0x00001F28
		public void Dispose()
		{
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00003D2A File Offset: 0x00001F2A
		public List<T> GetInstancesByInterfaceType<T>() where T : class
		{
			return null;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00003D2D File Offset: 0x00001F2D
		public void UpdateServices()
		{
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00003D2F File Offset: 0x00001F2F
		public void UpdateLateLoginServices()
		{
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00003D31 File Offset: 0x00001F31
		public void InitializeServicesForNewDownload()
		{
		}

		// Token: 0x04000434 RID: 1076
		private readonly Dictionary<Type, object> _singletons;

		// Token: 0x04000435 RID: 1077
		private readonly Dictionary<ValueTuple<Type, string>, object> _singletonsWithId;

		// Token: 0x04000436 RID: 1078
		private readonly Dictionary<Type, Type> _transients;

		// Token: 0x04000437 RID: 1079
		private readonly Dictionary<UnresolvedType, object> _singletonsWaitingForResolve;

		// Token: 0x04000438 RID: 1080
		private readonly Dictionary<ValueTuple<UnresolvedType, string>, object> _singletonsWaitingForResolveWithId;

		// Token: 0x04000439 RID: 1081
		private List<InstanceInfo> _allInstances;
	}
}
