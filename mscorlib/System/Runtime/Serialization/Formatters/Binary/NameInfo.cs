using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000450 RID: 1104
	[Token(Token = "0x2000450")]
	internal sealed class NameInfo
	{
		// Token: 0x06002337 RID: 9015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002337")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal NameInfo()
		{
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002338")]
		[Address(RVA = "0x665840", Offset = "0x664C40", VA = "0x10665840")]
		internal void Init()
		{
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x00014A48 File Offset: 0x00012C48
		[Token(Token = "0x170004B7")]
		public bool IsSealed
		{
			[Token(Token = "0x6002339")]
			[Address(RVA = "0x6658A0", Offset = "0x664CA0", VA = "0x106658A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600233B RID: 9019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B8")]
		public string NIname
		{
			[Token(Token = "0x600233A")]
			[Address(RVA = "0x6658E0", Offset = "0x664CE0", VA = "0x106658E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600233B")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x040014DE RID: 5342
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014DE")]
		internal string NIFullName;

		// Token: 0x040014DF RID: 5343
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014DF")]
		internal long NIobjectId;

		// Token: 0x040014E0 RID: 5344
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40014E0")]
		internal long NIassemId;

		// Token: 0x040014E1 RID: 5345
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40014E1")]
		internal InternalPrimitiveTypeE NIprimitiveTypeEnum;

		// Token: 0x040014E2 RID: 5346
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40014E2")]
		internal Type NItype;

		// Token: 0x040014E3 RID: 5347
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40014E3")]
		internal bool NIisSealed;

		// Token: 0x040014E4 RID: 5348
		[FieldOffset(Offset = "0x29")]
		[Token(Token = "0x40014E4")]
		internal bool NIisArray;

		// Token: 0x040014E5 RID: 5349
		[FieldOffset(Offset = "0x2A")]
		[Token(Token = "0x40014E5")]
		internal bool NIisArrayItem;

		// Token: 0x040014E6 RID: 5350
		[FieldOffset(Offset = "0x2B")]
		[Token(Token = "0x40014E6")]
		internal bool NItransmitTypeOnObject;

		// Token: 0x040014E7 RID: 5351
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40014E7")]
		internal bool NItransmitTypeOnMember;

		// Token: 0x040014E8 RID: 5352
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x40014E8")]
		internal bool NIisParentTypeOnObject;

		// Token: 0x040014E9 RID: 5353
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40014E9")]
		internal InternalArrayTypeE NIarrayEnum;

		// Token: 0x040014EA RID: 5354
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40014EA")]
		private bool NIsealedStatusChecked;
	}
}
