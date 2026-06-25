using System;
using System.Globalization;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x0200040D RID: 1037
	[Token(Token = "0x200040D")]
	internal sealed class SerializationFieldInfo : FieldInfo
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700048E")]
		public override Module Module
		{
			[Token(Token = "0x6002177")]
			[Address(RVA = "0x212260", Offset = "0x211660", VA = "0x10212260", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x00014490 File Offset: 0x00012690
		[Token(Token = "0x1700048F")]
		public override int MetadataToken
		{
			[Token(Token = "0x6002178")]
			[Address(RVA = "0x212040", Offset = "0x211440", VA = "0x10212040", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002179")]
		[Address(RVA = "0x35A0D0", Offset = "0x3594D0", VA = "0x1035A0D0")]
		internal SerializationFieldInfo(RuntimeFieldInfo field, string namePrefix)
		{
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000490")]
		public override string Name
		{
			[Token(Token = "0x600217A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000491")]
		public override Type DeclaringType
		{
			[Token(Token = "0x600217B")]
			[Address(RVA = "0x2121C0", Offset = "0x2115C0", VA = "0x102121C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000492")]
		public override Type ReflectedType
		{
			[Token(Token = "0x600217C")]
			[Address(RVA = "0x212230", Offset = "0x211630", VA = "0x10212230", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600217D")]
		[Address(RVA = "0x359E60", Offset = "0x359260", VA = "0x10359E60", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600217E")]
		[Address(RVA = "0x359E30", Offset = "0x359230", VA = "0x10359E30", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000144A8 File Offset: 0x000126A8
		[Token(Token = "0x600217F")]
		[Address(RVA = "0x35A060", Offset = "0x359460", VA = "0x1035A060", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000493")]
		public override Type FieldType
		{
			[Token(Token = "0x6002180")]
			[Address(RVA = "0x35A140", Offset = "0x359540", VA = "0x1035A140", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002181")]
		[Address(RVA = "0x359E90", Offset = "0x359290", VA = "0x10359E90", Slot = "20")]
		public override object GetValue(object obj)
		{
			return null;
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002182")]
		[Address(RVA = "0x359EC0", Offset = "0x3592C0", VA = "0x10359EC0")]
		internal object InternalGetValue(object obj)
		{
			return null;
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002183")]
		[Address(RVA = "0x35A090", Offset = "0x359490", VA = "0x1035A090", Slot = "27")]
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002184")]
		[Address(RVA = "0x359F80", Offset = "0x359380", VA = "0x10359F80")]
		internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000494")]
		internal RuntimeFieldInfo FieldInfo
		{
			[Token(Token = "0x6002185")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x000144C0 File Offset: 0x000126C0
		[Token(Token = "0x17000495")]
		public override RuntimeFieldHandle FieldHandle
		{
			[Token(Token = "0x6002186")]
			[Address(RVA = "0x2122C0", Offset = "0x2116C0", VA = "0x102122C0", Slot = "18")]
			get
			{
				return default(RuntimeFieldHandle);
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x000144D8 File Offset: 0x000126D8
		[Token(Token = "0x17000496")]
		public override FieldAttributes Attributes
		{
			[Token(Token = "0x6002187")]
			[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "17")]
			get
			{
				return FieldAttributes.PrivateScope;
			}
		}

		// Token: 0x040012C6 RID: 4806
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012C6")]
		private RuntimeFieldInfo m_field;

		// Token: 0x040012C7 RID: 4807
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012C7")]
		private string m_serializationName;
	}
}
