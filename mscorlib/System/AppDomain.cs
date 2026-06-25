using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents an application domain, which is an isolated environment where applications execute. This class cannot be inherited.</summary>
	// Token: 0x02000155 RID: 341
	[Token(Token = "0x2000155")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4EC60", Offset = "0x4E060")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x4EC60", Offset = "0x4E060")]
	[StructLayout(0)]
	public sealed class AppDomain : MarshalByRefObject
	{
		// Token: 0x06000D9E RID: 3486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D9E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private AppDomain()
		{
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D9F")]
		[Address(RVA = "0x98A8A0", Offset = "0x989CA0", VA = "0x1098A8A0")]
		private string getFriendlyName()
		{
			return null;
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA0")]
		[Address(RVA = "0x98AA30", Offset = "0x989E30", VA = "0x1098AA30")]
		private static AppDomain getCurDomain()
		{
			return null;
		}

		/// <summary>Gets the current application domain for the current <see cref="T:System.Threading.Thread" />.</summary>
		/// <returns>The current application domain.</returns>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000140")]
		public static AppDomain CurrentDomain
		{
			[Token(Token = "0x6000DA1")]
			[Address(RVA = "0x98AA30", Offset = "0x989E30", VA = "0x1098AA30")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0x98A170", Offset = "0x989570", VA = "0x1098A170")]
		private Assembly[] GetAssemblies(bool refOnly)
		{
			return null;
		}

		/// <summary>Gets the assemblies that have been loaded into the execution context of this application domain.</summary>
		/// <returns>An array of assemblies in this application domain.</returns>
		/// <exception cref="T:System.AppDomainUnloadedException">The operation is attempted on an unloaded application domain.</exception>
		// Token: 0x06000DA3 RID: 3491 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA3")]
		[Address(RVA = "0x98A190", Offset = "0x989590", VA = "0x1098A190", Slot = "6")]
		public Assembly[] GetAssemblies()
		{
			return null;
		}

		/// <summary>Gets the value stored in the current application domain for the specified name.</summary>
		/// <param name="name">The name of a predefined application domain property, or the name of an application domain property you have defined.</param>
		/// <returns>The value of the <paramref name="name" /> property, or <see langword="null" /> if the property does not exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.AppDomainUnloadedException">The operation is attempted on an unloaded application domain.</exception>
		// Token: 0x06000DA4 RID: 3492 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA4")]
		[Address(RVA = "0x98A1B0", Offset = "0x9895B0", VA = "0x1098A1B0", Slot = "7")]
		public object GetData(string name)
		{
			return null;
		}

		/// <summary>Gives the <see cref="T:System.AppDomain" /> an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		/// <exception cref="T:System.AppDomainUnloadedException">The operation is attempted on an unloaded application domain.</exception>
		// Token: 0x06000DA5 RID: 3493 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA5")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA6")]
		[Address(RVA = "0x98A510", Offset = "0x989910", VA = "0x1098A510")]
		internal Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly)
		{
			return null;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA7")]
		[Address(RVA = "0x98A530", Offset = "0x989930", VA = "0x1098A530")]
		internal Assembly LoadSatellite(AssemblyName assemblyRef, bool throwOnError)
		{
			return null;
		}

		/// <summary>Loads an <see cref="T:System.Reflection.Assembly" /> given its display name.</summary>
		/// <param name="assemblyString">The display name of the assembly. See <see cref="P:System.Reflection.Assembly.FullName" />.</param>
		/// <returns>The loaded assembly.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="assemblyString" /> is <see langword="null" /></exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="assemblyString" /> is not found.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="assemblyString" /> is not a valid assembly.  
		/// -or-  
		/// Version 2.0 or later of the common language runtime is currently loaded and <paramref name="assemblyString" /> was compiled with a later version.</exception>
		/// <exception cref="T:System.AppDomainUnloadedException">The operation is attempted on an unloaded application domain.</exception>
		/// <exception cref="T:System.IO.FileLoadException">An assembly or module was loaded twice with two different evidences.</exception>
		// Token: 0x06000DA8 RID: 3496 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA8")]
		[Address(RVA = "0x98A5F0", Offset = "0x9899F0", VA = "0x1098A5F0", Slot = "8")]
		public Assembly Load(string assemblyString)
		{
			return null;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DA9")]
		[Address(RVA = "0x98A6D0", Offset = "0x989AD0", VA = "0x1098A6D0")]
		internal Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly)
		{
			return null;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DAA")]
		[Address(RVA = "0x98A370", Offset = "0x989770", VA = "0x1098A370")]
		private static AppDomain InternalSetDomainByID(int domain_id)
		{
			return null;
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DAB")]
		[Address(RVA = "0x98A380", Offset = "0x989780", VA = "0x1098A380")]
		private static AppDomain InternalSetDomain(AppDomain context)
		{
			return null;
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DAC")]
		[Address(RVA = "0x98A350", Offset = "0x989750", VA = "0x1098A350")]
		internal static void InternalPushDomainRefByID(int domain_id)
		{
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DAD")]
		[Address(RVA = "0x98A340", Offset = "0x989740", VA = "0x1098A340")]
		internal static void InternalPopDomainRef()
		{
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DAE")]
		[Address(RVA = "0x98A360", Offset = "0x989760", VA = "0x1098A360")]
		internal static Context InternalSetContext(Context context)
		{
			return null;
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DAF")]
		[Address(RVA = "0x98A320", Offset = "0x989720", VA = "0x1098A320")]
		internal static Context InternalGetContext()
		{
			return null;
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DB0")]
		[Address(RVA = "0x98A320", Offset = "0x989720", VA = "0x1098A320")]
		internal static Context InternalGetDefaultContext()
		{
			return null;
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DB1")]
		[Address(RVA = "0x98A330", Offset = "0x989730", VA = "0x1098A330")]
		internal static string InternalGetProcessGuid(string newguid)
		{
			return null;
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DB2")]
		[Address(RVA = "0x98A390", Offset = "0x989790", VA = "0x1098A390")]
		internal static object InvokeInDomainByID(int domain_id, MethodInfo method, object obj, object[] args)
		{
			return null;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DB3")]
		[Address(RVA = "0x98A280", Offset = "0x989680", VA = "0x1098A280")]
		internal static string GetProcessGuid()
		{
			return null;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		[Token(Token = "0x6000DB4")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		private static bool InternalIsFinalizingForUnload(int domain_id)
		{
			return default(bool);
		}

		/// <summary>Indicates whether this application domain is unloading, and the objects it contains are being finalized by the common language runtime.</summary>
		/// <returns>
		///   <see langword="true" /> if this application domain is unloading and the common language runtime has started invoking finalizers; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000DB5 RID: 3509 RVA: 0x0000BC10 File Offset: 0x00009E10
		[Token(Token = "0x6000DB5")]
		[Address(RVA = "0x98A4F0", Offset = "0x9898F0", VA = "0x1098A4F0")]
		public bool IsFinalizingForUnload()
		{
			return default(bool);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0000BC28 File Offset: 0x00009E28
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x98AA40", Offset = "0x989E40", VA = "0x1098AA40")]
		private int getDomainID()
		{
			return 0;
		}

		/// <summary>Gets the current thread identifier.</summary>
		/// <returns>A 32-bit signed integer that is the identifier of the current thread.</returns>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0000BC40 File Offset: 0x00009E40
		[Token(Token = "0x6000DB7")]
		[Address(RVA = "0x98A1A0", Offset = "0x9895A0", VA = "0x1098A1A0")]
		[Obsolete]
		public static int GetCurrentThreadId()
		{
			return 0;
		}

		/// <summary>Obtains a string representation that includes the friendly name of the application domain and any context policies.</summary>
		/// <returns>A string formed by concatenating the literal string "Name:", the friendly name of the application domain, and either string representations of the context policies or the string "There are no context policies."</returns>
		/// <exception cref="T:System.AppDomainUnloadedException">The application domain represented by the current <see cref="T:System.AppDomain" /> has been unloaded.</exception>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DB8")]
		[Address(RVA = "0x98A8A0", Offset = "0x989CA0", VA = "0x1098A8A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB9")]
		[Address(RVA = "0x989AF0", Offset = "0x988EF0", VA = "0x10989AF0")]
		private void DoAssemblyLoad(Assembly assembly)
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DBA")]
		[Address(RVA = "0x989B90", Offset = "0x988F90", VA = "0x10989B90")]
		private Assembly DoAssemblyResolve(string name, Assembly requestingAssembly, bool refonly)
		{
			return null;
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DBB")]
		[Address(RVA = "0x989F20", Offset = "0x989320", VA = "0x10989F20")]
		internal Assembly DoTypeResolve(object name_or_tb)
		{
			return null;
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DBC")]
		[Address(RVA = "0x989E20", Offset = "0x989220", VA = "0x10989E20")]
		internal Assembly DoResourceResolve(string name, Assembly requesting)
		{
			return null;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DBD")]
		[Address(RVA = "0x989E00", Offset = "0x989200", VA = "0x10989E00")]
		private void DoDomainUnload()
		{
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0x98A1D0", Offset = "0x9895D0", VA = "0x1098A1D0")]
		internal byte[] GetMarshalledDomainObjRef()
		{
			return null;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DBF")]
		[Address(RVA = "0x98A7B0", Offset = "0x989BB0", VA = "0x1098A7B0")]
		internal void ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg, out byte[] arrResponse, out CADMethodReturnMessage cadMrm)
		{
		}

		/// <summary>Occurs when an <see cref="T:System.AppDomain" /> is about to be unloaded.</summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000DC0 RID: 3520 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000DC1 RID: 3521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000003")]
		public event EventHandler DomainUnload
		{
			[Token(Token = "0x6000DC0")]
			[Address(RVA = "0x98A8B0", Offset = "0x989CB0", VA = "0x1098A8B0", Slot = "9")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000DC1")]
			[Address(RVA = "0x98AA50", Offset = "0x989E50", VA = "0x1098AA50", Slot = "10")]
			[CompilerGenerated]
			remove
			{
			}
		}

		/// <summary>Occurs when the default application domain's parent process exits.</summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000DC2 RID: 3522 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000DC3 RID: 3523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000004")]
		public event EventHandler ProcessExit
		{
			[Token(Token = "0x6000DC2")]
			[Address(RVA = "0x98A930", Offset = "0x989D30", VA = "0x1098A930", Slot = "11")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000DC3")]
			[Address(RVA = "0x98AAD0", Offset = "0x989ED0", VA = "0x1098AAD0", Slot = "12")]
			[CompilerGenerated]
			remove
			{
			}
		}

		/// <summary>Occurs when an exception is not caught.</summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000DC4 RID: 3524 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000DC5 RID: 3525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000005")]
		public event UnhandledExceptionEventHandler UnhandledException
		{
			[Token(Token = "0x6000DC4")]
			[Address(RVA = "0x98A9B0", Offset = "0x989DB0", VA = "0x1098A9B0", Slot = "13")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000DC5")]
			[Address(RVA = "0x98AB50", Offset = "0x989F50", VA = "0x1098AB50", Slot = "14")]
			[CompilerGenerated]
			remove
			{
			}
		}

		/// <summary>Gets a value that indicates whether the current application domain has a set of permissions that is granted to all assemblies that are loaded into the application domain.</summary>
		/// <returns>
		///   <see langword="true" /> if the current application domain has a homogenous set of permissions; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0000BC58 File Offset: 0x00009E58
		[Token(Token = "0x17000141")]
		[MonoTODO]
		public bool IsHomogenous
		{
			[Token(Token = "0x6000DC6")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether assemblies that are loaded into the current application domain execute with full trust.</summary>
		/// <returns>
		///   <see langword="true" /> if assemblies that are loaded into the current application domain execute with full trust; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0000BC70 File Offset: 0x00009E70
		[Token(Token = "0x17000142")]
		[MonoTODO]
		public bool IsFullyTrusted
		{
			[Token(Token = "0x6000DC7")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000572 RID: 1394
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000572")]
		private IntPtr _mono_app_domain;

		// Token: 0x04000573 RID: 1395
		[Token(Token = "0x4000573")]
		private static string _process_guid;

		// Token: 0x04000574 RID: 1396
		[Token(Token = "0x4000574")]
		[ThreadStatic]
		private static Dictionary<string, object> type_resolve_in_progress;

		// Token: 0x04000575 RID: 1397
		[Token(Token = "0x4000575")]
		[ThreadStatic]
		private static Dictionary<string, object> assembly_resolve_in_progress;

		// Token: 0x04000576 RID: 1398
		[Token(Token = "0x4000576")]
		[ThreadStatic]
		private static Dictionary<string, object> assembly_resolve_in_progress_refonly;

		// Token: 0x04000577 RID: 1399
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000577")]
		private object _evidence;

		// Token: 0x04000578 RID: 1400
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000578")]
		private object _granted;

		// Token: 0x04000579 RID: 1401
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000579")]
		private int _principalPolicy;

		// Token: 0x0400057A RID: 1402
		[Token(Token = "0x400057A")]
		[ThreadStatic]
		private static object _principal;

		// Token: 0x0400057B RID: 1403
		[Token(Token = "0x400057B")]
		private static AppDomain default_domain;

		// Token: 0x0400057C RID: 1404
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400057C")]
		[CompilerGenerated]
		private AssemblyLoadEventHandler AssemblyLoad;

		// Token: 0x0400057D RID: 1405
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400057D")]
		[CompilerGenerated]
		private ResolveEventHandler AssemblyResolve;

		// Token: 0x0400057E RID: 1406
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400057E")]
		[CompilerGenerated]
		private EventHandler DomainUnload;

		// Token: 0x0400057F RID: 1407
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400057F")]
		[CompilerGenerated]
		private EventHandler ProcessExit;

		// Token: 0x04000580 RID: 1408
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000580")]
		[CompilerGenerated]
		private ResolveEventHandler ResourceResolve;

		// Token: 0x04000581 RID: 1409
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000581")]
		[CompilerGenerated]
		private ResolveEventHandler TypeResolve;

		// Token: 0x04000582 RID: 1410
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000582")]
		[CompilerGenerated]
		private UnhandledExceptionEventHandler UnhandledException;

		// Token: 0x04000583 RID: 1411
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000583")]
		[CompilerGenerated]
		private EventHandler<FirstChanceExceptionEventArgs> FirstChanceException;

		// Token: 0x04000584 RID: 1412
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000584")]
		private object _domain_manager;

		// Token: 0x04000585 RID: 1413
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000585")]
		[CompilerGenerated]
		private ResolveEventHandler ReflectionOnlyAssemblyResolve;

		// Token: 0x04000586 RID: 1414
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000586")]
		private object _activation;

		// Token: 0x04000587 RID: 1415
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000587")]
		private object _applicationIdentity;

		// Token: 0x04000588 RID: 1416
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000588")]
		private List<string> compatibility_switch;
	}
}
