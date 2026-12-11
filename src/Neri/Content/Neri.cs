using Neri.Common;
using ReLogic.Content;
using Terraria.DataStructures;

namespace Neri.Content;

public sealed class NeriHatHatDrawLayer : PlayerDrawLayer
{
    private static Asset<Texture2D> _texture;

    /// <inheritdoc/> 
    public override void Load()
    {
        base.Load();

        if (Main.dedServ)
        {
            return;
        }

        _texture = Mod.Assets.Request<Texture2D>("Content/NeriHatItem_Hat");
    }

    /// <inheritdoc/> 
    public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);

    /// <inheritdoc/> 
    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
    {
        var configuration = ModContent.GetInstance<ClientSideConfiguration>();

        if (!configuration.EnableHat)
        {
            return false;
        }
        
        var player = drawInfo.drawPlayer;
        var modPlayer = player.GetModPlayer<NeriHatPlayer>();

        return modPlayer.Enabled;
    }

    /// <inheritdoc/> 
    protected override void Draw(ref PlayerDrawSet drawInfo)
    {
        var texture = _texture.Value;

        var player = drawInfo.drawPlayer;
        
        var offset = new Vector2
        (
            (int)(drawInfo.Position.X + player.width / 2f - player.bodyFrame.Width / 2f - Main.screenPosition.X),
            (int)(drawInfo.Position.Y + player.height - player.bodyFrame.Height + 4f - Main.screenPosition.Y)
        );

        var position = player.headPosition + drawInfo.headVect + offset;

        var data = new DrawData
        (
            texture,
            position,
            player.bodyFrame,
            drawInfo.colorArmorHead,
            player.headRotation,
            drawInfo.headVect,
            1f,
            drawInfo.playerEffect,
            0
        )
        {
            shader = drawInfo.cHead
        };
        
        drawInfo.DrawDataCache.Add(data);
    }
}

public sealed class NeriHatHairDrawLayer : PlayerDrawLayer
{
    private static Asset<Texture2D> _texture;

    /// <inheritdoc/> 
    public override void Load()
    {
        base.Load();

        if (Main.dedServ)
        {
            return;
        }

        _texture = Mod.Assets.Request<Texture2D>("Content/NeriHatItem_Hair");
    }
    
    /// <inheritdoc/> 
    public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Head);

    /// <inheritdoc/> 
    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
    {
        var player = drawInfo.drawPlayer;
        var modPlayer = player.GetModPlayer<NeriHatPlayer>();

        return modPlayer.Enabled;
    }
    
    /// <inheritdoc/> 
    protected override void Draw(ref PlayerDrawSet drawInfo)
    {
        var texture =_texture.Value;

        var player = drawInfo.drawPlayer;

        var offset = new Vector2(-player.bodyFrame.Width / 2 + player.width / 2, player.height - player.bodyFrame.Height + 4);

        var position = (drawInfo.Position - Main.screenPosition + offset).Floor() + player.headPosition + drawInfo.headVect;

        if (drawInfo.playerEffect == SpriteEffects.FlipVertically)
        {
            position.Y += player.bodyFrame.Height - drawInfo.hairFrontFrame.Height;
        }

        var data = new DrawData
        (
            texture,
            position,
            drawInfo.hairFrontFrame,
            drawInfo.colorArmorHead,
            player.headRotation,
            drawInfo.headVect,
            1f,
            drawInfo.playerEffect
        )
        {
            shader = drawInfo.cHead
        };

        drawInfo.DrawDataCache.Add(data);
    }
}

public sealed class NeriHatPlayer : ModPlayer
{
    /// <summary>
    ///     Gets or sets a value indicating whether the Neri vanity set is equipped.
    /// </summary>
    /// <value>
    ///     <see langword="true"/> if the Neri vanity set is equipped; otherwise, <see langword="false"/>.
    /// </value>
    public bool Enabled { get; set; }

    /// <inheritdoc/> 
    public override void ResetEffects()
    {
        base.ResetEffects();

        Enabled = false;
    }

    /// <inheritdoc/> 
    public override void FrameEffects()
    {
        base.FrameEffects();

        if (!Enabled)
        {
            return;
        }
        
        var item = ModContent.GetInstance<NeriHatItem>();
        
        Player.head = EquipLoader.GetEquipSlot(Mod, item.Name, EquipType.Head);
        Player.body = EquipLoader.GetEquipSlot(Mod, item.Name, EquipType.Body);
        Player.legs = EquipLoader.GetEquipSlot(Mod, item.Name, EquipType.Legs);
    }
}

public sealed class NeriHatItem : ModItem
{
    /// <inheritdoc/> 
    public override void Load()
    {
        base.Load();
        
        if (Main.netMode == NetmodeID.Server)
        {
            return;
        }

        EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Head}", EquipType.Head, this);
        EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Body}", EquipType.Body, this);
        EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Legs}", EquipType.Legs, this);
    }

    /// <inheritdoc/> 
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        
        if (Main.netMode == NetmodeID.Server)
        {
            return;
        }
        
        var head = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        var body = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        var legs = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        
        ArmorIDs.Head.Sets.DrawHead[head] = false;
        
        ArmorIDs.Body.Sets.HidesTopSkin[body] = true;
        ArmorIDs.Body.Sets.HidesArms[body] = true;
        
        ArmorIDs.Legs.Sets.HidesBottomSkin[legs] = true;
    }

    /// <inheritdoc/> 
    public override void SetDefaults()
    {
        base.SetDefaults();
        
        Item.hasVanityEffects = true;

        Item.accessory = true;

        Item.width = 24;
        Item.height = 14;
    }

    /// <inheritdoc/> 
    public override void UpdateVanity(Player player)
    {
        base.UpdateVanity(player);
        
        player.GetModPlayer<NeriHatPlayer>().Enabled = true;
    }
    
    /// <inheritdoc/> 
    public override void UpdateAccessory(Player player, bool hideVisual)
    { 
        base.UpdateAccessory(player, hideVisual);

        player.GetModPlayer<NeriHatPlayer>().Enabled = !hideVisual;
    }

    /// <inheritdoc/> 
    public override void AddRecipes()
    {
        base.AddRecipes();

        CreateRecipe()
            .AddIngredient(ItemID.BlackThread, 3)
            .AddIngredient(ItemID.Silk, 10)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}