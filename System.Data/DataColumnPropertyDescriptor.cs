using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	internal sealed class DataColumnPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06000120 RID: 288 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x962E60", Offset = "0x962260", VA = "0x10962E60")]
		internal DataColumnPropertyDescriptor(DataColumn dataColumn)
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004C")]
		public override AttributeCollection Attributes
		{
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x962E90", Offset = "0x962290", VA = "0x10962E90", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004D")]
		internal DataColumn Column
		{
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public override Type ComponentType
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x962FF0", Offset = "0x9623F0", VA = "0x10962FF0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000266C File Offset: 0x0000086C
		[Token(Token = "0x1700004F")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x963040", Offset = "0x962440", VA = "0x10963040", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000050")]
		public override Type PropertyType
		{
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x963060", Offset = "0x962460", VA = "0x10963060", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002684 File Offset: 0x00000884
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x962CB0", Offset = "0x9620B0", VA = "0x10962CB0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000269C File Offset: 0x0000089C
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x962D10", Offset = "0x962110", VA = "0x10962D10", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x962D40", Offset = "0x962140", VA = "0x10962D40", Slot = "17")]
		public override object GetValue(object component)
		{
			return null;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x962DB0", Offset = "0x9621B0", VA = "0x10962DB0", Slot = "19")]
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000026B4 File Offset: 0x000008B4
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "20")]
		public override bool ShouldSerializeValue(object component)
		{
			return default(bool);
		}

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400005B")]
		[CompilerGenerated]
		private readonly DataColumn <Column>k__BackingField;
	}
}
