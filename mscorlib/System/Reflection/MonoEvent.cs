using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000244 RID: 580
	[Token(Token = "0x2000244")]
	[Serializable]
	[StructLayout(0)]
	internal sealed class MonoEvent : RuntimeEventInfo
	{
		// Token: 0x06001410 RID: 5136 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001410")]
		[Address(RVA = "0xB041B0", Offset = "0xB035B0", VA = "0x10B041B0", Slot = "18")]
		public override MethodInfo GetAddMethod(bool nonPublic)
		{
			return null;
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001411")]
		[Address(RVA = "0xB042D0", Offset = "0xB036D0", VA = "0x10B042D0", Slot = "19")]
		public override MethodInfo GetRaiseMethod(bool nonPublic)
		{
			return null;
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001412")]
		[Address(RVA = "0xB04350", Offset = "0xB03750", VA = "0x10B04350", Slot = "20")]
		public override MethodInfo GetRemoveMethod(bool nonPublic)
		{
			return null;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700021C")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6001413")]
			[Address(RVA = "0xB04480", Offset = "0xB03880", VA = "0x10B04480", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700021D")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6001414")]
			[Address(RVA = "0xB044E0", Offset = "0xB038E0", VA = "0x10B044E0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700021E")]
		public override string Name
		{
			[Token(Token = "0x6001415")]
			[Address(RVA = "0xB044B0", Offset = "0xB038B0", VA = "0x10B044B0", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001416")]
		[Address(RVA = "0xB04420", Offset = "0xB03820", VA = "0x10B04420", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0000ED00 File Offset: 0x0000CF00
		[Token(Token = "0x6001417")]
		[Address(RVA = "0xB043D0", Offset = "0xB037D0", VA = "0x10B043D0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001418")]
		[Address(RVA = "0xB04280", Offset = "0xB03680", VA = "0x10B04280", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001419")]
		[Address(RVA = "0xB04230", Offset = "0xB03630", VA = "0x10B04230", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600141A")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600141B")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public MonoEvent()
		{
		}

		// Token: 0x04000B25 RID: 2853
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B25")]
		private IntPtr klass;

		// Token: 0x04000B26 RID: 2854
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B26")]
		private IntPtr handle;
	}
}
