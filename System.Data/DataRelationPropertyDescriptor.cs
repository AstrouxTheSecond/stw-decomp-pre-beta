using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000029 RID: 41
	[Token(Token = "0x2000029")]
	internal sealed class DataRelationPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x96BB90", Offset = "0x96AF90", VA = "0x1096BB90")]
		internal DataRelationPropertyDescriptor(DataRelation dataRelation)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006F")]
		internal DataRelation Relation
		{
			[Token(Token = "0x60002B7")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000070")]
		public override Type ComponentType
		{
			[Token(Token = "0x60002B8")]
			[Address(RVA = "0x96BBD0", Offset = "0x96AFD0", VA = "0x1096BBD0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x000028AC File Offset: 0x00000AAC
		[Token(Token = "0x17000071")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x60002B9")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		public override Type PropertyType
		{
			[Token(Token = "0x60002BA")]
			[Address(RVA = "0x96BC20", Offset = "0x96B020", VA = "0x1096BC20", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000028C4 File Offset: 0x00000AC4
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x96BAC0", Offset = "0x96AEC0", VA = "0x1096BAC0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000028DC File Offset: 0x00000ADC
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x962D10", Offset = "0x962110", VA = "0x10962D10", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x96BB20", Offset = "0x96AF20", VA = "0x1096BB20", Slot = "17")]
		public override object GetValue(object component)
		{
			return null;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000028F4 File Offset: 0x00000AF4
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "20")]
		public override bool ShouldSerializeValue(object component)
		{
			return default(bool);
		}

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400007C")]
		[CompilerGenerated]
		private readonly DataRelation <Relation>k__BackingField;
	}
}
