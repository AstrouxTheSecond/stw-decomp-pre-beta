using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Defines constants for read, write, or read/write access to a file.</summary>
	// Token: 0x0200029E RID: 670
	[Token(Token = "0x200029E")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum FileAccess
	{
		/// <summary>Read access to the file. Data can be read from the file. Combine with <see langword="Write" /> for read/write access.</summary>
		// Token: 0x04000C2F RID: 3119
		[Token(Token = "0x4000C2F")]
		Read = 1,
		/// <summary>Write access to the file. Data can be written to the file. Combine with <see langword="Read" /> for read/write access.</summary>
		// Token: 0x04000C30 RID: 3120
		[Token(Token = "0x4000C30")]
		Write = 2,
		/// <summary>Read and write access to the file. Data can be written to and read from the file.</summary>
		// Token: 0x04000C31 RID: 3121
		[Token(Token = "0x4000C31")]
		ReadWrite = 3
	}
}
