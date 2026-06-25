using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates that a class can be serialized. This class cannot be inherited.</summary>
	// Token: 0x0200012D RID: 301
	[Token(Token = "0x200012D")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4A990", Offset = "0x49D90")]
	public sealed class SerializableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.SerializableAttribute" /> class.</summary>
		// Token: 0x06000AD6 RID: 2774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD6")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SerializableAttribute()
		{
		}
	}
}
