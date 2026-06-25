using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Persists an 8-byte <see cref="T:System.DateTime" /> constant for a field or parameter.</summary>
	// Token: 0x02000502 RID: 1282
	[Token(Token = "0x2000502")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x27670", Offset = "0x26A70")]
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
	[Serializable]
	public sealed class DateTimeConstantAttribute : CustomConstantAttribute
	{
		/// <summary>Gets the number of 100-nanosecond ticks that represent the date and time of this instance.</summary>
		/// <returns>The number of 100-nanosecond ticks that represent the date and time of this instance.</returns>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060026AF RID: 9903 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005AC")]
		public override object Value
		{
			[Token(Token = "0x60026AF")]
			[Address(RVA = "0x691640", Offset = "0x690A40", VA = "0x10691640", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001687 RID: 5767
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001687")]
		private DateTime date;
	}
}
