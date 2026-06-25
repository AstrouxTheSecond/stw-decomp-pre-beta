using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates that an enumeration can be treated as a bit field; that is, a set of flags.</summary>
	// Token: 0x020000E3 RID: 227
	[Token(Token = "0x20000E3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x46070", Offset = "0x45470")]
	[AttributeUsage(AttributeTargets.Enum)]
	[Serializable]
	public class FlagsAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.FlagsAttribute" /> class.</summary>
		// Token: 0x0600082A RID: 2090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600082A")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public FlagsAttribute()
		{
		}
	}
}
