using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200009A RID: 154
	[Token(Token = "0x200009A")]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class RangeAttribute : PropertyAttribute
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BA")]
		[Address(RVA = "0xA2B300", Offset = "0xA2A700", VA = "0x10A2B300")]
		public RangeAttribute(float min, float max)
		{
		}

		// Token: 0x04000352 RID: 850
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000352")]
		public readonly float min;

		// Token: 0x04000353 RID: 851
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000353")]
		public readonly float max;
	}
}
