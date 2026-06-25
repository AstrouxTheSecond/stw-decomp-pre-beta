using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	// Token: 0x020000D1 RID: 209
	[Token(Token = "0x20000D1")]
	internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x79EA30", Offset = "0x79DE30", VA = "0x1079EA30")]
		internal DelegatingTypeDescriptionProvider(Type type)
		{
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A0")]
		internal TypeDescriptionProvider Provider
		{
			[Token(Token = "0x6000490")]
			[Address(RVA = "0x79EA50", Offset = "0x79DE50", VA = "0x1079EA50")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x79E730", Offset = "0x79DB30", VA = "0x1079E730", Slot = "4")]
		public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return null;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x79E7B0", Offset = "0x79DBB0", VA = "0x1079E7B0", Slot = "5")]
		public override IDictionary GetCache(object instance)
		{
			return null;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x79E830", Offset = "0x79DC30", VA = "0x1079E830", Slot = "6")]
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			return null;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x79E8B0", Offset = "0x79DCB0", VA = "0x1079E8B0", Slot = "7")]
		protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
		{
			return null;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000495")]
		[Address(RVA = "0x79E930", Offset = "0x79DD30", VA = "0x1079E930", Slot = "8")]
		public override Type GetReflectionType(Type objectType, object instance)
		{
			return null;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000496")]
		[Address(RVA = "0x79E9B0", Offset = "0x79DDB0", VA = "0x1079E9B0", Slot = "9")]
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return null;
		}

		// Token: 0x0400034B RID: 843
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400034B")]
		private Type _type;
	}
}
