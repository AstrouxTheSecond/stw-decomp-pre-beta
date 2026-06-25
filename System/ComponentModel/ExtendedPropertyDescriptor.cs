using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x020000E2 RID: 226
	[Token(Token = "0x20000E2")]
	internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x7A1C50", Offset = "0x7A1050", VA = "0x107A1C50")]
		public ExtendedPropertyDescriptor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes)
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		public override Type ComponentType
		{
			[Token(Token = "0x60004EE")]
			[Address(RVA = "0x7A1DE0", Offset = "0x7A11E0", VA = "0x107A1DE0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x170000B4")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x60004EF")]
			[Address(RVA = "0x7A20B0", Offset = "0x7A14B0", VA = "0x107A20B0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B5")]
		public override Type PropertyType
		{
			[Token(Token = "0x60004F0")]
			[Address(RVA = "0x7A2190", Offset = "0x7A1590", VA = "0x107A2190", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B6")]
		public override string DisplayName
		{
			[Token(Token = "0x60004F1")]
			[Address(RVA = "0x7A1E20", Offset = "0x7A1220", VA = "0x107A1E20", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x7A1BC0", Offset = "0x7A0FC0", VA = "0x107A1BC0", Slot = "17")]
		public override object GetValue(object comp)
		{
			return null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x7A1BF0", Offset = "0x7A0FF0", VA = "0x107A1BF0", Slot = "19")]
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000040F8 File Offset: 0x000022F8
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x7A1C20", Offset = "0x7A1020", VA = "0x107A1C20", Slot = "20")]
		public override bool ShouldSerializeValue(object comp)
		{
			return default(bool);
		}

		// Token: 0x0400037C RID: 892
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400037C")]
		private readonly ReflectPropertyDescriptor extenderInfo;

		// Token: 0x0400037D RID: 893
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400037D")]
		private readonly IExtenderProvider provider;
	}
}
