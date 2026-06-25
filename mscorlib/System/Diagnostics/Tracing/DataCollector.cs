using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005CE RID: 1486
	[Token(Token = "0x20005CE")]
	internal struct DataCollector
	{
		// Token: 0x06002B47 RID: 11079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B47")]
		[Address(RVA = "0x422B20", Offset = "0x421F20", VA = "0x10422B20")]
		internal unsafe void Enable(byte* scratch, int scratchSize, EventSource.EventData* datas, int dataCount, GCHandle* pins, int pinCount)
		{
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B48")]
		[Address(RVA = "0x422B00", Offset = "0x421F00", VA = "0x10422B00")]
		internal void Disable()
		{
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B49")]
		[Address(RVA = "0x422CD0", Offset = "0x4220D0", VA = "0x10422CD0")]
		internal unsafe EventSource.EventData* Finish()
		{
			return null;
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B4A")]
		[Address(RVA = "0x422970", Offset = "0x421D70", VA = "0x10422970")]
		internal unsafe void AddScalar(void* value, int size)
		{
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B4B")]
		[Address(RVA = "0x4227F0", Offset = "0x421BF0", VA = "0x104227F0")]
		internal void AddBinary(string value, int size)
		{
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B4C")]
		[Address(RVA = "0x422950", Offset = "0x421D50", VA = "0x10422950")]
		internal void AddBinary(Array value, int size)
		{
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B4D")]
		[Address(RVA = "0x4226E0", Offset = "0x421AE0", VA = "0x104226E0")]
		internal void AddArray(Array value, int length, int itemSize)
		{
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x00017100 File Offset: 0x00015300
		[Token(Token = "0x6002B4E")]
		[Address(RVA = "0x422AB0", Offset = "0x421EB0", VA = "0x10422AB0")]
		internal int BeginBufferedArray()
		{
			return 0;
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B4F")]
		[Address(RVA = "0x422B60", Offset = "0x421F60", VA = "0x10422B60")]
		internal void EndBufferedArray(int bookmark, int count)
		{
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B50")]
		[Address(RVA = "0x422AE0", Offset = "0x421EE0", VA = "0x10422AE0")]
		internal void BeginBuffered()
		{
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B51")]
		[Address(RVA = "0x422C20", Offset = "0x422020", VA = "0x10422C20")]
		internal void EndBuffered()
		{
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B52")]
		[Address(RVA = "0x422C70", Offset = "0x422070", VA = "0x10422C70")]
		private void EnsureBuffer()
		{
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B53")]
		[Address(RVA = "0x422CA0", Offset = "0x4220A0", VA = "0x10422CA0")]
		private void EnsureBuffer(int additionalSize)
		{
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B54")]
		[Address(RVA = "0x422CF0", Offset = "0x4220F0", VA = "0x10422CF0")]
		private void GrowBuffer(int required)
		{
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B55")]
		[Address(RVA = "0x422D50", Offset = "0x422150", VA = "0x10422D50")]
		private void PinArray(object value, int size)
		{
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B56")]
		[Address(RVA = "0x422E70", Offset = "0x422270", VA = "0x10422E70")]
		private void ScalarsBegin()
		{
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B57")]
		[Address(RVA = "0x422F30", Offset = "0x422330", VA = "0x10422F30")]
		private void ScalarsEnd()
		{
		}

		// Token: 0x04001856 RID: 6230
		[Token(Token = "0x4001856")]
		[ThreadStatic]
		internal static DataCollector ThreadInstance;

		// Token: 0x04001857 RID: 6231
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001857")]
		private unsafe byte* scratchEnd;

		// Token: 0x04001858 RID: 6232
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001858")]
		private unsafe EventSource.EventData* datasEnd;

		// Token: 0x04001859 RID: 6233
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001859")]
		private unsafe GCHandle* pinsEnd;

		// Token: 0x0400185A RID: 6234
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400185A")]
		private unsafe EventSource.EventData* datasStart;

		// Token: 0x0400185B RID: 6235
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400185B")]
		private unsafe byte* scratch;

		// Token: 0x0400185C RID: 6236
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400185C")]
		private unsafe EventSource.EventData* datas;

		// Token: 0x0400185D RID: 6237
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400185D")]
		private unsafe GCHandle* pins;

		// Token: 0x0400185E RID: 6238
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400185E")]
		private byte[] buffer;

		// Token: 0x0400185F RID: 6239
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400185F")]
		private int bufferPos;

		// Token: 0x04001860 RID: 6240
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001860")]
		private int bufferNesting;

		// Token: 0x04001861 RID: 6241
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001861")]
		private bool writingScalars;
	}
}
