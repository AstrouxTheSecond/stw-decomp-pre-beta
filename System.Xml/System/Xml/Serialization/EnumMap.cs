using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x0200015C RID: 348
	[Token(Token = "0x200015C")]
	internal class EnumMap : ObjectMap
	{
		// Token: 0x06000ED5 RID: 3797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED5")]
		[Address(RVA = "0x508B00", Offset = "0x507F00", VA = "0x10508B00")]
		public EnumMap(EnumMap.EnumMapMember[] members, bool isFlags)
		{
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x000071A0 File Offset: 0x000053A0
		[Token(Token = "0x170003EE")]
		public bool IsFlags
		{
			[Token(Token = "0x6000ED6")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003EF")]
		public string[] EnumNames
		{
			[Token(Token = "0x6000ED7")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003F0")]
		public string[] XmlNames
		{
			[Token(Token = "0x6000ED8")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003F1")]
		public long[] Values
		{
			[Token(Token = "0x6000ED9")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDA")]
		[Address(RVA = "0x5087F0", Offset = "0x507BF0", VA = "0x105087F0")]
		public string GetXmlName(string typeName, object enumValue)
		{
			return null;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDB")]
		[Address(RVA = "0x508590", Offset = "0x507990", VA = "0x10508590")]
		public string GetEnumName(string typeName, string xmlName)
		{
			return null;
		}

		// Token: 0x0400079D RID: 1949
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400079D")]
		private readonly EnumMap.EnumMapMember[] _members;

		// Token: 0x0400079E RID: 1950
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400079E")]
		private readonly bool _isFlags;

		// Token: 0x0400079F RID: 1951
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400079F")]
		private readonly string[] _enumNames;

		// Token: 0x040007A0 RID: 1952
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007A0")]
		private readonly string[] _xmlNames;

		// Token: 0x040007A1 RID: 1953
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007A1")]
		private readonly long[] _values;

		// Token: 0x0200015D RID: 349
		[Token(Token = "0x200015D")]
		public class EnumMapMember
		{
			// Token: 0x06000EDC RID: 3804 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EDC")]
			[Address(RVA = "0x508560", Offset = "0x507960", VA = "0x10508560")]
			public EnumMapMember(string xmlName, string enumName, long value)
			{
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170003F2")]
			public string XmlName
			{
				[Token(Token = "0x6000EDD")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170003F3")]
			public string EnumName
			{
				[Token(Token = "0x6000EDE")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06000EDF RID: 3807 RVA: 0x000071B8 File Offset: 0x000053B8
			[Token(Token = "0x170003F4")]
			public long Value
			{
				[Token(Token = "0x6000EDF")]
				[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
				get
				{
					return 0L;
				}
			}

			// Token: 0x040007A2 RID: 1954
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007A2")]
			private readonly string _xmlName;

			// Token: 0x040007A3 RID: 1955
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007A3")]
			private readonly string _enumName;

			// Token: 0x040007A4 RID: 1956
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40007A4")]
			private readonly long _value;
		}
	}
}
