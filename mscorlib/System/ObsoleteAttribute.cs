using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Marks the program elements that are no longer in use. This class cannot be inherited.</summary>
	// Token: 0x0200011D RID: 285
	[Token(Token = "0x200011D")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x49CE0", Offset = "0x490E0")]
	[Serializable]
	public sealed class ObsoleteAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with default properties.</summary>
		// Token: 0x060009FB RID: 2555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0xB07270", Offset = "0xB06670", VA = "0x10B07270")]
		public ObsoleteAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with a specified workaround message.</summary>
		/// <param name="message">The text string that describes alternative workarounds.</param>
		// Token: 0x060009FC RID: 2556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0xB07250", Offset = "0xB06650", VA = "0x10B07250")]
		public ObsoleteAttribute(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObsoleteAttribute" /> class with a workaround message and a Boolean value indicating whether the obsolete element usage is considered an error.</summary>
		/// <param name="message">The text string that describes alternative workarounds.</param>
		/// <param name="error">
		///   <see langword="true" /> if the obsolete element usage generates a compiler error; <see langword="false" /> if it generates a compiler warning.</param>
		// Token: 0x060009FD RID: 2557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0xB07290", Offset = "0xB06690", VA = "0x10B07290")]
		public ObsoleteAttribute(string message, bool error)
		{
		}

		/// <summary>Gets the workaround message, including a description of the alternative program elements.</summary>
		/// <returns>The workaround text string.</returns>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C4")]
		public string Message
		{
			[Token(Token = "0x60009FE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400045B RID: 1115
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400045B")]
		private string _message;

		// Token: 0x0400045C RID: 1116
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400045C")]
		private bool _error;
	}
}
