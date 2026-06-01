.assembly extern netstandard {}
.assembly extern BepInEx {}
.assembly extern 'Assembly-CSharp' {}
.assembly extern '0Harmony' {}

.assembly 'baer1.ModdedBypass.Min' {}
.module baer1.ModdedBypass.Min.dll

  .class public A extends [BepInEx]BepInEx.BaseUnityPlugin
  {
    .custom instance void [BepInEx]BepInEx.BepInPlugin::.ctor(string, string, string) = (
        01 00
     // ?? ??
        16  62 61 65 72 31 2E 4D 6F 64 64 65 64 42 79 70 61 73 73 2E 4D 69 6E
     // 22:"b  a  e  r  1  .  M  o  d  d  e  d  B  y  p  a  s  s  .  M  i  n"
        12  4C 65 74 68 61 6C 4D 6F 64 64 65 64 42 79 70 61 73 73
     // 18:"L  e  t  h  a  l  M  o  d  d  e  d  B  y  p  a  s  s"
        03  30 2E 30
     // 03:"0  .  0"
        00 00 )
     // ?? ??

    .method private instance void Awake () cil managed 
    {
	ldstr "baer1.ModdedBypass.Min"
	newobj instance void ['0Harmony']HarmonyLib.Harmony::.ctor(string)
	call instance void ['0Harmony']HarmonyLib.Harmony::PatchAll()
	ret
    } // end of method A::Awake

  } // end of class A

  .class private B extends [netstandard]System.Object
  {
    .custom instance void ['0Harmony']HarmonyLib.HarmonyPatch::.ctor(class [mscorlib]System.Type, string) = (
		01 00
     // ?? ??
        1C  4D 6F 64 64 65 64 43 68 65 63 6B 2C 20
     // 28:"M  o  d  d  e  d  C  h  e  c  k  ,
		    41 73 73 65 6D 62 6C 79 2D 43 53 68 61 72 70
         // A  s  s  e  m  b  l  y  -  C  S  h  a  r  p"
		0E  47 65 74 4D 6F 64 64 65 64 53 74 61 74 65 
     // 14:"G  e  t  M  o  d  d  e  d  S  t  a  t  e"
        00 00 )
     // ?? ??


    .method private static bool Prefix (valuetype ['Assembly-CSharp']ModdedState& __result) cil managed 
    {
	ldarg.0 
	ldc.i4.1 
	stind.i4 
	ldc.i4.0 
    ret 
    } // end of method B::Prefix

  } // end of class B

