using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001ED RID: 493
	[Token(Token = "0x20001ED")]
	internal abstract class SchemaDeclBase
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600131A")]
		[Address(RVA = "0x39E240", Offset = "0x39D640", VA = "0x1039E240")]
		protected SchemaDeclBase(XmlQualifiedName name, string prefix)
		{
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600131B")]
		[Address(RVA = "0x39E2D0", Offset = "0x39D6D0", VA = "0x1039E2D0")]
		protected SchemaDeclBase()
		{
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600131D RID: 4893 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000532")]
		internal XmlQualifiedName Name
		{
			[Token(Token = "0x600131C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600131D")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600131F RID: 4895 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000533")]
		internal string Prefix
		{
			[Token(Token = "0x600131E")]
			[Address(RVA = "0x39E370", Offset = "0x39D770", VA = "0x1039E370")]
			get
			{
				return null;
			}
			[Token(Token = "0x600131F")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00008D00 File Offset: 0x00006F00
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000534")]
		internal bool IsDeclaredInExternal
		{
			[Token(Token = "0x6001320")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001321")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00008D18 File Offset: 0x00006F18
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000535")]
		internal SchemaDeclBase.Use Presence
		{
			[Token(Token = "0x6001322")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return SchemaDeclBase.Use.Default;
			}
			[Token(Token = "0x6001323")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x00008D30 File Offset: 0x00006F30
		// (set) Token: 0x06001325 RID: 4901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000536")]
		internal long MaxLength
		{
			[Token(Token = "0x6001324")]
			[Address(RVA = "0x1F1F50", Offset = "0x1F1350", VA = "0x101F1F50")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6001325")]
			[Address(RVA = "0x39E3B0", Offset = "0x39D7B0", VA = "0x1039E3B0")]
			set
			{
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00008D48 File Offset: 0x00006F48
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000537")]
		internal long MinLength
		{
			[Token(Token = "0x6001326")]
			[Address(RVA = "0x1F1F40", Offset = "0x1F1340", VA = "0x101F1F40")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6001327")]
			[Address(RVA = "0x2F6A90", Offset = "0x2F5E90", VA = "0x102F6A90")]
			set
			{
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000538")]
		internal XmlSchemaType SchemaType
		{
			[Token(Token = "0x6001328")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001329")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600132B RID: 4907 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000539")]
		internal XmlSchemaDatatype Datatype
		{
			[Token(Token = "0x600132A")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x600132B")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600132C")]
		[Address(RVA = "0x39E0D0", Offset = "0x39D4D0", VA = "0x1039E0D0")]
		internal void AddValue(string value)
		{
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700053A")]
		internal List<string> Values
		{
			[Token(Token = "0x600132D")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x600132E")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700053B")]
		internal string DefaultValueRaw
		{
			[Token(Token = "0x600132F")]
			[Address(RVA = "0x39E330", Offset = "0x39D730", VA = "0x1039E330")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001330")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001332 RID: 4914 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700053C")]
		internal object DefaultValueTyped
		{
			[Token(Token = "0x6001331")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001332")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00008D60 File Offset: 0x00006F60
		[Token(Token = "0x6001333")]
		[Address(RVA = "0x39E140", Offset = "0x39D540", VA = "0x1039E140")]
		internal bool CheckEnumeration(object pVal)
		{
			return default(bool);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00008D78 File Offset: 0x00006F78
		[Token(Token = "0x6001334")]
		[Address(RVA = "0x39E1F0", Offset = "0x39D5F0", VA = "0x1039E1F0")]
		internal bool CheckValue(object pVal)
		{
			return default(bool);
		}

		// Token: 0x04000988 RID: 2440
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000988")]
		protected XmlQualifiedName name;

		// Token: 0x04000989 RID: 2441
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000989")]
		protected string prefix;

		// Token: 0x0400098A RID: 2442
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400098A")]
		protected bool isDeclaredInExternal;

		// Token: 0x0400098B RID: 2443
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400098B")]
		protected SchemaDeclBase.Use presence;

		// Token: 0x0400098C RID: 2444
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400098C")]
		protected XmlSchemaType schemaType;

		// Token: 0x0400098D RID: 2445
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400098D")]
		protected XmlSchemaDatatype datatype;

		// Token: 0x0400098E RID: 2446
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400098E")]
		protected string defaultValueRaw;

		// Token: 0x0400098F RID: 2447
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400098F")]
		protected object defaultValueTyped;

		// Token: 0x04000990 RID: 2448
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000990")]
		protected long maxLength;

		// Token: 0x04000991 RID: 2449
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000991")]
		protected long minLength;

		// Token: 0x04000992 RID: 2450
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000992")]
		protected List<string> values;

		// Token: 0x020001EE RID: 494
		[Token(Token = "0x20001EE")]
		internal enum Use
		{
			// Token: 0x04000994 RID: 2452
			[Token(Token = "0x4000994")]
			Default,
			// Token: 0x04000995 RID: 2453
			[Token(Token = "0x4000995")]
			Required,
			// Token: 0x04000996 RID: 2454
			[Token(Token = "0x4000996")]
			Implied,
			// Token: 0x04000997 RID: 2455
			[Token(Token = "0x4000997")]
			Fixed,
			// Token: 0x04000998 RID: 2456
			[Token(Token = "0x4000998")]
			RequiredFixed
		}
	}
}
