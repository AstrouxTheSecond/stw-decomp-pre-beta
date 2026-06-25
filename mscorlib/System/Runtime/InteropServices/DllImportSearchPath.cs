using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Specifies the paths that are used to search for DLLs that provide functions for platform invokes.</summary>
	// Token: 0x02000523 RID: 1315
	[Token(Token = "0x2000523")]
	[Flags]
	public enum DllImportSearchPath
	{
		/// <summary>Search for the dependencies of a DLL in the folder where the DLL is located before searching other folders.</summary>
		// Token: 0x04001700 RID: 5888
		[Token(Token = "0x4001700")]
		UseDllDirectoryForDependencies = 256,
		/// <summary>Include the application directory in the DLL search path.</summary>
		// Token: 0x04001701 RID: 5889
		[Token(Token = "0x4001701")]
		ApplicationDirectory = 512,
		/// <summary>Include any path that was explicitly added to the process-wide search path by using the Win32 AddDllDirectory function.</summary>
		// Token: 0x04001702 RID: 5890
		[Token(Token = "0x4001702")]
		UserDirectories = 1024,
		/// <summary>Include the <see langword="%WinDir%\System32" /> directory in the DLL search path.</summary>
		// Token: 0x04001703 RID: 5891
		[Token(Token = "0x4001703")]
		System32 = 2048,
		/// <summary>Include the application directory, the <see langword="%WinDir%\System32" /> directory, and user directories in the DLL search path.</summary>
		// Token: 0x04001704 RID: 5892
		[Token(Token = "0x4001704")]
		SafeDirectories = 4096,
		/// <summary>When searching for assembly dependencies, include the directory that contains the assembly itself, and search that directory first. This value is used by the .NET Framework, before the paths are passed to the Win32 LoadLibraryEx function.</summary>
		// Token: 0x04001705 RID: 5893
		[Token(Token = "0x4001705")]
		AssemblyDirectory = 2,
		/// <summary>Search the application directory, and then call the Win32 LoadLibraryEx function with the LOAD_WITH_ALTERED_SEARCH_PATH flag. This value is ignored if any other value is specified. Operating systems that do not support the <see cref="T:System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute" /> attribute use this value, and ignore other values.</summary>
		// Token: 0x04001706 RID: 5894
		[Token(Token = "0x4001706")]
		LegacyBehavior = 0
	}
}
