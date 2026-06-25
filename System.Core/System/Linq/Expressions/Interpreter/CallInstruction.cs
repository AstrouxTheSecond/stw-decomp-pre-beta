using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E3 RID: 227
	[Token(Token = "0x20000E3")]
	internal abstract class CallInstruction : Instruction
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060005DF RID: 1503
		[Token(Token = "0x17000154")]
		public abstract int ArgumentCount { [Token(Token = "0x60005DF")] [Address(Slot = "10")] get; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000155")]
		public override string InstructionName
		{
			[Token(Token = "0x60005E0")]
			[Address(RVA = "0x9B53F0", Offset = "0x9B47F0", VA = "0x109B53F0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x9B4B90", Offset = "0x9B3F90", VA = "0x109B4B90")]
		public static CallInstruction Create(MethodInfo info)
		{
			return null;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x9B4D20", Offset = "0x9B4120", VA = "0x109B4D20")]
		public static CallInstruction Create(MethodInfo info, ParameterInfo[] parameters)
		{
			return null;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x9B4E70", Offset = "0x9B4270", VA = "0x109B4E70")]
		private static CallInstruction GetArrayAccessor(MethodInfo info, int argumentCount)
		{
			return null;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x9B4B00", Offset = "0x9B3F00", VA = "0x109B4B00")]
		public static void ArrayItemSetter1(Array array, int index0, object value)
		{
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E5")]
		[Address(RVA = "0x9B4B30", Offset = "0x9B3F30", VA = "0x109B4B30")]
		public static void ArrayItemSetter2(Array array, int index0, int index1, object value)
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E6")]
		[Address(RVA = "0x9B4B60", Offset = "0x9B3F60", VA = "0x109B4B60")]
		public static void ArrayItemSetter3(Array array, int index0, int index1, int index2, object value)
		{
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x17000156")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005E7")]
			[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x9B5340", Offset = "0x9B4740", VA = "0x109B5340")]
		protected static bool TryGetLightLambdaTarget(object instance, out LightLambda lightLambda)
		{
			return default(bool);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x9B52F0", Offset = "0x9B46F0", VA = "0x109B52F0")]
		protected object InterpretLambdaInvoke(LightLambda targetLambda, object[] args)
		{
			return null;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected CallInstruction()
		{
		}
	}
}
