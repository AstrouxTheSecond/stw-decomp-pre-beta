using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Identifies the operating system, or platform, supported by an assembly.</summary>
	// Token: 0x02000185 RID: 389
	[Token(Token = "0x2000185")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum PlatformID
	{
		/// <summary>The operating system is Win32s. This value is no longer in use.</summary>
		// Token: 0x0400064B RID: 1611
		[Token(Token = "0x400064B")]
		Win32S,
		/// <summary>The operating system is Windows 95 or Windows 98. This value is no longer in use.</summary>
		// Token: 0x0400064C RID: 1612
		[Token(Token = "0x400064C")]
		Win32Windows,
		/// <summary>The operating system is Windows NT or later.</summary>
		// Token: 0x0400064D RID: 1613
		[Token(Token = "0x400064D")]
		Win32NT,
		/// <summary>The operating system is Windows CE. This value is no longer in use.</summary>
		// Token: 0x0400064E RID: 1614
		[Token(Token = "0x400064E")]
		WinCE,
		/// <summary>The operating system is Unix.</summary>
		// Token: 0x0400064F RID: 1615
		[Token(Token = "0x400064F")]
		Unix,
		/// <summary>The development platform is Xbox 360. This value is no longer in use.</summary>
		// Token: 0x04000650 RID: 1616
		[Token(Token = "0x4000650")]
		Xbox,
		/// <summary>The operating system is Macintosh. This value was returned by Silverlight. On .NET Core, its replacement is Unix.</summary>
		// Token: 0x04000651 RID: 1617
		[Token(Token = "0x4000651")]
		MacOSX
	}
}
