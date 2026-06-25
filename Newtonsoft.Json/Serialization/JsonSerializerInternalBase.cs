using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal abstract class JsonSerializerInternalBase
	{
		// Token: 0x0600039A RID: 922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x4433E0", Offset = "0x4427E0", VA = "0x104433E0")]
		protected JsonSerializerInternalBase(JsonSerializer serializer)
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C5")]
		internal BidirectionalDictionary<string, object> DefaultReferenceMappings
		{
			[Token(Token = "0x600039B")]
			[Address(RVA = "0x443450", Offset = "0x442850", VA = "0x10443450")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x443360", Offset = "0x442760", VA = "0x10443360")]
		protected NullValueHandling ResolvedNullValueHandling([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] JsonObjectContract containerContract, JsonProperty property)
		{
			return NullValueHandling.Include;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x442FC0", Offset = "0x4423C0", VA = "0x10442FC0")]
		private ErrorContext GetErrorContext([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object currentObject, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object member, string path, Exception error)
		{
			return null;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x442F60", Offset = "0x442360", VA = "0x10442F60")]
		protected void ClearErrorContext()
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x443070", Offset = "0x442470", VA = "0x10443070")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] string path, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] Exception ex)
		{
			return default(bool);
		}

		// Token: 0x04000253 RID: 595
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000253")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private ErrorContext _currentErrorContext;

		// Token: 0x04000254 RID: 596
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000254")]
		[Attribute(Name = "NullableAttribute", RVA = "0x45F40", Offset = "0x45340")]
		private BidirectionalDictionary<string, object> _mappings;

		// Token: 0x04000255 RID: 597
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000255")]
		internal readonly JsonSerializer Serializer;

		// Token: 0x04000256 RID: 598
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000256")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		internal readonly ITraceWriter TraceWriter;

		// Token: 0x04000257 RID: 599
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000257")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		protected JsonSerializerProxy InternalSerializer;

		// Token: 0x020000A5 RID: 165
		[Token(Token = "0x20000A5")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		private class ReferenceEqualsEqualityComparer : IEqualityComparer<object>
		{
			// Token: 0x060003A0 RID: 928 RVA: 0x00003210 File Offset: 0x00001410
			[Token(Token = "0x60003A0")]
			[Address(RVA = "0x44B890", Offset = "0x44AC90", VA = "0x1044B890", Slot = "4")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return default(bool);
			}

			// Token: 0x060003A1 RID: 929 RVA: 0x00003228 File Offset: 0x00001428
			[Token(Token = "0x60003A1")]
			[Address(RVA = "0x44B8A0", Offset = "0x44ACA0", VA = "0x1044B8A0", Slot = "5")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			int IEqualityComparer<object>.GetHashCode(object obj)
			{
				return 0;
			}

			// Token: 0x060003A2 RID: 930 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ReferenceEqualsEqualityComparer()
			{
			}
		}
	}
}
