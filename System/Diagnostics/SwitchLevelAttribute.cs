using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Identifies the level type for a switch.</summary>
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	public sealed class SwitchLevelAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.SwitchLevelAttribute" /> class, specifying the type that determines whether a trace should be written.</summary>
		/// <param name="switchLevelType">The <see cref="T:System.Type" /> that determines whether a trace should be written.</param>
		// Token: 0x06000436 RID: 1078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x84ED30", Offset = "0x84E130", VA = "0x1084ED30")]
		public SwitchLevelAttribute(Type switchLevelType)
		{
		}

		/// <summary>Gets or sets the type that determines whether a trace should be written.</summary>
		/// <returns>The <see cref="T:System.Type" /> that determines whether a trace should be written.</returns>
		/// <exception cref="T:System.ArgumentNullException">The set operation failed because the value is <see langword="null" />.</exception>
		// Token: 0x17000089 RID: 137
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000089")]
		public Type SwitchLevelType
		{
			[Token(Token = "0x6000437")]
			[Address(RVA = "0x84EDD0", Offset = "0x84E1D0", VA = "0x1084EDD0")]
			set
			{
			}
		}

		// Token: 0x04000320 RID: 800
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000320")]
		private Type type;
	}
}
