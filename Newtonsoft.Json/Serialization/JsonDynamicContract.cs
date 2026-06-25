using System;
using System.Dynamic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x200009D")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class JsonDynamicContract : JsonContainerContract
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700009A")]
		public JsonPropertyCollection Properties
		{
			[Token(Token = "0x600033C")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3DFA0", Offset = "0x3D3A0")]
		public Func<string, string> PropertyNameResolver
		{
			[Token(Token = "0x600033D")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600033E")]
			[Address(RVA = "0x1AB050", Offset = "0x1AA450", VA = "0x101AB050")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x3CC20", Offset = "0x3C020")]
			set
			{
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x441C20", Offset = "0x441020", VA = "0x10441C20")]
		private static CallSite<Func<CallSite, object, object>> CreateCallSiteGetter(string name)
		{
			return null;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x441CE0", Offset = "0x4410E0", VA = "0x10441CE0")]
		private static CallSite<Func<CallSite, object, object, object>> CreateCallSiteSetter(string name)
		{
			return null;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x441E60", Offset = "0x441260", VA = "0x10441E60")]
		public JsonDynamicContract(Type underlyingType)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x441DA0", Offset = "0x4411A0", VA = "0x10441DA0")]
		internal bool TryGetMember(IDynamicMetaObjectProvider dynamicProvider, string name, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] out object value)
		{
			return default(bool);
		}

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400021E")]
		[CompilerGenerated]
		private readonly JsonPropertyCollection <Properties>k__BackingField;

		// Token: 0x0400021F RID: 543
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400021F")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x3C8D0", Offset = "0x3BCD0")]
		private Func<string, string> <PropertyNameResolver>k__BackingField;

		// Token: 0x04000220 RID: 544
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000220")]
		private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object>>> _callSiteGetters;

		// Token: 0x04000221 RID: 545
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000221")]
		[Attribute(Name = "NullableAttribute", RVA = "0x3CA90", Offset = "0x3BE90")]
		private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object, object>>> _callSiteSetters;
	}
}
