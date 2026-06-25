using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates that the value of a static field is unique for each thread.</summary>
	// Token: 0x02000138 RID: 312
	[Token(Token = "0x2000138")]
	[AttributeUsage(AttributeTargets.Field)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29530", Offset = "0x28930")]
	[Serializable]
	public class ThreadStaticAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ThreadStaticAttribute" /> class.</summary>
		// Token: 0x06000BCF RID: 3023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ThreadStaticAttribute()
		{
		}
	}
}
