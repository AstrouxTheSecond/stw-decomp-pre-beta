using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates that the value of a static field is unique for a particular context.</summary>
	// Token: 0x020000C7 RID: 199
	[Token(Token = "0x20000C7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24AB0", Offset = "0x23EB0")]
	[AttributeUsage(AttributeTargets.Field)]
	[Serializable]
	public class ContextStaticAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ContextStaticAttribute" /> class.</summary>
		// Token: 0x060005A5 RID: 1445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ContextStaticAttribute()
		{
		}
	}
}
