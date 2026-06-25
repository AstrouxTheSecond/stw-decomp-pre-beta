using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000142 RID: 322
	[Token(Token = "0x2000142")]
	public class SmoothRotation : MonoBehaviour
	{
		// Token: 0x06003868 RID: 14440 RVA: 0x0013949C File Offset: 0x0013769C
		[Token(Token = "0x6003868")]
		[Address(RVA = "0x70E190", Offset = "0x70D590", VA = "0x1070E190")]
		private Quaternion LGBIMOOGBPD(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (06003868)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::LGBIMOOGBPD(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x001394B0 File Offset: 0x001376B0
		[Token(Token = "0x6003869")]
		[Address(RVA = "0x70CCA0", Offset = "0x70C0A0", VA = "0x1070CCA0")]
		private void FCKBMCNEJAP()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x001394C8 File Offset: 0x001376C8
		[Token(Token = "0x600386A")]
		[Address(RVA = "0x70D150", Offset = "0x70C550", VA = "0x1070D150")]
		private void BOLBBNDIDOP()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x00139508 File Offset: 0x00137708
		[Token(Token = "0x600386B")]
		[Address(RVA = "0x70CCA0", Offset = "0x70C0A0", VA = "0x1070CCA0")]
		private void HGNOMHFKPCI()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x00139520 File Offset: 0x00137720
		[Token(Token = "0x600386C")]
		[Address(RVA = "0x70C900", Offset = "0x70BD00", VA = "0x1070C900")]
		private void JBDOGIJHDLI()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x00139538 File Offset: 0x00137738
		[Token(Token = "0x600386D")]
		[Address(RVA = "0x70DB30", Offset = "0x70CF30", VA = "0x1070DB30")]
		private void NOPAOFMJGPJ()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x00139550 File Offset: 0x00137750
		[Token(Token = "0x600386E")]
		[Address(RVA = "0x70DE70", Offset = "0x70D270", VA = "0x1070DE70")]
		private void JIEJILIJLIK()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x0013959C File Offset: 0x0013779C
		[Token(Token = "0x600386F")]
		[Address(RVA = "0x70D150", Offset = "0x70C550", VA = "0x1070D150")]
		private void NGCOGNBHDKC()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x001395DC File Offset: 0x001377DC
		[Token(Token = "0x6003870")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void LJLPNGEDLOK()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x001395FC File Offset: 0x001377FC
		[Token(Token = "0x6003871")]
		[Address(RVA = "0x70CCA0", Offset = "0x70C0A0", VA = "0x1070CCA0")]
		private void PNDCOEOFMOF()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x00139614 File Offset: 0x00137814
		[Token(Token = "0x6003872")]
		[Address(RVA = "0x70D650", Offset = "0x70CA50", VA = "0x1070D650")]
		private void EMKBKGNKLJB()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x00139660 File Offset: 0x00137860
		[Token(Token = "0x6003873")]
		[Address(RVA = "0x70E7C0", Offset = "0x70DBC0", VA = "0x1070E7C0")]
		private Quaternion MIPEPFLIGAN(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (06003873)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::MIPEPFLIGAN(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x00139674 File Offset: 0x00137874
		[Token(Token = "0x6003874")]
		[Address(RVA = "0x70C920", Offset = "0x70BD20", VA = "0x1070C920")]
		private void IAHHLAONCHP()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x0013968C File Offset: 0x0013788C
		[Token(Token = "0x6003875")]
		[Address(RVA = "0x70D380", Offset = "0x70C780", VA = "0x1070D380")]
		private void LEAMNHMCNHB()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x001396CC File Offset: 0x001378CC
		[Token(Token = "0x6003876")]
		[Address(RVA = "0x70EB70", Offset = "0x70DF70", VA = "0x1070EB70")]
		private Quaternion OBBFJJFOBGG(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (06003876)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::OBBFJJFOBGG(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x001396E0 File Offset: 0x001378E0
		[Token(Token = "0x6003877")]
		[Address(RVA = "0x70CCA0", Offset = "0x70C0A0", VA = "0x1070CCA0")]
		private void KPDENFKBMPN()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x001396F8 File Offset: 0x001378F8
		[Token(Token = "0x6003878")]
		[Address(RVA = "0x70D2A0", Offset = "0x70C6A0", VA = "0x1070D2A0")]
		private void DFODEBIKDDB()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x00139710 File Offset: 0x00137910
		[Token(Token = "0x6003879")]
		[Address(RVA = "0x70D2C0", Offset = "0x70C6C0", VA = "0x1070D2C0")]
		private void DFPPOALODOH()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x0013975C File Offset: 0x0013795C
		[Token(Token = "0x600387A")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void EDGPGGLMHAP()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x00139774 File Offset: 0x00137974
		[Token(Token = "0x600387B")]
		[Address(RVA = "0x70D410", Offset = "0x70C810", VA = "0x1070D410")]
		private Quaternion DPMKLFAACNK(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (0600387B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::DPMKLFAACNK(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x00139788 File Offset: 0x00137988
		[Token(Token = "0x600387C")]
		[Address(RVA = "0x70D150", Offset = "0x70C550", VA = "0x1070D150")]
		private void HLFGKOENJAI()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x001397C8 File Offset: 0x001379C8
		[Token(Token = "0x600387D")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void ECIEEAMKBMJ()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x001397E8 File Offset: 0x001379E8
		[Token(Token = "0x600387E")]
		[Address(RVA = "0x70CD80", Offset = "0x70C180", VA = "0x1070CD80")]
		private void BGGKHOIFLKG()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x00139834 File Offset: 0x00137A34
		[Token(Token = "0x600387F")]
		[Address(RVA = "0x70C920", Offset = "0x70BD20", VA = "0x1070C920")]
		private void CNPPCMBAHPD()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x0013984C File Offset: 0x00137A4C
		[Token(Token = "0x6003880")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void PNIBALHANDM()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x0013986C File Offset: 0x00137A6C
		[Token(Token = "0x6003881")]
		[Address(RVA = "0x70E950", Offset = "0x70DD50", VA = "0x1070E950")]
		private void PGNIHDKNOLG()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x001398AC File Offset: 0x00137AAC
		[Token(Token = "0x6003882")]
		[Address(RVA = "0x70DF30", Offset = "0x70D330", VA = "0x1070DF30")]
		private void JMPBHBJCFIL()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x001398F8 File Offset: 0x00137AF8
		[Token(Token = "0x6003883")]
		[Address(RVA = "0x70CE40", Offset = "0x70C240", VA = "0x1070CE40")]
		private Quaternion BHKIPCBKPIC(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (06003883)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::BHKIPCBKPIC(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x0013990C File Offset: 0x00137B0C
		[Token(Token = "0x6003884")]
		[Address(RVA = "0x70E4B0", Offset = "0x70D8B0", VA = "0x1070E4B0")]
		private void MCEDADAAKGI()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x00139958 File Offset: 0x00137B58
		[Token(Token = "0x6003885")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void IGICKBIEGOL()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x00139978 File Offset: 0x00137B78
		[Token(Token = "0x6003886")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void HNKPAEBNNHB()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x00139990 File Offset: 0x00137B90
		[Token(Token = "0x6003887")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void GMBKBOBPLKL()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x001399B0 File Offset: 0x00137BB0
		[Token(Token = "0x6003888")]
		[Address(RVA = "0x70CCC0", Offset = "0x70C0C0", VA = "0x1070CCC0")]
		private void BFNCDFDGDLA()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x001399FC File Offset: 0x00137BFC
		[Token(Token = "0x6003889")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void PMLFDCIOEAC()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x00139A1C File Offset: 0x00137C1C
		[Token(Token = "0x600388A")]
		[Address(RVA = "0x70C840", Offset = "0x70BC40", VA = "0x1070C840")]
		private void AHDEMJNOKLA()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x00139A68 File Offset: 0x00137C68
		[Token(Token = "0x600388B")]
		[Address(RVA = "0x70F140", Offset = "0x70E540", VA = "0x1070F140")]
		public SmoothRotation()
		{
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x00139A80 File Offset: 0x00137C80
		[Token(Token = "0x600388C")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void IEGIFENALGE()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x00139AA0 File Offset: 0x00137CA0
		[Token(Token = "0x600388D")]
		[Address(RVA = "0x70DB50", Offset = "0x70CF50", VA = "0x1070DB50")]
		private Quaternion IEFLDEDBNBB(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (0600388D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::IEFLDEDBNBB(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x00139AB4 File Offset: 0x00137CB4
		[Token(Token = "0x600388E")]
		[Address(RVA = "0x70CFD0", Offset = "0x70C3D0", VA = "0x1070CFD0")]
		private void BHLMIACLFKG()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x00139B00 File Offset: 0x00137D00
		[Token(Token = "0x600388F")]
		[Address(RVA = "0x70EDC0", Offset = "0x70E1C0", VA = "0x1070EDC0")]
		private void PFMMKKCJPAH()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			if (this.extrapolateRotation)
			{
			}
			float deltaTime = Time.deltaTime;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x00139B40 File Offset: 0x00137D40
		[Token(Token = "0x6003890")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void MHEALECLJDI()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x00139B60 File Offset: 0x00137D60
		[Token(Token = "0x6003891")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void ANNNNOCHDEE()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x00139B80 File Offset: 0x00137D80
		[Token(Token = "0x6003892")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void ODCANMEMOJC()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x00139BA0 File Offset: 0x00137DA0
		[Token(Token = "0x6003893")]
		[Address(RVA = "0x70D380", Offset = "0x70C780", VA = "0x1070D380")]
		private void DOABEPIGJOA()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x00139BE0 File Offset: 0x00137DE0
		[Token(Token = "0x6003894")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void NBGKLMCNHGO()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x00139BF8 File Offset: 0x00137DF8
		[Token(Token = "0x6003895")]
		[Address(RVA = "0x70EF90", Offset = "0x70E390", VA = "0x1070EF90")]
		private Quaternion PIPHDOHBIIH(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (06003895)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::PIPHDOHBIIH(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x00139C0C File Offset: 0x00137E0C
		[Token(Token = "0x6003896")]
		[Address(RVA = "0x70C920", Offset = "0x70BD20", VA = "0x1070C920")]
		private void AKPFHCBFDMC()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00139C24 File Offset: 0x00137E24
		[Token(Token = "0x6003897")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void JPGNOKDEJCE()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00139C44 File Offset: 0x00137E44
		[Token(Token = "0x6003898")]
		[Address(RVA = "0x70D8A0", Offset = "0x70CCA0", VA = "0x1070D8A0")]
		private void GFECPJPEFEA()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			if (this.extrapolateRotation)
			{
			}
			float deltaTime = Time.deltaTime;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00139C84 File Offset: 0x00137E84
		[Token(Token = "0x6003899")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void HKKDEJLIADL()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00139CA4 File Offset: 0x00137EA4
		[Token(Token = "0x600389A")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void PIIMEJPEMEC()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00139CC4 File Offset: 0x00137EC4
		[Token(Token = "0x600389B")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void ResetCurrentRotation()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00139CE4 File Offset: 0x00137EE4
		[Token(Token = "0x600389C")]
		[Address(RVA = "0x70DFF0", Offset = "0x70D3F0", VA = "0x1070DFF0")]
		private void KLJMIGAMEPO()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00139D30 File Offset: 0x00137F30
		[Token(Token = "0x600389D")]
		[Address(RVA = "0x70DB30", Offset = "0x70CF30", VA = "0x1070DB30")]
		private void ODPCHDMEINM()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x00139D48 File Offset: 0x00137F48
		[Token(Token = "0x600389E")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void BDIDMIBGPCK()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00139D68 File Offset: 0x00137F68
		[Token(Token = "0x600389F")]
		[Address(RVA = "0x70D1E0", Offset = "0x70C5E0", VA = "0x1070D1E0")]
		private void DFDHAABLJBM()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00139DB4 File Offset: 0x00137FB4
		[Token(Token = "0x60038A0")]
		[Address(RVA = "0x70C980", Offset = "0x70BD80", VA = "0x1070C980")]
		private void APLBBOKDEEN()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				Quaternion bicpbpijdhd = this.BICPBPIJDHD;
				Quaternion rotation = this.target.rotation;
				float num = this.smoothSpeed;
				Quaternion x = bicpbpijdhd;
				rotation.x = x;
				Transform melmjjadpfg = this.MELMJJADPFG;
			}
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00139DFC File Offset: 0x00137FFC
		[Token(Token = "0x60038A1")]
		[Address(RVA = "0x70DB30", Offset = "0x70CF30", VA = "0x1070DB30")]
		private void HFBFIHFCCLK()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x00139E14 File Offset: 0x00138014
		[Token(Token = "0x60038A2")]
		[Address(RVA = "0x70D5C0", Offset = "0x70C9C0", VA = "0x1070D5C0")]
		private void EJDLDINJCLK()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.LateUpdate)
			{
				Quaternion bicpbpijdhd = this.BICPBPIJDHD;
				Quaternion rotation = this.target.rotation;
				float num = this.smoothSpeed;
				Quaternion x = bicpbpijdhd;
				rotation.x = x;
				Transform melmjjadpfg = this.MELMJJADPFG;
			}
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00139E5C File Offset: 0x0013805C
		[Token(Token = "0x60038A3")]
		[Address(RVA = "0x70CAD0", Offset = "0x70BED0", VA = "0x1070CAD0")]
		private void BABEGKLMEAL()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			if (this.extrapolateRotation)
			{
			}
			float deltaTime = Time.deltaTime;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00139E9C File Offset: 0x0013809C
		[Token(Token = "0x60038A4")]
		[Address(RVA = "0x70DA70", Offset = "0x70CE70", VA = "0x1070DA70")]
		private void HEAOMMHNKCB()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00139EE8 File Offset: 0x001380E8
		[Token(Token = "0x60038A5")]
		[Address(RVA = "0x70E950", Offset = "0x70DD50", VA = "0x1070E950")]
		private void MJBKGAPKENG()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x00139F28 File Offset: 0x00138128
		[Token(Token = "0x60038A6")]
		[Address(RVA = "0x70E170", Offset = "0x70D570", VA = "0x1070E170")]
		private void LEJIMLDKLMB()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.LateUpdate)
			{
				return;
			}
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00139F40 File Offset: 0x00138140
		[Token(Token = "0x60038A7")]
		[Address(RVA = "0x70CCA0", Offset = "0x70C0A0", VA = "0x1070CCA0")]
		private void BBOPMLOBBCO()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x00139F58 File Offset: 0x00138158
		[Token(Token = "0x60038A8")]
		[Address(RVA = "0x70E9E0", Offset = "0x70DDE0", VA = "0x1070E9E0")]
		private Quaternion NLBJDDFNHKP(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (060038A8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::NLBJDDFNHKP(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00139F6C File Offset: 0x0013816C
		[Token(Token = "0x60038A9")]
		[Address(RVA = "0x70D090", Offset = "0x70C490", VA = "0x1070D090")]
		private void BHMMCJKBJFC()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00139FB8 File Offset: 0x001381B8
		[Token(Token = "0x60038AA")]
		[Address(RVA = "0x70CA10", Offset = "0x70BE10", VA = "0x1070CA10")]
		private void Awake()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x0013A004 File Offset: 0x00138204
		[Token(Token = "0x60038AB")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void CAOFKJACDKC()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x0013A024 File Offset: 0x00138224
		[Token(Token = "0x60038AC")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void GLNANMJHPIH()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x0013A044 File Offset: 0x00138244
		[Token(Token = "0x60038AD")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void OnEnable()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x0013A064 File Offset: 0x00138264
		[Token(Token = "0x60038AE")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void PJJBGGOAFLI()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x0013A07C File Offset: 0x0013827C
		[Token(Token = "0x60038AF")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void JPLGADAFKMO()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x0013A094 File Offset: 0x00138294
		[Token(Token = "0x60038B0")]
		[Address(RVA = "0x70C900", Offset = "0x70BD00", VA = "0x1070C900")]
		private void LDDKEIMBPDL()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x0013A0AC File Offset: 0x001382AC
		[Token(Token = "0x60038B1")]
		[Address(RVA = "0x70D710", Offset = "0x70CB10", VA = "0x1070D710")]
		private Quaternion FIANMNMKKHC(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (060038B1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::FIANMNMKKHC(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x0013A0C0 File Offset: 0x001382C0
		[Token(Token = "0x60038B2")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void EJJBFFFDDNM()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x0013A0E0 File Offset: 0x001382E0
		[Token(Token = "0x60038B3")]
		[Address(RVA = "0x70E0B0", Offset = "0x70D4B0", VA = "0x1070E0B0")]
		private void KNMBPIFIBMO()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x0013A12C File Offset: 0x0013832C
		[Token(Token = "0x60038B4")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void GGOBOFIJDND()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x0013A14C File Offset: 0x0013834C
		[Token(Token = "0x60038B5")]
		[Address(RVA = "0x70E320", Offset = "0x70D720", VA = "0x1070E320")]
		private Quaternion LMLKPMBAOGB(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (060038B5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::LMLKPMBAOGB(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x0013A160 File Offset: 0x00138360
		[Token(Token = "0x60038B6")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void CMBKLJAAJED()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x0013A180 File Offset: 0x00138380
		[Token(Token = "0x60038B7")]
		[Address(RVA = "0x70C900", Offset = "0x70BD00", VA = "0x1070C900")]
		private void EBJCBNKLDBP()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x0013A198 File Offset: 0x00138398
		[Token(Token = "0x60038B8")]
		[Address(RVA = "0x70DCE0", Offset = "0x70D0E0", VA = "0x1070DCE0")]
		private Quaternion IEPDENKOKLB(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (060038B8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::IEPDENKOKLB(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x0013A1AC File Offset: 0x001383AC
		[Token(Token = "0x60038B9")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void LateUpdate()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x0013A1C4 File Offset: 0x001383C4
		[Token(Token = "0x60038BA")]
		[Address(RVA = "0x70E570", Offset = "0x70D970", VA = "0x1070E570")]
		private void MEIFLNDOMDF()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x0013A210 File Offset: 0x00138410
		[Token(Token = "0x60038BB")]
		[Address(RVA = "0x70C900", Offset = "0x70BD00", VA = "0x1070C900")]
		private void FMHIPLNLOJH()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x0013A228 File Offset: 0x00138428
		[Token(Token = "0x60038BC")]
		[Address(RVA = "0x70F120", Offset = "0x70E520", VA = "0x1070F120")]
		private void Update()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.LateUpdate)
			{
				return;
			}
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x0013A240 File Offset: 0x00138440
		[Token(Token = "0x60038BD")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void LFJBAEFFGMJ()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x0013A260 File Offset: 0x00138460
		[Token(Token = "0x60038BE")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void MLIEKBMIGNC()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x0013A278 File Offset: 0x00138478
		[Token(Token = "0x60038BF")]
		[Address(RVA = "0x70ED00", Offset = "0x70E100", VA = "0x1070ED00")]
		private void PCDGKLFLPNG()
		{
			Transform transform = this.target;
			bool flag;
			if (flag)
			{
				Transform parent = base.transform.parent;
				this.target = parent;
			}
			Transform transform2 = base.transform;
			this.MELMJJADPFG = transform2;
			Quaternion rotation = base.transform.rotation;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x0013A2C4 File Offset: 0x001384C4
		[Token(Token = "0x60038C0")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		private void BFAKFEHBNNE()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x0013A2E4 File Offset: 0x001384E4
		[Token(Token = "0x60038C1")]
		[Address(RVA = "0x70D2A0", Offset = "0x70C6A0", VA = "0x1070D2A0")]
		private void OOMIDGOKOHD()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x0013A2FC File Offset: 0x001384FC
		[Token(Token = "0x60038C2")]
		[Address(RVA = "0x70D5A0", Offset = "0x70C9A0", VA = "0x1070D5A0")]
		private void NBLIHAGPIIO()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x0013A314 File Offset: 0x00138514
		[Token(Token = "0x60038C3")]
		[Address(RVA = "0x70C940", Offset = "0x70BD40", VA = "0x1070C940")]
		public void HEENAAOIAGL()
		{
			Quaternion rotation = this.target.rotation;
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x0013A334 File Offset: 0x00138534
		[Token(Token = "0x60038C4")]
		[Address(RVA = "0x70C900", Offset = "0x70BD00", VA = "0x1070C900")]
		private void AKNPDEOFLOP()
		{
			if (this.updateType != SmoothRotation.INMAAKAIPGJ.Update)
			{
				return;
			}
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x0013A34C File Offset: 0x0013854C
		[Token(Token = "0x60038C5")]
		[Address(RVA = "0x70E630", Offset = "0x70DA30", VA = "0x1070E630")]
		private Quaternion MHHCJFLJPAN(Quaternion NNAHPAIGBPJ, Quaternion HMMHLBPBMLP, float EMHKALNEMMM)
		{
			/*
An exception occurred when decompiling this method (060038C5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Quaternion CMF.SmoothRotation::MHHCJFLJPAN(UnityEngine.Quaternion,UnityEngine.Quaternion,System.Single)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_4_05, callgetter:float32(Time::get_deltaTime)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x0013A360 File Offset: 0x00138560
		[Token(Token = "0x60038C6")]
		[Address(RVA = "0x70D380", Offset = "0x70C780", VA = "0x1070D380")]
		private void ELFNEJKLNDP()
		{
			Quaternion bicpbpijdhd = this.BICPBPIJDHD;
			Quaternion rotation = this.target.rotation;
			float num = this.smoothSpeed;
			Quaternion x = bicpbpijdhd;
			rotation.x = x;
			Transform melmjjadpfg = this.MELMJJADPFG;
		}

		// Token: 0x04000902 RID: 2306
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000902")]
		public Transform target;

		// Token: 0x04000903 RID: 2307
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000903")]
		private Transform MELMJJADPFG;

		// Token: 0x04000904 RID: 2308
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000904")]
		private Quaternion BICPBPIJDHD;

		// Token: 0x04000905 RID: 2309
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000905")]
		public float smoothSpeed = 20f;

		// Token: 0x04000906 RID: 2310
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000906")]
		public bool extrapolateRotation;

		// Token: 0x04000907 RID: 2311
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000907")]
		public SmoothRotation.INMAAKAIPGJ updateType;

		// Token: 0x02000143 RID: 323
		[Token(Token = "0x2000143")]
		public enum INMAAKAIPGJ
		{
			// Token: 0x04000909 RID: 2313
			[Token(Token = "0x4000909")]
			Update,
			// Token: 0x0400090A RID: 2314
			[Token(Token = "0x400090A")]
			LateUpdate
		}
	}
}
