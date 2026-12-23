using UnityEngine;

public abstract class DatabaseAsset : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string nameID;
    [SerializeField] private string displayName;
    [SerializeField] private BasicSeed rngOverride;
    public abstract string pathName{ get;}
    public int ID { get; set; }
    public string NameID => pathName + nameID;

    public string DisplayName =>
        string.IsNullOrWhiteSpace(displayName)
            ? nameID
            : displayName;
    public int GetObjectSeed()
    {
        if (rngOverride != null)
        {
            return rngOverride.seed;
        }

        return GameRandomness.StableHash(nameID);
    }
    public virtual void Initialize()
    {
    }
}