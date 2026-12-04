# Boss Masks

When creating a custom boss opponent, you may feel the urge to change what mask Leshy adorns during the fight.
Fortunately, the API's got you covered.

## Changing an Existing Mask
This allows you to change a mask already added to Inscyrption. Can be any Vanilla masks or one someone else has added.

```csharp
MaskManager.Override("guid", "nameOfNewMask", LeshyAnimationController.Mask.Angler, "pathToTexture");
```
This example shows changing the mask the Angler uses to have a custom texture we are using.

NOTE: This also changes the model so we can use a texture without the fuss of UV mapping the Anglers actual mask.
If you still want to use the Anglers model then use `.SetModelType(MaskManager.ModelType.Angler)`

## Adding a Random Mask
If you want to add a new mask that will be randomly chosen when Leshy goes to put on a mask use this.
```csharp
MaskManager.AddRandom("guid", "nameOfNewMask", LeshyAnimationController.Mask.Prospector, "pathToTexture");
```
This example shows adding a new mask that when going to the Prospector boss fight, Leshy will choose between the default Prospector mask and this new one.

You can add as many random masks as you want. There is no limit.

## Adding a Custom Mask

```csharp
MaskManager.Add("guid", "nameOfNewMask", "pathToTexture");
```

## Adding a Custom Model

```csharp
ResourceLookup resourceLookup = new ResourceLookup();
resourceLookup.FromAssetBundle("pathToAssetBundle", "prefabNameInsideBundle");
MaskManager.ModelType modelType = MaskManager.RegisterPrefab("guid", "nameOfModel", resourceLookup);

var mask = MaskManager.Add("guid", "nameOfMask");
mask.SetModelType(modelType);
```

## Putting on a Mask
This will tell Leshy to push a mask on his face.

Useful for when you have your own boss sequence and you want to tell Leshy to put on your new mask!

```csharp
LeshyAnimationController.Instance.PutOnMask(LeshyAnimationController.Mask.Woodcarver, false);
```

## Adding Custom Mask Behaviour

```csharp
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        MyCustomMask.Setup();        
    }
}
```

```csharp
public class MyCustomMask : MaskBehaviour
{
    public static LeshyAnimationController.Mask ID;
    
    public static void Setup()
    {
        var mask = MaskManager.Add("guid", "nameOfNewMask", "pathToTexture");
        mask.SetMaskBehaviour(typeof(MyCustomMask));
        ID = mask.ID;
    }
}
```