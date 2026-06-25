using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the day of the week.</summary>
	// Token: 0x020000CD RID: 205
	[Token(Token = "0x20000CD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum DayOfWeek
	{
		/// <summary>Indicates Sunday.</summary>
		// Token: 0x0400030B RID: 779
		[Token(Token = "0x400030B")]
		Sunday,
		/// <summary>Indicates Monday.</summary>
		// Token: 0x0400030C RID: 780
		[Token(Token = "0x400030C")]
		Monday,
		/// <summary>Indicates Tuesday.</summary>
		// Token: 0x0400030D RID: 781
		[Token(Token = "0x400030D")]
		Tuesday,
		/// <summary>Indicates Wednesday.</summary>
		// Token: 0x0400030E RID: 782
		[Token(Token = "0x400030E")]
		Wednesday,
		/// <summary>Indicates Thursday.</summary>
		// Token: 0x0400030F RID: 783
		[Token(Token = "0x400030F")]
		Thursday,
		/// <summary>Indicates Friday.</summary>
		// Token: 0x04000310 RID: 784
		[Token(Token = "0x4000310")]
		Friday,
		/// <summary>Indicates Saturday.</summary>
		// Token: 0x04000311 RID: 785
		[Token(Token = "0x4000311")]
		Saturday
	}
}
