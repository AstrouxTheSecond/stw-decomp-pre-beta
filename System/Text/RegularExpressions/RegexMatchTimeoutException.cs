using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>The exception that is thrown when the execution time of a regular expression pattern-matching method exceeds its time-out interval.</summary>
	// Token: 0x020000A9 RID: 169
	[Token(Token = "0x20000A9")]
	[Serializable]
	public class RegexMatchTimeoutException : TimeoutException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with information about the regular expression pattern, the input text, and the time-out interval.</summary>
		/// <param name="regexInput">The input text processed by the regular expression engine when the time-out occurred.</param>
		/// <param name="regexPattern">The pattern used by the regular expression engine when the time-out occurred.</param>
		/// <param name="matchTimeout">The time-out interval.</param>
		// Token: 0x0600039B RID: 923 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x942CD0", Offset = "0x9420D0", VA = "0x10942CD0")]
		public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with a system-supplied message.</summary>
		// Token: 0x0600039C RID: 924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x942B40", Offset = "0x941F40", VA = "0x10942B40")]
		public RegexMatchTimeoutException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with serialized data.</summary>
		/// <param name="info">The object that contains the serialized data.</param>
		/// <param name="context">The stream that contains the serialized data.</param>
		// Token: 0x0600039D RID: 925 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x942C00", Offset = "0x942000", VA = "0x10942C00")]
		protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize a <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> object.</summary>
		/// <param name="si">The object to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x0600039E RID: 926 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x942AB0", Offset = "0x941EB0", VA = "0x10942AB0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x942A20", Offset = "0x941E20", VA = "0x10942A20")]
		private void Init()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x942A90", Offset = "0x941E90", VA = "0x10942A90")]
		private void Init(string input, string pattern, TimeSpan timeout)
		{
		}

		// Token: 0x040002CA RID: 714
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002CA")]
		private string regexInput;

		// Token: 0x040002CB RID: 715
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002CB")]
		private string regexPattern;

		// Token: 0x040002CC RID: 716
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002CC")]
		private TimeSpan matchTimeout;
	}
}
