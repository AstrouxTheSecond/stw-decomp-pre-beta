using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000250 RID: 592
	[Token(Token = "0x2000250")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xD400", Offset = "0xC800")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xD400", Offset = "0xC800")]
	[ComDefaultInterface(typeof(_ParameterInfo))]
	[Serializable]
	[StructLayout(0)]
	internal class MonoParameterInfo : RuntimeParameterInfo
	{
		// Token: 0x060014A3 RID: 5283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A3")]
		[Address(RVA = "0xB05BE0", Offset = "0xB04FE0", VA = "0x10B05BE0")]
		internal MonoParameterInfo(ParameterInfo pinfo, MemberInfo member)
		{
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000244")]
		public override object DefaultValue
		{
			[Token(Token = "0x60014A4")]
			[Address(RVA = "0xB05C70", Offset = "0xB05070", VA = "0x10B05C70", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014A5")]
		[Address(RVA = "0xB05AF0", Offset = "0xB04EF0", VA = "0x10B05AF0", Slot = "14")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014A6")]
		[Address(RVA = "0xB05B40", Offset = "0xB04F40", VA = "0x10B05B40", Slot = "15")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0000F060 File Offset: 0x0000D260
		[Token(Token = "0x60014A7")]
		[Address(RVA = "0xB05B90", Offset = "0xB04F90", VA = "0x10B05B90", Slot = "16")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}
	}
}
