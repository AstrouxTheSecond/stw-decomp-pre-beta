using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000247 RID: 583
	[Token(Token = "0x2000247")]
	[Serializable]
	[StructLayout(0)]
	internal class MonoField : RtFieldInfo
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x0000ED30 File Offset: 0x0000CF30
		[Token(Token = "0x17000222")]
		public override FieldAttributes Attributes
		{
			[Token(Token = "0x6001428")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "17")]
			get
			{
				return FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x0000ED48 File Offset: 0x0000CF48
		[Token(Token = "0x17000223")]
		public override RuntimeFieldHandle FieldHandle
		{
			[Token(Token = "0x6001429")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "18")]
			get
			{
				return default(RuntimeFieldHandle);
			}
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600142A")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		private Type ResolveType()
		{
			return null;
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000224")]
		public override Type FieldType
		{
			[Token(Token = "0x600142B")]
			[Address(RVA = "0xB04AB0", Offset = "0xB03EB0", VA = "0x10B04AB0", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600142C")]
		[Address(RVA = "0xB04650", Offset = "0xB03A50", VA = "0x10B04650")]
		private Type GetParentType(bool declaring)
		{
			return null;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600142D RID: 5165 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000225")]
		public override Type ReflectedType
		{
			[Token(Token = "0x600142D")]
			[Address(RVA = "0xB04B20", Offset = "0xB03F20", VA = "0x10B04B20", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000226")]
		public override Type DeclaringType
		{
			[Token(Token = "0x600142E")]
			[Address(RVA = "0xB04AA0", Offset = "0xB03EA0", VA = "0x10B04AA0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000227")]
		public override string Name
		{
			[Token(Token = "0x600142F")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0000ED60 File Offset: 0x0000CF60
		[Token(Token = "0x6001430")]
		[Address(RVA = "0xB047D0", Offset = "0xB03BD0", VA = "0x10B047D0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001431")]
		[Address(RVA = "0xB045F0", Offset = "0xB039F0", VA = "0x10B045F0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001432")]
		[Address(RVA = "0xB045A0", Offset = "0xB039A0", VA = "0x10B045A0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0000ED78 File Offset: 0x0000CF78
		[Token(Token = "0x6001433")]
		[Address(RVA = "0xB04640", Offset = "0xB03A40", VA = "0x10B04640", Slot = "29")]
		internal override int GetFieldOffset()
		{
			return 0;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001434")]
		[Address(RVA = "0x69D6D0", Offset = "0x69CAD0", VA = "0x1069D6D0")]
		private object GetValueInternal(object obj)
		{
			return null;
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001435")]
		[Address(RVA = "0xB04680", Offset = "0xB03A80", VA = "0x10B04680", Slot = "20")]
		public override object GetValue(object obj)
		{
			return null;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001436")]
		[Address(RVA = "0xB04A50", Offset = "0xB03E50", VA = "0x10B04A50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001437")]
		[Address(RVA = "0x34E6D0", Offset = "0x34DAD0", VA = "0x1034E6D0")]
		private static void SetValueInternal(FieldInfo fi, object obj, object value)
		{
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001438")]
		[Address(RVA = "0xB04820", Offset = "0xB03C20", VA = "0x10B04820", Slot = "27")]
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001439")]
		[Address(RVA = "0xB04670", Offset = "0xB03A70", VA = "0x10B04670", Slot = "31")]
		public override object GetRawConstantValue()
		{
			return null;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600143A")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860", Slot = "14")]
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600143B")]
		[Address(RVA = "0xB04510", Offset = "0xB03910", VA = "0x10B04510")]
		private void CheckGeneric()
		{
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600143C")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public MonoField()
		{
		}

		// Token: 0x04000B27 RID: 2855
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B27")]
		internal IntPtr klass;

		// Token: 0x04000B28 RID: 2856
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B28")]
		internal RuntimeFieldHandle fhandle;

		// Token: 0x04000B29 RID: 2857
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B29")]
		private string name;

		// Token: 0x04000B2A RID: 2858
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B2A")]
		private Type type;

		// Token: 0x04000B2B RID: 2859
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B2B")]
		private FieldAttributes attrs;
	}
}
