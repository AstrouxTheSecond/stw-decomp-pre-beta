using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides information about, and means to manipulate, the current environment and platform. This class cannot be inherited.</summary>
	// Token: 0x02000158 RID: 344
	[Token(Token = "0x2000158")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Environment
	{
		// Token: 0x06000DC9 RID: 3529 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DC9")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		internal static string GetResourceString(string key)
		{
			return null;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DCA")]
		[Address(RVA = "0x3DE4A0", Offset = "0x3DD8A0", VA = "0x103DE4A0")]
		internal static string GetResourceString(string key, params object[] values)
		{
			return null;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DCB")]
		[Address(RVA = "0x3DE3D0", Offset = "0x3DD7D0", VA = "0x103DE3D0")]
		internal static string GetResourceStringEncodingName(int codePage)
		{
			return null;
		}

		/// <summary>Gets a unique identifier for the current managed thread.</summary>
		/// <returns>An integer that represents a unique identifier for this managed thread.</returns>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		[Token(Token = "0x17000143")]
		public static int CurrentManagedThreadId
		{
			[Token(Token = "0x6000DCC")]
			[Address(RVA = "0x3DECF0", Offset = "0x3DE0F0", VA = "0x103DECF0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value that indicates whether the current application domain is being unloaded or the common language runtime (CLR) is shutting down.</summary>
		/// <returns>
		///   <see langword="true" /> if the current application domain is being unloaded or the CLR is shutting down; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		[Token(Token = "0x17000144")]
		public static bool HasShutdownStarted
		{
			[Token(Token = "0x6000DCD")]
			[Address(RVA = "0x3DED10", Offset = "0x3DE110", VA = "0x103DED10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the NetBIOS name of this local computer.</summary>
		/// <returns>A string containing the name of this computer.</returns>
		/// <exception cref="T:System.InvalidOperationException">The name of this computer cannot be obtained.</exception>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000145")]
		public static string MachineName
		{
			[Token(Token = "0x6000DCE")]
			[Address(RVA = "0x3DED50", Offset = "0x3DE150", VA = "0x103DED50")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x3DE3A0", Offset = "0x3DD7A0", VA = "0x103DE3A0")]
		private static string GetNewLine()
		{
			return null;
		}

		/// <summary>Gets the newline string defined for this environment.</summary>
		/// <returns>A string containing "\r\n" for non-Unix platforms, or a string containing "\n" for Unix platforms.</returns>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000146")]
		public static string NewLine
		{
			[Token(Token = "0x6000DD0")]
			[Address(RVA = "0x3DED60", Offset = "0x3DE160", VA = "0x103DED60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		[Token(Token = "0x17000147")]
		internal static PlatformID Platform
		{
			[Token(Token = "0x6000DD1")]
			[Address(RVA = "0x3DEE40", Offset = "0x3DE240", VA = "0x103DEE40")]
			[CompilerGenerated]
			get
			{
				return PlatformID.Win32S;
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x3DE3B0", Offset = "0x3DD7B0", VA = "0x103DE3B0")]
		internal static string GetOSVersionString()
		{
			return null;
		}

		/// <summary>Gets an <see cref="T:System.OperatingSystem" /> object that contains the current platform identifier and version number.</summary>
		/// <returns>An object that contains the platform identifier and version number.</returns>
		/// <exception cref="T:System.InvalidOperationException">This property was unable to obtain the system version.  
		///  -or-  
		///  The obtained platform identifier is not a member of <see cref="T:System.PlatformID" /></exception>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000148")]
		public static OperatingSystem OSVersion
		{
			[Token(Token = "0x6000DD3")]
			[Address(RVA = "0x3DEDB0", Offset = "0x3DE1B0", VA = "0x103DEDB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DD4")]
		[Address(RVA = "0x3DDCA0", Offset = "0x3DD0A0", VA = "0x103DDCA0")]
		internal static Version CreateVersionFromString(string info)
		{
			return null;
		}

		/// <summary>Gets current stack trace information.</summary>
		/// <returns>A string containing stack trace information. This value can be <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000149")]
		public static string StackTrace
		{
			[Token(Token = "0x6000DD5")]
			[Address(RVA = "0x3DEE60", Offset = "0x3DE260", VA = "0x103DEE60")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of milliseconds elapsed since the system started.</summary>
		/// <returns>A 32-bit signed integer containing the amount of time in milliseconds that has passed since the last time the computer was started.</returns>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		[Token(Token = "0x1700014A")]
		public static int TickCount
		{
			[Token(Token = "0x6000DD6")]
			[Address(RVA = "0x3DEEC0", Offset = "0x3DE2C0", VA = "0x103DEEC0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the network domain name associated with the current user.</summary>
		/// <returns>The network domain name associated with the current user.</returns>
		/// <exception cref="T:System.PlatformNotSupportedException">The operating system does not support retrieving the network domain name.</exception>
		/// <exception cref="T:System.InvalidOperationException">The network domain name cannot be retrieved.</exception>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700014B")]
		public static string UserDomainName
		{
			[Token(Token = "0x6000DD7")]
			[Address(RVA = "0x3DED50", Offset = "0x3DE150", VA = "0x103DED50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the user name of the person who is currently logged on to the operating system.</summary>
		/// <returns>The user name of the person who is logged on to the operating system.</returns>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700014C")]
		public static string UserName
		{
			[Token(Token = "0x6000DD8")]
			[Address(RVA = "0x3DEED0", Offset = "0x3DE2D0", VA = "0x103DEED0")]
			get
			{
				return null;
			}
		}

		/// <summary>Terminates this process and returns an exit code to the operating system.</summary>
		/// <param name="exitCode">The exit code to return to the operating system. Use 0 (zero) to indicate that the process completed successfully.</param>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have sufficient security permission to perform this function.</exception>
		// Token: 0x06000DD9 RID: 3545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD9")]
		[Address(RVA = "0x3DDE60", Offset = "0x3DD260", VA = "0x103DDE60")]
		public static void Exit(int exitCode)
		{
		}

		/// <summary>Replaces the name of each environment variable embedded in the specified string with the string equivalent of the value of the variable, then returns the resulting string.</summary>
		/// <param name="name">A string containing the names of zero or more environment variables. Each environment variable is quoted with the percent sign character (%).</param>
		/// <returns>A string with each environment variable replaced by its value.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000DDA RID: 3546 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDA")]
		[Address(RVA = "0x3DDE70", Offset = "0x3DD270", VA = "0x103DDE70")]
		public static string ExpandEnvironmentVariables(string name)
		{
			return null;
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDB")]
		[Address(RVA = "0x3DEFD0", Offset = "0x3DE3D0", VA = "0x103DEFD0")]
		internal static string internalGetEnvironmentVariable_native(IntPtr variable)
		{
			return null;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0x3DEEE0", Offset = "0x3DE2E0", VA = "0x103DEEE0")]
		internal static string internalGetEnvironmentVariable(string variable)
		{
			return null;
		}

		/// <summary>Retrieves the value of an environment variable from the current process.</summary>
		/// <param name="variable">The name of the environment variable.</param>
		/// <returns>The value of the environment variable specified by <paramref name="variable" />, or <see langword="null" /> if the environment variable is not found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="variable" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission to perform this operation.</exception>
		// Token: 0x06000DDD RID: 3549 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x3DE230", Offset = "0x3DD630", VA = "0x103DE230")]
		public static string GetEnvironmentVariable(string variable)
		{
			return null;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0x3DE240", Offset = "0x3DD640", VA = "0x103DE240")]
		private static Hashtable GetEnvironmentVariablesNoCase()
		{
			return null;
		}

		/// <summary>Gets the path to the system special folder that is identified by the specified enumeration.</summary>
		/// <param name="folder">One of enumeration values that identifies a system special folder.</param>
		/// <returns>The path to the specified system special folder, if that folder physically exists on your computer; otherwise, an empty string ("").  
		///  A folder will not physically exist if the operating system did not create it, the existing folder was deleted, or the folder is a virtual directory, such as My Computer, which does not correspond to a physical path.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="folder" /> is not a member of <see cref="T:System.Environment.SpecialFolder" />.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">The current platform is not supported.</exception>
		// Token: 0x06000DDF RID: 3551 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0x3DE310", Offset = "0x3DD710", VA = "0x103DE310")]
		public static string GetFolderPath(Environment.SpecialFolder folder)
		{
			return null;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0x3DE570", Offset = "0x3DD970", VA = "0x103DE570")]
		private static string GetWindowsFolderPath(int folder)
		{
			return null;
		}

		/// <summary>Gets the path to the system special folder that is identified by the specified enumeration, and uses a specified option for accessing special folders.</summary>
		/// <param name="folder">One of the enumeration values that identifies a system special folder.</param>
		/// <param name="option">One of the enumeration values taht specifies options to use for accessing a special folder.</param>
		/// <returns>The path to the specified system special folder, if that folder physically exists on your computer; otherwise, an empty string ("").  
		///  A folder will not physically exist if the operating system did not create it, the existing folder was deleted, or the folder is a virtual directory, such as My Computer, which does not correspond to a physical path.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="folder" /> is not a member of <see cref="T:System.Environment.SpecialFolder" />.
		/// -or-
		/// <paramref name="options" /> is not a member of <see cref="T:System.Environment.SpecialFolderOption" />.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">The current platform is not supported.</exception>
		// Token: 0x06000DE1 RID: 3553 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0x3DE350", Offset = "0x3DD750", VA = "0x103DE350")]
		public static string GetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			return null;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0x3DE580", Offset = "0x3DD980", VA = "0x103DE580")]
		private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback)
		{
			return null;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DE3")]
		[Address(RVA = "0x3DE8D0", Offset = "0x3DDCD0", VA = "0x103DE8D0")]
		internal static string UnixGetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			return null;
		}

		/// <summary>Immediately terminates a process after writing a message to the Windows Application event log, and then includes the message in error reporting to Microsoft.</summary>
		/// <param name="message">A message that explains why the process was terminated, or <see langword="null" /> if no explanation is provided.</param>
		// Token: 0x06000DE4 RID: 3556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE4")]
		[Address(RVA = "0x3DE180", Offset = "0x3DD580", VA = "0x103DE180")]
		public static void FailFast(string message)
		{
		}

		/// <summary>Immediately terminates a process after writing a message to the Windows Application event log, and then includes the message and exception information in error reporting to Microsoft.</summary>
		/// <param name="message">A message that explains why the process was terminated, or <see langword="null" /> if no explanation is provided.</param>
		/// <param name="exception">An exception that represents the error that caused the termination. This is typically the exception in a <see langword="catch" /> block.</param>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE5")]
		[Address(RVA = "0x3DE1D0", Offset = "0x3DD5D0", VA = "0x103DE1D0")]
		public static void FailFast(string message, Exception exception)
		{
		}

		/// <summary>Determines whether the current process is a 64-bit process.</summary>
		/// <returns>
		///   <see langword="true" /> if the process is 64-bit; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0000BD00 File Offset: 0x00009F00
		[Token(Token = "0x1700014D")]
		public static bool Is64BitProcess
		{
			[Token(Token = "0x6000DE6")]
			[Address(RVA = "0x3DED20", Offset = "0x3DE120", VA = "0x103DED20")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the number of processors on the current machine.</summary>
		/// <returns>The 32-bit signed integer that specifies the number of processors on the current machine. There is no default. If the current machine contains multiple processor groups, this property returns the number of logical processors that are available for use by the common language runtime (CLR).</returns>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0000BD18 File Offset: 0x00009F18
		[Token(Token = "0x1700014E")]
		public static int ProcessorCount
		{
			[Token(Token = "0x6000DE7")]
			[Address(RVA = "0x3DEE50", Offset = "0x3DE250", VA = "0x103DEE50")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0000BD30 File Offset: 0x00009F30
		[Token(Token = "0x1700014F")]
		internal static bool IsRunningOnWindows
		{
			[Token(Token = "0x6000DE8")]
			[Address(RVA = "0x3DED40", Offset = "0x3DE140", VA = "0x103DED40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0x3DE220", Offset = "0x3DD620", VA = "0x103DE220")]
		private static string[] GetEnvironmentVariableNames()
		{
			return null;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0x3DE390", Offset = "0x3DD790", VA = "0x103DE390")]
		internal static string GetMachineConfigPath()
		{
			return null;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DEB")]
		[Address(RVA = "0x3DEFE0", Offset = "0x3DE3E0", VA = "0x103DEFE0")]
		internal static string internalGetHome()
		{
			return null;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0000BD48 File Offset: 0x00009F48
		[Token(Token = "0x6000DEC")]
		[Address(RVA = "0x3DE3C0", Offset = "0x3DD7C0", VA = "0x103DE3C0")]
		internal static int GetPageSize()
		{
			return 0;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DED")]
		[Address(RVA = "0x3DE500", Offset = "0x3DD900", VA = "0x103DE500")]
		internal static string GetStackTrace(Exception e, bool needFileInfo)
		{
			return null;
		}

		// Token: 0x0400058B RID: 1419
		[Token(Token = "0x400058B")]
		private const int mono_corlib_version = 1051100001;

		// Token: 0x0400058C RID: 1420
		[Token(Token = "0x400058C")]
		private static string nl;

		// Token: 0x0400058D RID: 1421
		[Token(Token = "0x400058D")]
		private static OperatingSystem os;

		/// <summary>Specifies enumerated constants used to retrieve directory paths to system special folders.</summary>
		// Token: 0x02000159 RID: 345
		[Token(Token = "0x2000159")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public enum SpecialFolder
		{
			/// <summary>The My Documents folder.</summary>
			// Token: 0x0400058F RID: 1423
			[Token(Token = "0x400058F")]
			MyDocuments = 5,
			/// <summary>The logical Desktop rather than the physical file system location.</summary>
			// Token: 0x04000590 RID: 1424
			[Token(Token = "0x4000590")]
			Desktop = 0,
			/// <summary>The My Computer folder.</summary>
			// Token: 0x04000591 RID: 1425
			[Token(Token = "0x4000591")]
			MyComputer = 17,
			/// <summary>The directory that contains the user's program groups.</summary>
			// Token: 0x04000592 RID: 1426
			[Token(Token = "0x4000592")]
			Programs = 2,
			/// <summary>The directory that serves as a common repository for documents.</summary>
			// Token: 0x04000593 RID: 1427
			[Token(Token = "0x4000593")]
			Personal = 5,
			/// <summary>The directory that serves as a common repository for the user's favorite items.</summary>
			// Token: 0x04000594 RID: 1428
			[Token(Token = "0x4000594")]
			Favorites,
			/// <summary>The directory that corresponds to the user's Startup program group.</summary>
			// Token: 0x04000595 RID: 1429
			[Token(Token = "0x4000595")]
			Startup,
			/// <summary>The directory that contains the user's most recently used documents.</summary>
			// Token: 0x04000596 RID: 1430
			[Token(Token = "0x4000596")]
			Recent,
			/// <summary>The directory that contains the Send To menu items.</summary>
			// Token: 0x04000597 RID: 1431
			[Token(Token = "0x4000597")]
			SendTo,
			/// <summary>The directory that contains the Start menu items.</summary>
			// Token: 0x04000598 RID: 1432
			[Token(Token = "0x4000598")]
			StartMenu = 11,
			/// <summary>The My Music folder.</summary>
			// Token: 0x04000599 RID: 1433
			[Token(Token = "0x4000599")]
			MyMusic = 13,
			/// <summary>The directory used to physically store file objects on the desktop.</summary>
			// Token: 0x0400059A RID: 1434
			[Token(Token = "0x400059A")]
			DesktopDirectory = 16,
			/// <summary>The directory that serves as a common repository for document templates.</summary>
			// Token: 0x0400059B RID: 1435
			[Token(Token = "0x400059B")]
			Templates = 21,
			/// <summary>The directory that serves as a common repository for application-specific data for the current roaming user.</summary>
			// Token: 0x0400059C RID: 1436
			[Token(Token = "0x400059C")]
			ApplicationData = 26,
			/// <summary>The directory that serves as a common repository for application-specific data that is used by the current, non-roaming user.</summary>
			// Token: 0x0400059D RID: 1437
			[Token(Token = "0x400059D")]
			LocalApplicationData = 28,
			/// <summary>The directory that serves as a common repository for temporary Internet files.</summary>
			// Token: 0x0400059E RID: 1438
			[Token(Token = "0x400059E")]
			InternetCache = 32,
			/// <summary>The directory that serves as a common repository for Internet cookies.</summary>
			// Token: 0x0400059F RID: 1439
			[Token(Token = "0x400059F")]
			Cookies,
			/// <summary>The directory that serves as a common repository for Internet history items.</summary>
			// Token: 0x040005A0 RID: 1440
			[Token(Token = "0x40005A0")]
			History,
			/// <summary>The directory that serves as a common repository for application-specific data that is used by all users.</summary>
			// Token: 0x040005A1 RID: 1441
			[Token(Token = "0x40005A1")]
			CommonApplicationData,
			/// <summary>The System directory.</summary>
			// Token: 0x040005A2 RID: 1442
			[Token(Token = "0x40005A2")]
			System = 37,
			/// <summary>The program files directory.  
			///  On a non-x86 system, passing <see cref="F:System.Environment.SpecialFolder.ProgramFiles" /> to the <see cref="M:System.Environment.GetFolderPath(System.Environment.SpecialFolder)" /> method returns the path for non-x86 programs. To get the x86 program files directory on a non-x86 system, use the <see cref="F:System.Environment.SpecialFolder.ProgramFilesX86" /> member.</summary>
			// Token: 0x040005A3 RID: 1443
			[Token(Token = "0x40005A3")]
			ProgramFiles,
			/// <summary>The My Pictures folder.</summary>
			// Token: 0x040005A4 RID: 1444
			[Token(Token = "0x40005A4")]
			MyPictures,
			/// <summary>The directory for components that are shared across applications.  
			///  To get the x86 common program files directory on a non-x86 system, use the <see cref="F:System.Environment.SpecialFolder.ProgramFilesX86" /> member.</summary>
			// Token: 0x040005A5 RID: 1445
			[Token(Token = "0x40005A5")]
			CommonProgramFiles = 43,
			/// <summary>The file system directory that serves as a repository for videos that belong to a user.  Added in the .NET Framework 4.</summary>
			// Token: 0x040005A6 RID: 1446
			[Token(Token = "0x40005A6")]
			MyVideos = 14,
			/// <summary>A file system directory that contains the link objects that may exist in the My Network Places virtual folder. Added in the .NET Framework 4.</summary>
			// Token: 0x040005A7 RID: 1447
			[Token(Token = "0x40005A7")]
			NetworkShortcuts = 19,
			/// <summary>A virtual folder that contains fonts. Added in the .NET Framework 4.</summary>
			// Token: 0x040005A8 RID: 1448
			[Token(Token = "0x40005A8")]
			Fonts,
			/// <summary>The file system directory that contains the programs and folders that appear on the Start menu for all users. This special folder is valid only for Windows NT systems. Added in the .NET Framework 4.</summary>
			// Token: 0x040005A9 RID: 1449
			[Token(Token = "0x40005A9")]
			CommonStartMenu = 22,
			/// <summary>A folder for components that are shared across applications. This special folder is valid only for Windows NT, Windows 2000, and Windows XP systems. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AA RID: 1450
			[Token(Token = "0x40005AA")]
			CommonPrograms,
			/// <summary>The file system directory that contains the programs that appear in the Startup folder for all users. This special folder is valid only for Windows NT systems. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AB RID: 1451
			[Token(Token = "0x40005AB")]
			CommonStartup,
			/// <summary>The file system directory that contains files and folders that appear on the desktop for all users. This special folder is valid only for Windows NT systems. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AC RID: 1452
			[Token(Token = "0x40005AC")]
			CommonDesktopDirectory,
			/// <summary>The file system directory that contains the link objects that can exist in the Printers virtual folder. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AD RID: 1453
			[Token(Token = "0x40005AD")]
			PrinterShortcuts = 27,
			/// <summary>The Windows directory or SYSROOT. This corresponds to the %windir% or %SYSTEMROOT% environment variables. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AE RID: 1454
			[Token(Token = "0x40005AE")]
			Windows = 36,
			/// <summary>The user's profile folder. Applications should not create files or folders at this level; they should put their data under the locations referred to by <see cref="F:System.Environment.SpecialFolder.ApplicationData" />. Added in the .NET Framework 4.</summary>
			// Token: 0x040005AF RID: 1455
			[Token(Token = "0x40005AF")]
			UserProfile = 40,
			/// <summary>The Windows System folder. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B0 RID: 1456
			[Token(Token = "0x40005B0")]
			SystemX86,
			/// <summary>The x86 Program Files folder. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B1 RID: 1457
			[Token(Token = "0x40005B1")]
			ProgramFilesX86,
			/// <summary>The Program Files folder. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B2 RID: 1458
			[Token(Token = "0x40005B2")]
			CommonProgramFilesX86 = 44,
			/// <summary>The file system directory that contains the templates that are available to all users. This special folder is valid only for Windows NT systems.  Added in the .NET Framework 4.</summary>
			// Token: 0x040005B3 RID: 1459
			[Token(Token = "0x40005B3")]
			CommonTemplates,
			/// <summary>The file system directory that contains documents that are common to all users. This special folder is valid for Windows NT systems, Windows 95, and Windows 98 systems with Shfolder.dll installed. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B4 RID: 1460
			[Token(Token = "0x40005B4")]
			CommonDocuments,
			/// <summary>The file system directory that contains administrative tools for all users of the computer. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B5 RID: 1461
			[Token(Token = "0x40005B5")]
			CommonAdminTools,
			/// <summary>The file system directory that is used to store administrative tools for an individual user. The Microsoft Management Console (MMC) will save customized consoles to this directory, and it will roam with the user. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B6 RID: 1462
			[Token(Token = "0x40005B6")]
			AdminTools,
			/// <summary>The file system directory that serves as a repository for music files common to all users. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B7 RID: 1463
			[Token(Token = "0x40005B7")]
			CommonMusic = 53,
			/// <summary>The file system directory that serves as a repository for image files common to all users. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B8 RID: 1464
			[Token(Token = "0x40005B8")]
			CommonPictures,
			/// <summary>The file system directory that serves as a repository for video files common to all users. Added in the .NET Framework 4.</summary>
			// Token: 0x040005B9 RID: 1465
			[Token(Token = "0x40005B9")]
			CommonVideos,
			/// <summary>The file system directory that contains resource data. Added in the .NET Framework 4.</summary>
			// Token: 0x040005BA RID: 1466
			[Token(Token = "0x40005BA")]
			Resources,
			/// <summary>The file system directory that contains localized resource data. Added in the .NET Framework 4.</summary>
			// Token: 0x040005BB RID: 1467
			[Token(Token = "0x40005BB")]
			LocalizedResources,
			/// <summary>This value is recognized in Windows Vista for backward compatibility, but the special folder itself is no longer used. Added in the .NET Framework 4.</summary>
			// Token: 0x040005BC RID: 1468
			[Token(Token = "0x40005BC")]
			CommonOemLinks,
			/// <summary>The file system directory that acts as a staging area for files waiting to be written to a CD. Added in the .NET Framework 4.</summary>
			// Token: 0x040005BD RID: 1469
			[Token(Token = "0x40005BD")]
			CDBurning
		}

		/// <summary>Specifies options to use for getting the path to a special folder.</summary>
		// Token: 0x0200015A RID: 346
		[Token(Token = "0x200015A")]
		public enum SpecialFolderOption
		{
			/// <summary>The path to the folder is verified. If the folder exists, the path is returned. If the folder does not exist, an empty string is returned. This is the default behavior.</summary>
			// Token: 0x040005BF RID: 1471
			[Token(Token = "0x40005BF")]
			None,
			/// <summary>The path to the folder is returned without verifying whether the path exists. If the folder is located on a network, specifying this option can reduce lag time.</summary>
			// Token: 0x040005C0 RID: 1472
			[Token(Token = "0x40005C0")]
			DoNotVerify = 16384,
			/// <summary>The path to the folder is created if it does not already exist.</summary>
			// Token: 0x040005C1 RID: 1473
			[Token(Token = "0x40005C1")]
			Create = 32768
		}
	}
}
