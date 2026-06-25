using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a time zone.</summary>
	// Token: 0x02000195 RID: 405
	[Token(Token = "0x2000195")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class TimeZone
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.TimeZone" /> class.</summary>
		// Token: 0x06000F81 RID: 3969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F81")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected TimeZone()
		{
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000F82")]
		[Address(RVA = "0x9E3F80", Offset = "0x9E3380", VA = "0x109E3F80")]
		static TimeZone()
		{
		}

		// Token: 0x04000846 RID: 2118
		[Token(Token = "0x4000846")]
		[NonSerialized]
		private static object tz_lock;
	}
}
