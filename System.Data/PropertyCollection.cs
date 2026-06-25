using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a collection of properties that can be added to <see cref="T:System.Data.DataColumn" />, <see cref="T:System.Data.DataSet" />, or <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x200006C")]
	[Serializable]
	public class PropertyCollection : Hashtable, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.PropertyCollection" /> class.</summary>
		// Token: 0x06000612 RID: 1554 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x4D6400", Offset = "0x4D5800", VA = "0x104D6400")]
		public PropertyCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.PropertyCollection" /> class.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a given serialized stream.</param>
		// Token: 0x06000613 RID: 1555 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x4D63E0", Offset = "0x4D57E0", VA = "0x104D63E0")]
		protected PropertyCollection(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Data.PropertyCollection" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Object" />, a shallow copy of the <see cref="T:System.Data.PropertyCollection" /> object.</returns>
		// Token: 0x06000614 RID: 1556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x4D6200", Offset = "0x4D5600", VA = "0x104D6200", Slot = "23")]
		public override object Clone()
		{
			return null;
		}
	}
}
