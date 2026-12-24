"""Make a KmyTarkovApi asset bundle built for SPT 4.1 (Mono) loadable in SPT 5.0 (IL2CPP).

Unity looks up the class of a component by assembly, namespace and name. In an IL2CPP game there is no
KmyTarkovConfiguration.dll to look into: the plugin injects its classes at runtime, and they are only found through
an assembly the game has. So this script changes the assembly name of the plugin's MonoScripts to Assembly-CSharp.
Everything else in the bundle stays as it is.

Needs:  pip install UnityPy
Usage:  python tools/convert-bundle.py <4.1 bundle> <output bundle>
"""
import sys

import UnityPy

OLD_ASSEMBLIES = ("KmyTarkovConfiguration", "KmyTarkovConfiguration.dll")
NEW_ASSEMBLY = "Assembly-CSharp"


def scripts(env):
    return [obj for obj in env.objects if obj.type.name == "MonoScript"]


def main(source, target):
    env = UnityPy.load(source)
    changed = []

    for obj in scripts(env):
        tree = obj.read_typetree()

        if tree["m_AssemblyName"] not in OLD_ASSEMBLIES:
            continue

        tree["m_AssemblyName"] = NEW_ASSEMBLY
        obj.save_typetree(tree)
        changed.append(f"{tree['m_Namespace']}.{tree['m_ClassName']}")

    if not changed:
        sys.exit(f"{source} has no scripts of {OLD_ASSEMBLIES[0]}, is it converted already?")

    before = {obj.path_id: obj.type.name for obj in env.objects}
    data = env.file.save(packer="lz4")

    # read the result back before it replaces anything
    result = UnityPy.load(data)
    assert {obj.path_id: obj.type.name for obj in result.objects} == before, "objects got lost"
    assert not any(obj.read_typetree()["m_AssemblyName"] in OLD_ASSEMBLIES for obj in scripts(result))

    with open(target, "wb") as file:
        file.write(data)

    print(f"{len(changed)} scripts now belong to {NEW_ASSEMBLY}:")
    print("\n".join(f"  {name}" for name in sorted(changed)))


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)

    main(sys.argv[1], sys.argv[2])
