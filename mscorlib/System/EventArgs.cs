using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the base class for classes that contain event data, and provides a value to use for events that do not include event data.</summary>
	// Token: 0x020000DC RID: 220
	[Token(Token = "0x20000DC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.EventArgs" /> class.</summary>
		// Token: 0x060007FE RID: 2046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007FE")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EventArgs()
		{
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x3DEFF0", Offset = "0x3DE3F0", VA = "0x103DEFF0")]
		static EventArgs()
		{
		}

		/// <summary>Provides a value to use with events that do not have event data.</summary>
		// Token: 0x04000344 RID: 836
		[Token(Token = "0x4000344")]
		public static readonly EventArgs Empty;
	}
}
