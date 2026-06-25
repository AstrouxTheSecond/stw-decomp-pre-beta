using System;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the status of an asynchronous operation.</summary>
	// Token: 0x020000FB RID: 251
	[Token(Token = "0x20000FB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IAsyncResult
	{
		/// <summary>Gets a value that indicates whether the asynchronous operation has completed.</summary>
		/// <returns>
		///   <see langword="true" /> if the operation is complete; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060008EC RID: 2284
		[Token(Token = "0x170000BB")]
		bool IsCompleted { [Token(Token = "0x60008EC")] [Address(Slot = "0")] get; }

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</returns>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060008ED RID: 2285
		[Token(Token = "0x170000BC")]
		WaitHandle AsyncWaitHandle { [Token(Token = "0x60008ED")] [Address(Slot = "1")] get; }

		/// <summary>Gets a user-defined object that qualifies or contains information about an asynchronous operation.</summary>
		/// <returns>A user-defined object that qualifies or contains information about an asynchronous operation.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060008EE RID: 2286
		[Token(Token = "0x170000BD")]
		object AsyncState { [Token(Token = "0x60008EE")] [Address(Slot = "2")] get; }

		/// <summary>Gets a value that indicates whether the asynchronous operation completed synchronously.</summary>
		/// <returns>
		///   <see langword="true" /> if the asynchronous operation completed synchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060008EF RID: 2287
		[Token(Token = "0x170000BE")]
		bool CompletedSynchronously { [Token(Token = "0x60008EF")] [Address(Slot = "3")] get; }
	}
}
