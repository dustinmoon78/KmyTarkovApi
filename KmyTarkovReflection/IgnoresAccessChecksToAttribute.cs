// ReSharper disable once CheckNamespace

namespace System.Runtime.CompilerServices
{
    /// <summary>
    ///     .NET knows this attribute by its name, an assembly that has it can use the private members of
    ///     <see cref="AssemblyName" />
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class IgnoresAccessChecksToAttribute : Attribute
    {
        public string AssemblyName { get; }

        public IgnoresAccessChecksToAttribute(string assemblyName)
        {
            AssemblyName = assemblyName;
        }
    }
}
