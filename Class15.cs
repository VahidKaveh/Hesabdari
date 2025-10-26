using System;
using System.Reflection;
using System.Runtime.CompilerServices;

internal class Class15
{
    internal static Module module_0;

    static Class15()
    {
        Class16.AhRyqQNzr6TmT();
        module_0 = typeof(Class15).Assembly.ManifestModule;
    }

    public Class15()
    {
        Class16.AhRyqQNzr6TmT();
    }

    internal static void fUdyqQNNAwYrG(int typemdt)
    {
        Type type = module_0.ResolveType(0x2000000 + typemdt);
        foreach (FieldInfo info in type.GetFields())
        {
            MethodInfo method = (MethodInfo) module_0.ResolveMethod(info.MetadataToken + 0x6000000);
            info.SetValue(null, (MulticastDelegate) Delegate.CreateDelegate(type, method));
        }
    }

    internal delegate void Delegate0(object o);
}

