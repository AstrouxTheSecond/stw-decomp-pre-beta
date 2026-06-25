using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200009C RID: 156
	[Token(Token = "0x200009C")]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class ColorUsageAttribute : PropertyAttribute
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BC")]
		[Address(RVA = "0xA8ED70", Offset = "0xA8E170", VA = "0x10A8ED70")]
		public ColorUsageAttribute(bool showAlpha)
		{
		}

		// Token: 0x04000356 RID: 854
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000356")]
		public readonly bool showAlpha;

		// Token: 0x04000357 RID: 855
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000357")]
		public readonly bool hdr;

		// Token: 0x04000358 RID: 856
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000358")]
		[Obsolete]
		public readonly float minBrightness;

		// Token: 0x04000359 RID: 857
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000359")]
		[Obsolete]
		public readonly float maxBrightness;

		// Token: 0x0400035A RID: 858
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400035A")]
		[Obsolete]
		public readonly float minExposureValue;

		// Token: 0x0400035B RID: 859
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400035B")]
		[Obsolete]
		public readonly float maxExposureValue;
	}
}
