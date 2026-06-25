using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x127A0", Offset = "0x11BA0")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter)]
	[Attribute(Name = "NullableAttribute", RVA = "0x127A0", Offset = "0x11BA0")]
	public sealed class JsonConverterAttribute : Attribute
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000A")]
		public Type ConverterType
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x128F0", Offset = "0x11CF0")]
		public object[] ConverterParameters
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003A")]
		private readonly Type _converterType;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003B")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x12840", Offset = "0x11C40")]
		private readonly object[] <ConverterParameters>k__BackingField;
	}
}
