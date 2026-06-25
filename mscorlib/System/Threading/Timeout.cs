using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Contains constants that specify infinite time-out intervals. This class cannot be inherited.</summary>
	// Token: 0x02000336 RID: 822
	[Token(Token = "0x2000336")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Timeout
	{
		// Token: 0x06001CA7 RID: 7335 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001CA7")]
		[Address(RVA = "0x9E4090", Offset = "0x9E3490", VA = "0x109E4090")]
		static Timeout()
		{
		}

		/// <summary>A constant used to specify an infinite waiting period, for methods that accept a <see cref="T:System.TimeSpan" /> parameter.</summary>
		// Token: 0x04000FF4 RID: 4084
		[Token(Token = "0x4000FF4")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public static readonly TimeSpan InfiniteTimeSpan;
	}
}
