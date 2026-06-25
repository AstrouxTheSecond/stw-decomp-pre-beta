using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000097 RID: 151
	[Token(Token = "0x2000097")]
	[AttributeUsage(AttributeTargets.Field)]
	public class TooltipAttribute : PropertyAttribute
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0x8B5A60", Offset = "0x8B4E60", VA = "0x108B5A60")]
		public TooltipAttribute(string tooltip)
		{
		}

		// Token: 0x0400034F RID: 847
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400034F")]
		public readonly string tooltip;
	}
}
