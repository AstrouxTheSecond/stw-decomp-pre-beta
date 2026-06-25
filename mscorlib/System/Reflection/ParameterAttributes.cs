using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Defines the attributes that can be associated with a parameter. These are defined in CorHdr.h.</summary>
	// Token: 0x02000224 RID: 548
	[Token(Token = "0x2000224")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum ParameterAttributes
	{
		/// <summary>Specifies that there is no parameter attribute.</summary>
		// Token: 0x04000AA0 RID: 2720
		[Token(Token = "0x4000AA0")]
		None = 0,
		/// <summary>Specifies that the parameter is an input parameter.</summary>
		// Token: 0x04000AA1 RID: 2721
		[Token(Token = "0x4000AA1")]
		In = 1,
		/// <summary>Specifies that the parameter is an output parameter.</summary>
		// Token: 0x04000AA2 RID: 2722
		[Token(Token = "0x4000AA2")]
		Out = 2,
		/// <summary>Specifies that the parameter is a locale identifier (lcid).</summary>
		// Token: 0x04000AA3 RID: 2723
		[Token(Token = "0x4000AA3")]
		Lcid = 4,
		/// <summary>Specifies that the parameter is a return value.</summary>
		// Token: 0x04000AA4 RID: 2724
		[Token(Token = "0x4000AA4")]
		Retval = 8,
		/// <summary>Specifies that the parameter is optional.</summary>
		// Token: 0x04000AA5 RID: 2725
		[Token(Token = "0x4000AA5")]
		Optional = 16,
		/// <summary>Specifies that the parameter is reserved.</summary>
		// Token: 0x04000AA6 RID: 2726
		[Token(Token = "0x4000AA6")]
		ReservedMask = 61440,
		/// <summary>Specifies that the parameter has a default value.</summary>
		// Token: 0x04000AA7 RID: 2727
		[Token(Token = "0x4000AA7")]
		HasDefault = 4096,
		/// <summary>Specifies that the parameter has field marshaling information.</summary>
		// Token: 0x04000AA8 RID: 2728
		[Token(Token = "0x4000AA8")]
		HasFieldMarshal = 8192,
		/// <summary>Reserved.</summary>
		// Token: 0x04000AA9 RID: 2729
		[Token(Token = "0x4000AA9")]
		Reserved3 = 16384,
		/// <summary>Reserved.</summary>
		// Token: 0x04000AAA RID: 2730
		[Token(Token = "0x4000AAA")]
		Reserved4 = 32768
	}
}
