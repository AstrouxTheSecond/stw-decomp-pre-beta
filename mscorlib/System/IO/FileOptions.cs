using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Represents advanced options for creating a <see cref="T:System.IO.FileStream" /> object.</summary>
	// Token: 0x020002A1 RID: 673
	[Token(Token = "0x20002A1")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum FileOptions
	{
		/// <summary>Indicates that no additional options should be used when creating a <see cref="T:System.IO.FileStream" /> object.</summary>
		// Token: 0x04000C4B RID: 3147
		[Token(Token = "0x4000C4B")]
		None = 0,
		/// <summary>Indicates that a file is encrypted and can be decrypted only by using the same user account used for encryption.</summary>
		// Token: 0x04000C4C RID: 3148
		[Token(Token = "0x4000C4C")]
		Encrypted = 16384,
		/// <summary>Indicates that a file is automatically deleted when it is no longer in use.</summary>
		// Token: 0x04000C4D RID: 3149
		[Token(Token = "0x4000C4D")]
		DeleteOnClose = 67108864,
		/// <summary>Indicates that the file is to be accessed sequentially from beginning to end. The system can use this as a hint to optimize file caching. If an application moves the file pointer for random access, optimum caching may not occur; however, correct operation is still guaranteed.</summary>
		// Token: 0x04000C4E RID: 3150
		[Token(Token = "0x4000C4E")]
		SequentialScan = 134217728,
		/// <summary>Indicates that the file is accessed randomly. The system can use this as a hint to optimize file caching.</summary>
		// Token: 0x04000C4F RID: 3151
		[Token(Token = "0x4000C4F")]
		RandomAccess = 268435456,
		/// <summary>Indicates that a file can be used for asynchronous reading and writing.</summary>
		// Token: 0x04000C50 RID: 3152
		[Token(Token = "0x4000C50")]
		Asynchronous = 1073741824,
		/// <summary>Indicates that the system should write through any intermediate cache and go directly to disk.</summary>
		// Token: 0x04000C51 RID: 3153
		[Token(Token = "0x4000C51")]
		WriteThrough = -2147483648
	}
}
