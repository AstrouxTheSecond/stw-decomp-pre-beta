using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Threading;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents an assembly, which is a reusable, versionable, and self-describing building block of a common language runtime application.</summary>
	// Token: 0x0200022F RID: 559
	[Token(Token = "0x200022F")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x9DF0", Offset = "0x91F0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x9DF0", Offset = "0x91F0")]
	[ComDefaultInterface(typeof(_Assembly))]
	[Serializable]
	[StructLayout(0)]
	public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.Assembly" /> class.</summary>
		// Token: 0x0600133E RID: 4926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600133E")]
		[Address(RVA = "0xAFCFC0", Offset = "0xAFC3C0", VA = "0x10AFCFC0")]
		protected Assembly()
		{
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600133F")]
		[Address(RVA = "0xAFC020", Offset = "0xAFB420", VA = "0x10AFC020")]
		private string get_code_base(bool escaped)
		{
			return null;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001340")]
		[Address(RVA = "0xAFD060", Offset = "0xAFC460", VA = "0x10AFD060")]
		private string get_fullname()
		{
			return null;
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001341")]
		[Address(RVA = "0xAFD070", Offset = "0xAFC470", VA = "0x10AFD070")]
		private string get_location()
		{
			return null;
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001342")]
		[Address(RVA = "0xAFBF60", Offset = "0xAFB360", VA = "0x10AFBF60")]
		internal static string GetAotId()
		{
			return null;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001343")]
		[Address(RVA = "0xAFC020", Offset = "0xAFB420", VA = "0x10AFC020")]
		private string GetCodeBase(bool escaped)
		{
			return null;
		}

		/// <summary>Gets the location of the assembly as specified originally, for example, in an <see cref="T:System.Reflection.AssemblyName" /> object.</summary>
		/// <returns>The location of the assembly as specified originally.</returns>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F7")]
		public virtual string CodeBase
		{
			[Token(Token = "0x6001344")]
			[Address(RVA = "0xAFD000", Offset = "0xAFC400", VA = "0x10AFD000", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the display name of the assembly.</summary>
		/// <returns>The display name of the assembly.</returns>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F8")]
		public virtual string FullName
		{
			[Token(Token = "0x6001345")]
			[Address(RVA = "0x3DD2E0", Offset = "0x3DC6E0", VA = "0x103DD2E0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the full path or UNC location of the loaded file that contains the manifest.</summary>
		/// <returns>The location of the loaded file that contains the manifest. If the loaded file was shadow-copied, the location is that of the file after being shadow-copied. If the assembly is loaded from a byte array, such as when using the <see cref="M:System.Reflection.Assembly.Load(System.Byte[])" /> method overload, the value returned is an empty string ("").</returns>
		/// <exception cref="T:System.NotSupportedException">The current assembly is a dynamic assembly, represented by an <see cref="T:System.Reflection.Emit.AssemblyBuilder" /> object.</exception>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F9")]
		public virtual string Location
		{
			[Token(Token = "0x6001346")]
			[Address(RVA = "0xAFD010", Offset = "0xAFC410", VA = "0x10AFD010", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets serialization information with all of the data needed to reinstantiate this assembly.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06001347 RID: 4935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001347")]
		[Address(RVA = "0xAFC880", Offset = "0xAFBC80", VA = "0x10AFC880", Slot = "11")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Indicates whether or not a specified attribute has been applied to the assembly.</summary>
		/// <param name="attributeType">The type of the attribute to be checked for this assembly.</param>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>
		///   <see langword="true" /> if the attribute has been applied to the assembly; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> uses an invalid type.</exception>
		// Token: 0x06001348 RID: 4936 RVA: 0x0000E808 File Offset: 0x0000CA08
		[Token(Token = "0x6001348")]
		[Address(RVA = "0xAFCDA0", Offset = "0xAFC1A0", VA = "0x10AFCDA0", Slot = "12")]
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		/// <summary>Gets all the custom attributes for this assembly.</summary>
		/// <param name="inherit">This argument is ignored for objects of type <see cref="T:System.Reflection.Assembly" />.</param>
		/// <returns>An array that contains the custom attributes for this assembly.</returns>
		// Token: 0x06001349 RID: 4937 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001349")]
		[Address(RVA = "0xAFC040", Offset = "0xAFB440", VA = "0x10AFC040", Slot = "13")]
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Gets the custom attributes for this assembly as specified by type.</summary>
		/// <param name="attributeType">The type for which the custom attributes are to be returned.</param>
		/// <param name="inherit">This argument is ignored for objects of type <see cref="T:System.Reflection.Assembly" />.</param>
		/// <returns>An array that contains the custom attributes for this assembly as specified by <paramref name="attributeType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not a runtime type.</exception>
		// Token: 0x0600134A RID: 4938 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600134A")]
		[Address(RVA = "0xAFC090", Offset = "0xAFB490", VA = "0x10AFC090", Slot = "14")]
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0000E820 File Offset: 0x0000CA20
		[Token(Token = "0x600134B")]
		[Address(RVA = "0xAFC240", Offset = "0xAFB640", VA = "0x10AFC240")]
		internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module)
		{
			return 0;
		}

		/// <summary>Loads the specified manifest resource from this assembly.</summary>
		/// <param name="name">The case-sensitive name of the manifest resource being requested.</param>
		/// <returns>The manifest resource; or <see langword="null" /> if no resources were specified during compilation or if the resource is not visible to the caller.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="name" /> parameter is an empty string ("").</exception>
		/// <exception cref="T:System.IO.FileLoadException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///
		///
		///  A file that was found could not be loaded.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="name" /> was not found.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="name" /> is not a valid assembly.</exception>
		/// <exception cref="T:System.NotImplementedException">Resource length is greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x0600134C RID: 4940 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600134C")]
		[Address(RVA = "0xAFC270", Offset = "0xAFB670", VA = "0x10AFC270", Slot = "15")]
		public virtual Stream GetManifestResourceStream(string name)
		{
			return null;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600134D")]
		[Address(RVA = "0xAFC620", Offset = "0xAFBA20", VA = "0x10AFC620")]
		internal Stream GetManifestResourceStream(Type type, string name, bool skipSecurityCheck, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600134E")]
		[Address(RVA = "0xAFC540", Offset = "0xAFB940", VA = "0x10AFC540")]
		internal Stream GetManifestResourceStream(string name, ref StackCrawlMark stackMark, bool skipSecurityCheck)
		{
			return null;
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600134F")]
		[Address(RVA = "0xAFC900", Offset = "0xAFBD00", VA = "0x10AFC900")]
		internal string GetSimpleName()
		{
			return null;
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001350")]
		[Address(RVA = "0xAFC8D0", Offset = "0xAFBCD0", VA = "0x10AFC8D0")]
		internal byte[] GetPublicKey()
		{
			return null;
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001351")]
		[Address(RVA = "0xAFCA10", Offset = "0xAFBE10", VA = "0x10AFCA10")]
		internal Version GetVersion()
		{
			return null;
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x0000E838 File Offset: 0x0000CA38
		[Token(Token = "0x6001352")]
		[Address(RVA = "0xAFC110", Offset = "0xAFB510", VA = "0x10AFC110")]
		private AssemblyNameFlags GetFlags()
		{
			return AssemblyNameFlags.None;
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001353")]
		[Address(RVA = "0xAFC9F0", Offset = "0xAFBDF0", VA = "0x10AFC9F0", Slot = "16")]
		internal virtual Type[] GetTypes(bool exportedOnly)
		{
			return null;
		}

		/// <summary>Gets the types defined in this assembly.</summary>
		/// <returns>An array that contains all the types that are defined in this assembly.</returns>
		/// <exception cref="T:System.Reflection.ReflectionTypeLoadException">The assembly contains one or more types that cannot be loaded. The array returned by the <see cref="P:System.Reflection.ReflectionTypeLoadException.Types" /> property of this exception contains a <see cref="T:System.Type" /> object for each type that was loaded and <see langword="null" /> for each type that could not be loaded, while the <see cref="P:System.Reflection.ReflectionTypeLoadException.LoaderExceptions" /> property contains an exception for each type that could not be loaded.</exception>
		// Token: 0x06001354 RID: 4948 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001354")]
		[Address(RVA = "0xAFC9D0", Offset = "0xAFBDD0", VA = "0x10AFC9D0", Slot = "17")]
		public virtual Type[] GetTypes()
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> object with the specified name in the assembly instance and optionally throws an exception if the type is not found.</summary>
		/// <param name="name">The full name of the type.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> to throw an exception if the type is not found; <see langword="false" /> to return <see langword="null" />.</param>
		/// <returns>An object that represents the specified class.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is invalid.  
		/// -or-  
		/// The length of <paramref name="name" /> exceeds 1024 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="throwOnError" /> is <see langword="true" />, and the type cannot be found.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="name" /> requires a dependent assembly that could not be found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">
		///   <paramref name="name" /> requires a dependent assembly that was found but could not be loaded.  
		/// -or-  
		/// The current assembly was loaded into the reflection-only context, and <paramref name="name" /> requires a dependent assembly that was not preloaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="name" /> requires a dependent assembly, but the file is not a valid assembly.  
		/// -or-  
		/// <paramref name="name" /> requires a dependent assembly which was compiled for a version of the runtime later than the currently loaded version.</exception>
		// Token: 0x06001355 RID: 4949 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001355")]
		[Address(RVA = "0xAFC970", Offset = "0xAFBD70", VA = "0x10AFC970", Slot = "18")]
		public virtual Type GetType(string name, bool throwOnError)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> object with the specified name in the assembly instance.</summary>
		/// <param name="name">The full name of the type.</param>
		/// <returns>An object that represents the specified class, or <see langword="null" /> if the class is not found.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is invalid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="name" /> requires a dependent assembly that could not be found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///     <paramref name="name" /> requires a dependent assembly that was found but could not be loaded.  
		///  -or-  
		///  The current assembly was loaded into the reflection-only context, and <paramref name="name" /> requires a dependent assembly that was not preloaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="name" /> requires a dependent assembly, but the file is not a valid assembly.  
		/// -or-  
		/// <paramref name="name" /> requires a dependent assembly which was compiled for a version of the runtime later than the currently loaded version.</exception>
		// Token: 0x06001356 RID: 4950 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001356")]
		[Address(RVA = "0xAFC9A0", Offset = "0xAFBDA0", VA = "0x10AFC9A0", Slot = "19")]
		public virtual Type GetType(string name)
		{
			return null;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001357")]
		[Address(RVA = "0xAFCD80", Offset = "0xAFC180", VA = "0x10AFCD80")]
		internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Gets an <see cref="T:System.Reflection.AssemblyName" /> for this assembly, setting the codebase as specified by <paramref name="copiedName" />.</summary>
		/// <param name="copiedName">
		///   <see langword="true" /> to set the <see cref="P:System.Reflection.Assembly.CodeBase" /> to the location of the assembly after it was shadow copied; <see langword="false" /> to set <see cref="P:System.Reflection.Assembly.CodeBase" /> to the original location.</param>
		/// <returns>An object that contains the fully parsed display name for this assembly.</returns>
		// Token: 0x06001358 RID: 4952 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001358")]
		[Address(RVA = "0xAFC810", Offset = "0xAFBC10", VA = "0x10AFC810", Slot = "20")]
		public virtual AssemblyName GetName(bool copiedName)
		{
			return null;
		}

		/// <summary>Gets an <see cref="T:System.Reflection.AssemblyName" /> for this assembly.</summary>
		/// <returns>An object that contains the fully parsed display name for this assembly.</returns>
		// Token: 0x06001359 RID: 4953 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001359")]
		[Address(RVA = "0xAFC860", Offset = "0xAFBC60", VA = "0x10AFC860", Slot = "21")]
		public virtual AssemblyName GetName()
		{
			return null;
		}

		/// <summary>Returns the full name of the assembly, also known as the display name.</summary>
		/// <returns>The full name of the assembly, or the class name if the full name of the assembly cannot be determined.</returns>
		// Token: 0x0600135A RID: 4954 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135A")]
		[Address(RVA = "0xAFCFA0", Offset = "0xAFC3A0", VA = "0x10AFCFA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the currently loaded assembly in which the specified type is defined.</summary>
		/// <param name="type">An object representing a type in the assembly that will be returned.</param>
		/// <returns>The assembly in which the specified type is defined.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x0600135B RID: 4955 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135B")]
		[Address(RVA = "0xAFBF70", Offset = "0xAFB370", VA = "0x10AFBF70")]
		public static Assembly GetAssembly(Type type)
		{
			return null;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135C")]
		[Address(RVA = "0xAFCA40", Offset = "0xAFBE40", VA = "0x10AFCA40")]
		internal RuntimeAssembly InternalGetSatelliteAssembly(string name, CultureInfo culture, Version version, bool throwOnFileNotFound, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135D")]
		[Address(RVA = "0xAFCE00", Offset = "0xAFC200", VA = "0x10AFCE00")]
		private static Assembly LoadFrom(string assemblyFile, bool refonly)
		{
			return null;
		}

		/// <summary>Loads an assembly given its file name or path.</summary>
		/// <param name="assemblyFile">The name or path of the file that contains the manifest of the assembly.</param>
		/// <returns>The loaded assembly.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="assemblyFile" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="assemblyFile" /> is not found, or the module you are trying to load does not specify a filename extension.</exception>
		/// <exception cref="T:System.IO.FileLoadException">A file that was found could not be loaded.
		/// -or-
		/// The ability to execute code in remote assemblies is disabled. See &lt;loadFromRemoteSources&gt;.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="assemblyFile" /> is not a valid assembly; for example, a 32-bit assembly in a 64-bit process. See the exception topic for more information.  
		/// -or-  
		/// Version 2.0 or later of the common language runtime is currently loaded and <paramref name="assemblyFile" /> was compiled with a later version.</exception>
		/// <exception cref="T:System.Security.SecurityException">A codebase that does not start with "file://" was specified without the required <see cref="T:System.Net.WebPermission" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="assemblyFile" /> parameter is an empty string ("").</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The assembly name exceeds the system-defined maximum length.</exception>
		// Token: 0x0600135E RID: 4958 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135E")]
		[Address(RVA = "0xAFCDF0", Offset = "0xAFC1F0", VA = "0x10AFCDF0")]
		public static Assembly LoadFrom(string assemblyFile)
		{
			return null;
		}

		/// <summary>Loads an assembly given the long form of its name.</summary>
		/// <param name="assemblyString">The long form of the assembly name.</param>
		/// <returns>The loaded assembly.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="assemblyString" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="assemblyString" /> is a zero-length string.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="assemblyString" /> is not found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">A file that was found could not be loaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="assemblyString" /> is not a valid assembly.  
		/// -or-  
		/// Version 2.0 or later of the common language runtime is currently loaded and <paramref name="assemblyString" /> was compiled with a later version.</exception>
		// Token: 0x0600135F RID: 4959 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600135F")]
		[Address(RVA = "0xAFCF70", Offset = "0xAFC370", VA = "0x10AFCF70")]
		public static Assembly Load(string assemblyString)
		{
			return null;
		}

		/// <summary>Loads an assembly from the application directory or from the global assembly cache using a partial name.</summary>
		/// <param name="partialName">The display name of the assembly.</param>
		/// <returns>The loaded assembly. If <paramref name="partialName" /> is not found, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="partialName" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="assemblyFile" /> is not a valid assembly.  
		/// -or-  
		/// Version 2.0 or later of the common language runtime is currently loaded and <paramref name="partialName" /> was compiled with a later version.</exception>
		// Token: 0x06001360 RID: 4960 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001360")]
		[Address(RVA = "0xAFCF10", Offset = "0xAFC310", VA = "0x10AFCF10")]
		[Obsolete]
		public static Assembly LoadWithPartialName(string partialName)
		{
			return null;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001361")]
		[Address(RVA = "0xAFD080", Offset = "0xAFC480", VA = "0x10AFD080")]
		private static Assembly load_with_partial_name(string name, Evidence e)
		{
			return null;
		}

		/// <summary>Loads an assembly from the application directory or from the global assembly cache using a partial name. The assembly is loaded into the domain of the caller using the supplied evidence.</summary>
		/// <param name="partialName">The display name of the assembly.</param>
		/// <param name="securityEvidence">Evidence for loading the assembly.</param>
		/// <returns>The loaded assembly. If <paramref name="partialName" /> is not found, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.IO.FileLoadException">An assembly or module was loaded twice with two different sets of evidence.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="partialName" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="assemblyFile" /> is not a valid assembly.  
		/// -or-  
		/// Version 2.0 or later of the common language runtime is currently loaded and <paramref name="partialName" /> was compiled with a later version.</exception>
		// Token: 0x06001362 RID: 4962 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001362")]
		[Address(RVA = "0xAFCE20", Offset = "0xAFC220", VA = "0x10AFCE20")]
		[Obsolete]
		public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence)
		{
			return null;
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001363")]
		[Address(RVA = "0xAFCE80", Offset = "0xAFC280", VA = "0x10AFCE80")]
		internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior)
		{
			return null;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001364")]
		[Address(RVA = "0xAFC7C0", Offset = "0xAFBBC0", VA = "0x10AFC7C0", Slot = "22")]
		internal virtual Module[] GetModulesInternal()
		{
			return null;
		}

		/// <summary>Returns the names of all the resources in this assembly.</summary>
		/// <returns>An array that contains the names of all the resources.</returns>
		// Token: 0x06001365 RID: 4965 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001365")]
		[Address(RVA = "0xAFC260", Offset = "0xAFB660", VA = "0x10AFC260", Slot = "23")]
		public virtual string[] GetManifestResourceNames()
		{
			return null;
		}

		/// <summary>Gets the assembly that contains the code that is currently executing.</summary>
		/// <returns>The assembly that contains the code that is currently executing.</returns>
		// Token: 0x06001366 RID: 4966 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001366")]
		[Address(RVA = "0xAFC0E0", Offset = "0xAFB4E0", VA = "0x10AFC0E0")]
		public static Assembly GetExecutingAssembly()
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.Reflection.Assembly" /> of the method that invoked the currently executing method.</summary>
		/// <returns>The <see langword="Assembly" /> object of the method that invoked the currently executing method.</returns>
		// Token: 0x06001367 RID: 4967 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001367")]
		[Address(RVA = "0xAFC010", Offset = "0xAFB410", VA = "0x10AFC010")]
		public static Assembly GetCallingAssembly()
		{
			return null;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0000E850 File Offset: 0x0000CA50
		[Token(Token = "0x6001368")]
		[Address(RVA = "0xAFC150", Offset = "0xAFB550", VA = "0x10AFC150")]
		private bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info)
		{
			return default(bool);
		}

		/// <summary>Returns information about how the given resource has been persisted.</summary>
		/// <param name="resourceName">The case-sensitive name of the resource.</param>
		/// <returns>An object that is populated with information about the resource's topology, or <see langword="null" /> if the resource is not found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="resourceName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="resourceName" /> parameter is an empty string ("").</exception>
		// Token: 0x06001369 RID: 4969 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001369")]
		[Address(RVA = "0xAFC170", Offset = "0xAFB570", VA = "0x10AFC170", Slot = "24")]
		public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName)
		{
			return null;
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value indicating whether this assembly was loaded into the reflection-only context.</summary>
		/// <returns>
		///   <see langword="true" /> if the assembly was loaded into the reflection-only context, rather than the execution context; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0000E868 File Offset: 0x0000CA68
		[Token(Token = "0x170001FA")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual bool ReflectionOnly
		{
			[Token(Token = "0x600136A")]
			[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630", Slot = "25")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600136B RID: 4971 RVA: 0x0000E880 File Offset: 0x0000CA80
		[Token(Token = "0x600136B")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines whether this assembly and the specified object are equal.</summary>
		/// <param name="o">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="o" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600136C RID: 4972 RVA: 0x0000E898 File Offset: 0x0000CA98
		[Token(Token = "0x600136C")]
		[Address(RVA = "0xAFBEE0", Offset = "0xAFB2E0", VA = "0x10AFBEE0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600136D")]
		[Address(RVA = "0xAFBE90", Offset = "0xAFB290", VA = "0x10AFBE90")]
		private static Exception CreateNIE()
		{
			return null;
		}

		/// <summary>Gets a value that indicates whether the current assembly is loaded with full trust.</summary>
		/// <returns>
		///   <see langword="true" /> if the current assembly is loaded with full trust; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
		[Token(Token = "0x170001FB")]
		[MonoTODO]
		public bool IsFullyTrusted
		{
			[Token(Token = "0x600136E")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> object with the specified name in the assembly instance, with the options of ignoring the case, and of throwing an exception if the type is not found.</summary>
		/// <param name="name">The full name of the type.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> to throw an exception if the type is not found; <see langword="false" /> to return <see langword="null" />.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to ignore the case of the type name; otherwise, <see langword="false" />.</param>
		/// <returns>An object that represents the specified class.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is invalid.  
		/// -or-  
		/// The length of <paramref name="name" /> exceeds 1024 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="throwOnError" /> is <see langword="true" />, and the type cannot be found.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="name" /> requires a dependent assembly that could not be found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">
		///   <paramref name="name" /> requires a dependent assembly that was found but could not be loaded.  
		/// -or-  
		/// The current assembly was loaded into the reflection-only context, and <paramref name="name" /> requires a dependent assembly that was not preloaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="name" /> requires a dependent assembly, but the file is not a valid assembly.  
		/// -or-  
		/// <paramref name="name" /> requires a dependent assembly which was compiled for a version of the runtime later than the currently loaded version.</exception>
		// Token: 0x0600136F RID: 4975 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600136F")]
		[Address(RVA = "0xAFC930", Offset = "0xAFBD30", VA = "0x10AFC930", Slot = "26")]
		public virtual Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Gets the specified module in this assembly.</summary>
		/// <param name="name">The name of the module being requested.</param>
		/// <returns>The module being requested, or <see langword="null" /> if the module is not found.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="name" /> parameter is an empty string ("").</exception>
		/// <exception cref="T:System.IO.FileLoadException">A file that was found could not be loaded.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="name" /> was not found.</exception>
		/// <exception cref="T:System.BadImageFormatException">
		///   <paramref name="name" /> is not a valid assembly.</exception>
		// Token: 0x06001370 RID: 4976 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001370")]
		[Address(RVA = "0xAFC780", Offset = "0xAFBB80", VA = "0x10AFC780", Slot = "27")]
		public virtual Module GetModule(string name)
		{
			return null;
		}

		/// <summary>Gets all the modules that are part of this assembly, specifying whether to include resource modules.</summary>
		/// <param name="getResourceModules">
		///   <see langword="true" /> to include resource modules; otherwise, <see langword="false" />.</param>
		/// <returns>An array of modules.</returns>
		// Token: 0x06001371 RID: 4977 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001371")]
		[Address(RVA = "0xAFC7D0", Offset = "0xAFBBD0", VA = "0x10AFC7D0", Slot = "28")]
		public virtual Module[] GetModules(bool getResourceModules)
		{
			return null;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Assembly" /> objects are equal.</summary>
		/// <param name="left">The assembly to compare to <paramref name="right" />.</param>
		/// <param name="right">The assembly to compare to <paramref name="left" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001372 RID: 4978 RVA: 0x0000E8C8 File Offset: 0x0000CAC8
		[Token(Token = "0x6001372")]
		[Address(RVA = "0x696000", Offset = "0x695400", VA = "0x10696000")]
		public static bool operator ==(Assembly left, Assembly right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Assembly" /> objects are not equal.</summary>
		/// <param name="left">The assembly to compare to <paramref name="right" />.</param>
		/// <param name="right">The assembly to compare to <paramref name="left" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001373 RID: 4979 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		[Token(Token = "0x6001373")]
		[Address(RVA = "0x696050", Offset = "0x695450", VA = "0x10696050")]
		public static bool operator !=(Assembly left, Assembly right)
		{
			return default(bool);
		}

		// Token: 0x04000ADA RID: 2778
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ADA")]
		internal IntPtr _mono_assembly;

		// Token: 0x04000ADB RID: 2779
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000ADB")]
		private Assembly.ResolveEventHolder resolve_event_holder;

		// Token: 0x04000ADC RID: 2780
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000ADC")]
		private object _evidence;

		// Token: 0x04000ADD RID: 2781
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000ADD")]
		private object _minimum;

		// Token: 0x04000ADE RID: 2782
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000ADE")]
		private object _optional;

		// Token: 0x04000ADF RID: 2783
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000ADF")]
		private object _refuse;

		// Token: 0x04000AE0 RID: 2784
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AE0")]
		private object _granted;

		// Token: 0x04000AE1 RID: 2785
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000AE1")]
		private object _denied;

		// Token: 0x04000AE2 RID: 2786
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AE2")]
		private bool fromByteArray;

		// Token: 0x04000AE3 RID: 2787
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000AE3")]
		private string assemblyName;

		// Token: 0x02000230 RID: 560
		[Token(Token = "0x2000230")]
		internal class ResolveEventHolder
		{
			// Token: 0x06001374 RID: 4980 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001374")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			public ResolveEventHolder()
			{
			}
		}

		// Token: 0x02000231 RID: 561
		[Token(Token = "0x2000231")]
		internal class UnmanagedMemoryStreamForModule : UnmanagedMemoryStream
		{
			// Token: 0x06001375 RID: 4981 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001375")]
			[Address(RVA = "0xB0BC50", Offset = "0xB0B050", VA = "0x10B0BC50")]
			public unsafe UnmanagedMemoryStreamForModule(byte* pointer, long length, Module module)
			{
			}

			// Token: 0x06001376 RID: 4982 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001376")]
			[Address(RVA = "0xB0BC20", Offset = "0xB0B020", VA = "0x10B0BC20", Slot = "16")]
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x04000AE4 RID: 2788
			[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
			[Token(Token = "0x4000AE4")]
			private Module module;
		}
	}
}
