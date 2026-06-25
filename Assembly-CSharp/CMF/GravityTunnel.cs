using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x0200012D RID: 301
	[Token(Token = "0x200012D")]
	public class GravityTunnel : MonoBehaviour
	{
		// Token: 0x0600344A RID: 13386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600344A")]
		[Address(RVA = "0xE2B5B0", Offset = "0xE2A9B0", VA = "0x10E2B5B0")]
		private void GMDKDGIIHPL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x0012D8A0 File Offset: 0x0012BAA0
		[Token(Token = "0x600344B")]
		[Address(RVA = "0xE2D960", Offset = "0xE2CD60", VA = "0x10E2D960")]
		public GravityTunnel()
		{
			List<Rigidbody> lpkjblhhloj = new List();
			this.LPKJBLHHLOJ = lpkjblhhloj;
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x0012D8BC File Offset: 0x0012BABC
		[Token(Token = "0x600344C")]
		[Address(RVA = "0xE2A5A0", Offset = "0xE299A0", VA = "0x10E2A5A0")]
		private void DDMHIHBFOLK(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x0012D8F0 File Offset: 0x0012BAF0
		[Token(Token = "0x600344D")]
		[Address(RVA = "0xE2A840", Offset = "0xE29C40", VA = "0x10E2A840")]
		private void DKJECEJHAPB(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x0012D924 File Offset: 0x0012BB24
		[Token(Token = "0x600344E")]
		[Address(RVA = "0xE2A040", Offset = "0xE29440", VA = "0x10E2A040")]
		private void CAPHDFFINMI(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x0012D940 File Offset: 0x0012BB40
		[Token(Token = "0x600344F")]
		[Address(RVA = "0xE2C600", Offset = "0xE2BA00", VA = "0x10E2C600")]
		private void MAMPLPDIJFE(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x0012D95C File Offset: 0x0012BB5C
		[Token(Token = "0x6003450")]
		[Address(RVA = "0xE29DC0", Offset = "0xE291C0", VA = "0x10E29DC0")]
		private Quaternion BMLGAIFBPDJ(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003450)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::BMLGAIFBPDJ(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x0012D984 File Offset: 0x0012BB84
		[Token(Token = "0x6003451")]
		[Address(RVA = "0xE2BFA0", Offset = "0xE2B3A0", VA = "0x10E2BFA0")]
		private void HJGIGLLJGHO(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x0012D9A0 File Offset: 0x0012BBA0
		[Token(Token = "0x6003452")]
		[Address(RVA = "0xE2A2C0", Offset = "0xE296C0", VA = "0x10E2A2C0")]
		private void CJGJBGMPNBH(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x0012D9D4 File Offset: 0x0012BBD4
		[Token(Token = "0x6003453")]
		[Address(RVA = "0xE2C0E0", Offset = "0xE2B4E0", VA = "0x10E2C0E0")]
		private Quaternion HLMBACPENAP(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003453)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::HLMBACPENAP(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x0012D9FC File Offset: 0x0012BBFC
		[Token(Token = "0x6003454")]
		[Address(RVA = "0xE2C220", Offset = "0xE2B620", VA = "0x10E2C220")]
		private void IAJKDBGEEID(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003455")]
		[Address(RVA = "0xE2A910", Offset = "0xE29D10", VA = "0x10E2A910")]
		private void EIJLGLDNMCA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x0012DA18 File Offset: 0x0012BC18
		[Token(Token = "0x6003456")]
		[Address(RVA = "0xE2C430", Offset = "0xE2B830", VA = "0x10E2C430")]
		private void LDLOJCEEEKB(Collider JMDIGHCKDMP)
		{
			Rigidbody component = JMDIGHCKDMP.GetComponent<Rigidbody>();
			if (component)
			{
				Mover component2 = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
					Transform transform = component.transform;
					float z = Vector3.up.z;
					Quaternion quaternion;
					Vector3 eulerAngles = quaternion.eulerAngles;
				}
			}
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x0012DA6C File Offset: 0x0012BC6C
		[Token(Token = "0x6003457")]
		[Address(RVA = "0xE2D820", Offset = "0xE2CC20", VA = "0x10E2D820")]
		private Quaternion PCKPIHJHELE(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003457)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::PCKPIHJHELE(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x0012DA94 File Offset: 0x0012BC94
		[Token(Token = "0x6003458")]
		[Address(RVA = "0xE2D440", Offset = "0xE2C840", VA = "0x10E2D440")]
		private Quaternion OIKHOOEHDIN(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003458)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::OIKHOOEHDIN(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x0012DABC File Offset: 0x0012BCBC
		[Token(Token = "0x6003459")]
		[Address(RVA = "0xE2B090", Offset = "0xE2A490", VA = "0x10E2B090")]
		private Quaternion FKMMIIHFCLK(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003459)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::FKMMIIHFCLK(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600345A")]
		[Address(RVA = "0xE2D050", Offset = "0xE2C450", VA = "0x10E2D050")]
		private void OGEJHHHBBAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x0012DAE4 File Offset: 0x0012BCE4
		[Token(Token = "0x600345B")]
		[Address(RVA = "0xE29BB0", Offset = "0xE28FB0", VA = "0x10E29BB0")]
		private void AENAIKCDNPG(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x0012DB18 File Offset: 0x0012BD18
		[Token(Token = "0x600345C")]
		[Address(RVA = "0xE2D580", Offset = "0xE2C980", VA = "0x10E2D580")]
		private void OnTriggerEnter(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x0012DB4C File Offset: 0x0012BD4C
		[Token(Token = "0x600345D")]
		[Address(RVA = "0xE2D650", Offset = "0xE2CA50", VA = "0x10E2D650")]
		private void OnTriggerExit(Collider JMDIGHCKDMP)
		{
			Rigidbody component = JMDIGHCKDMP.GetComponent<Rigidbody>();
			if (component)
			{
				Mover component2 = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
					Transform transform = component.transform;
					float z = Vector3.up.z;
					Quaternion quaternion;
					Vector3 eulerAngles = quaternion.eulerAngles;
				}
			}
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600345E")]
		[Address(RVA = "0xE2C740", Offset = "0xE2BB40", VA = "0x10E2C740")]
		private void MCALMIIFDHP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x0012DBA0 File Offset: 0x0012BDA0
		[Token(Token = "0x600345F")]
		[Address(RVA = "0xE2A390", Offset = "0xE29790", VA = "0x10E2A390")]
		private void CKIDJMBHNMC(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x0012DBD4 File Offset: 0x0012BDD4
		[Token(Token = "0x6003460")]
		[Address(RVA = "0xE2A180", Offset = "0xE29580", VA = "0x10E2A180")]
		private Quaternion CGDELHCNHGO(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003460)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::CGDELHCNHGO(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x0012DBFC File Offset: 0x0012BDFC
		[Token(Token = "0x6003461")]
		[Address(RVA = "0xE2A460", Offset = "0xE29860", VA = "0x10E2A460")]
		private void CKLMPKHCPID(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x0012DC18 File Offset: 0x0012BE18
		[Token(Token = "0x6003462")]
		[Address(RVA = "0xE2C360", Offset = "0xE2B760", VA = "0x10E2C360")]
		private void INMPIMJCCGI(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003463")]
		[Address(RVA = "0xE2CC70", Offset = "0xE2C070", VA = "0x10E2CC70")]
		private void MLKLEABEKOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x0012DC4C File Offset: 0x0012BE4C
		[Token(Token = "0x6003464")]
		[Address(RVA = "0xE2BA70", Offset = "0xE2AE70", VA = "0x10E2BA70")]
		private Quaternion HECJNCMCJBL(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003464)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::HECJNCMCJBL(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x0012DC74 File Offset: 0x0012BE74
		[Token(Token = "0x6003465")]
		[Address(RVA = "0xE2A670", Offset = "0xE29A70", VA = "0x10E2A670")]
		private void DKCIBGDCDPG(Collider JMDIGHCKDMP)
		{
			Rigidbody component = JMDIGHCKDMP.GetComponent<Rigidbody>();
			if (component)
			{
				Mover component2 = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
					Transform transform = component.transform;
					float z = Vector3.up.z;
					Quaternion quaternion;
					Vector3 eulerAngles = quaternion.eulerAngles;
				}
			}
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x0012DCC8 File Offset: 0x0012BEC8
		[Token(Token = "0x6003466")]
		[Address(RVA = "0xE2CB30", Offset = "0xE2BF30", VA = "0x10E2CB30")]
		private Quaternion MHMPIJGGCFB(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003466)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::MHMPIJGGCFB(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x0012DCF0 File Offset: 0x0012BEF0
		[Token(Token = "0x6003467")]
		[Address(RVA = "0xE2B9A0", Offset = "0xE2ADA0", VA = "0x10E2B9A0")]
		private void HDJLPCJIDGB(Collider JMDIGHCKDMP)
		{
			if (JMDIGHCKDMP.GetComponent<Rigidbody>())
			{
				Mover component = JMDIGHCKDMP.GetComponent<Mover>();
				bool flag;
				if (!flag)
				{
					List<Rigidbody> lpkjblhhloj = this.LPKJBLHHLOJ;
				}
			}
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x0012DD24 File Offset: 0x0012BF24
		[Token(Token = "0x6003468")]
		[Address(RVA = "0xE29F00", Offset = "0xE29300", VA = "0x10E29F00")]
		private Quaternion CAONDOKHENL(Quaternion CAMGJLONJDM)
		{
			/*
An exception occurred when decompiling this method (06003468)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.GravityTunnel::CAONDOKHENL(UnityEngine.Quaternion)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_2_0E, call:float32(Mathf::Sign, ldc.r4:float32(0.0))); 	stloc:Quaternion(var_5_18, call:Quaternion(Quaternion::Inverse, ldloc:Quaternion(var_4))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003469")]
		[Address(RVA = "0xE2B1D0", Offset = "0xE2A5D0", VA = "0x10E2B1D0")]
		private void FixedUpdate()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600346A")]
		[Address(RVA = "0xE2BBB0", Offset = "0xE2AFB0", VA = "0x10E2BBB0")]
		private void HGDJALPOLIP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x0012DD4C File Offset: 0x0012BF4C
		[Token(Token = "0x600346B")]
		[Address(RVA = "0xE29C80", Offset = "0xE29080", VA = "0x10E29C80")]
		private void AFBMCMFGCCP(Transform MGILKIAHPDO, Vector3 CPNJGDFGNJF)
		{
			Rigidbody component = MGILKIAHPDO.GetComponent<Rigidbody>();
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600346C")]
		[Address(RVA = "0xE2ACD0", Offset = "0xE2A0D0", VA = "0x10E2ACD0")]
		private void FDIFFIKBDGB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x040008AE RID: 2222
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008AE")]
		private List<Rigidbody> LPKJBLHHLOJ;
	}
}
