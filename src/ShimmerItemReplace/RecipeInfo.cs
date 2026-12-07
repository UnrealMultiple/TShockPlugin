using System;
using Newtonsoft.Json;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace ShimmerItemReplace;

public class RecipeInfo
{
	[JsonProperty("进度值")]
	public byte progress;

	[JsonProperty("合成物品")]
	public ItemInfo createItem = new ItemInfo();

	[JsonProperty("合成材料")]
	public ItemInfo[] requiredItems = Array.Empty<ItemInfo>();

	[JsonProperty("需要猩红")]
	public bool crimson;

	[JsonProperty("需要腐化")]
	public bool corruption;

	[JsonProperty("需要工作台")]
	public int requiredTile = -1;

	public RecipeInfo()
	{
	}

	public RecipeInfo(byte progress, ItemInfo createItem, ItemInfo[] requiredItems, int requiredTile, bool crimson, bool corruption)
	{
		this.progress = progress;
		this.createItem = createItem;
		this.requiredItems = requiredItems ?? Array.Empty<ItemInfo>();
		this.requiredTile = requiredTile;
		this.crimson = crimson;
		this.corruption = corruption;
	}

	private void AddRecipe()
	{
		if (Recipe.numRecipes >= Recipe.maxRecipes)
		{
			return;
		}
		// 添加配方只需要写入 Recipe.currentRecipe，随后由 ApplyRecipes 统一刷新派生表。
		// 注意：服务端绝对不能调用 Recipe.UpdateRecipeList()，那是客户端 GUI 专用逻辑，
		// 在服务端调用会越界写导致 "*** stack smashing detected ***" 直接崩服。
		ShimmerItemReplace.BeginAddingRecipe();
		ShimmerItemReplace.RecordCrafted(createItem.type);
		ChangeRecipe(Recipe.currentRecipe);
		Recipe.AddRecipe();
	}

	private void ModifyRecipe(int decraftingRecipeIndex)
	{
		if (decraftingRecipeIndex < 0 || decraftingRecipeIndex >= Recipe.numRecipes)
		{
			return;
		}
		ShimmerItemReplace.BackupRecipe(decraftingRecipeIndex);
		ShimmerItemReplace.RecordCrafted(createItem.type);
		Recipe val = Main.recipe[decraftingRecipeIndex];
		ChangeRecipe(val);
		for (int i = Math.Min(Recipe.maxRequirements, requiredItems.Length); i < Recipe.maxRequirements; i++)
		{
			if (val.requiredItem[i].type != 0)
			{
				val.requiredItem[i] = new Item();
			}
		}
	}

	public void UpdateRecipe()
	{
		int num = ShimmerTransforms.GetDecraftingRecipeIndex((ItemID.Sets.ShimmerCountsAsItem[createItem.type] != -1) ? ItemID.Sets.ShimmerCountsAsItem[createItem.type] : createItem.type);
		if (num == -1)
		{
			AddRecipe();
			return;
		}
		bool flag = false;
		if (crimson)
		{
			num = ItemID.Sets.IsCraftedCrimson[createItem.type];
			if (num == -1)
			{
				AddRecipe();
				flag = true;
			}
		}
		if (corruption)
		{
			num = ItemID.Sets.IsCraftedCorruption[createItem.type];
			if (num == -1 && !flag)
			{
				AddRecipe();
				flag = true;
			}
		}
		if (!flag)
		{
			ModifyRecipe(num);
		}
	}

	private void ChangeRecipe(Recipe recipe)
	{
		recipe.createItem.SetDefaults(createItem.type, null);
		recipe.createItem.stack = createItem.stack;
		for (int i = 0; i < Math.Min(Recipe.maxRequirements, requiredItems.Length); i++)
		{
			recipe.requiredItem[i].SetDefaults(requiredItems[i].type, null);
			recipe.requiredItem[i].stack = requiredItems[i].stack;
		}
		recipe.crimson = crimson;
		recipe.corruption = corruption;
		if (requiredTile >= 0)
		{
			recipe.requiredTile = requiredTile;
		}
	}
}
