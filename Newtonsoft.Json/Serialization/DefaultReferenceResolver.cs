using System;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class DefaultReferenceResolver : IReferenceResolver
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x43B110", Offset = "0x43A510", VA = "0x1043B110")]
		private BidirectionalDictionary<string, object> GetMappings(object context)
		{
			return null;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x43B260", Offset = "0x43A660", VA = "0x1043B260", Slot = "4")]
		public string GetReference(object context, object value)
		{
			return null;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x43B320", Offset = "0x43A720", VA = "0x1043B320", Slot = "5")]
		public bool IsReferenced(object context, object value)
		{
			return default(bool);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DefaultReferenceResolver()
		{
		}

		// Token: 0x040001D4 RID: 468
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D4")]
		private int _referenceCount;
	}
}
