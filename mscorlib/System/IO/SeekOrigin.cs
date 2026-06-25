using System;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Specifies the position in a stream to use for seeking.</summary>
	// Token: 0x020002AD RID: 685
	[Token(Token = "0x20002AD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum SeekOrigin
	{
		/// <summary>Specifies the beginning of a stream.</summary>
		// Token: 0x04000CA9 RID: 3241
		[Token(Token = "0x4000CA9")]
		Begin,
		/// <summary>Specifies the current position within a stream.</summary>
		// Token: 0x04000CAA RID: 3242
		[Token(Token = "0x4000CAA")]
		Current,
		/// <summary>Specifies the end of a stream.</summary>
		// Token: 0x04000CAB RID: 3243
		[Token(Token = "0x4000CAB")]
		End
	}
}
