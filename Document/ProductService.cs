namespace PosFnB.Application.Services
{
    public partial class ProductService : StrongService<Product>, IProductService
    {
        public async Task<IPaging<TResult>> GetPage<TResult>(ProductFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(Product.CreateAt),
                };
            }

            if (filter.ProductCategory != null && filter.ProductCategory.Values != null && filter.ProductCategory.Values.Any())
            {
                var productCategoryIds = filter.ProductCategory.Values;
                var allProductCategoryIds = new HashSet<Guid>();
                foreach (var productCategoryId in productCategoryIds)
                {
                    var childrenProductCategory = await ProductCategoryService.GetAllChildren(productCategoryId);
                    allProductCategoryIds.Add(productCategoryId);
                    foreach (var child in childrenProductCategory.Select(x => x.Id))
                        allProductCategoryIds.Add(child);
                }

                filter.ProductCategory.Operator = SelectOperators.Is;
                filter.ProductCategory.Values = allProductCategoryIds.ToList();
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
           where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Product> Create(ProductCreateDataAdminDto input)
        {
            if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code!.ToUpper();
                var productByCode = await IsExistedCode(null, input.Code);
                if (productByCode)
                    throw new InputDataException($"Mã sản phẩm đã tồn tại");
            }

            var product = await CreateWithMapper<Product>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, input.Code);
                e.Fullname = input.Name;
                e.NameNoAccent = input.Name.ClearVietnameseCase().ToLower();
            });
            return product;
        }

        public async Task<Product> BundleCreate(ProductBundleCreateDataAdminDto input)
        {
            var product = await Create(input.Product);

            if (product == null)
                throw new InputDataException("Không thể tạo sản phẩm");

            if (input.ProductMedias != null && input.ProductMedias.Any())
            {
                foreach (var productMedia in input.ProductMedias)
                {
                    productMedia.ProductId = product.Id;
                }

                await ProductMediaService.BulkCreate(input.ProductMedias);
            }

            if (input.ProductAttributeValues == null || !input.ProductAttributeValues.Any())
                throw new InputDataException("Danh sách giá trị thuộc tính sản phẩm là bắt buộc");

            foreach (var productAttributeValue in input.ProductAttributeValues)
            {
                productAttributeValue.ProductId = product.Id;
            }

            await ProductAttributeValueService.BulkCreate(input.ProductAttributeValues);

            if (product.Type == ProductTypes.Combo)
            {
                if (input.ProductComboItems != null && input.ProductComboItems.Any())
                {
                    foreach (var productComboItem in input.ProductComboItems)
                    {
                        productComboItem.ProductId = product.Id;
                    }

                    await ProductComboItemService.BulkCreate(input.ProductComboItems);
                }

                if (input.ProductComboOptionGroups != null && input.ProductComboOptionGroups.Any())
                {
                    foreach (var productComboOptionGroup in input.ProductComboOptionGroups)
                    {
                        productComboOptionGroup.ComboOptionGroup.ProductId = product.Id;
                    }

                    await ProductComboOptionGroupService.BulkBundleCreate(input.ProductComboOptionGroups);
                }
            }

            if (input.ProductToppings != null && input.ProductToppings.Any())
            {
                foreach (var productTopping in input.ProductToppings)
                {
                    productTopping.ProductId = product.Id;
                }

                await ProductToppingService.BulkCreate(input.ProductToppings);
            }

            if (input.Recipes != null && input.Recipes.Any())
            {
                foreach (var recipe in input.Recipes)
                {
                    recipe.ProductId = product.Id;
                }

                await RecipeService.BulkCreate(input.Recipes);
            }

            List<Guid> siteIdsToCreate = new List<Guid>();
            if (!input.ApplyToAllSites.HasValue)
                throw new InputDataException("Vui lòng chọn chi nhánh để áp dụng cho sản phẩm");

            if (input.ApplyToAllSites == true)
            {
                var allSites = await Db.Site.WhereNotDeleted().ToListAsync();
                siteIdsToCreate = allSites.Select(s => s.Id).ToList();
            }
            else
            {
                if (input.SiteIds == null || !input.SiteIds.Any())
                    throw new InputDataException("Danh sách chi nhánh áp dụng là bắt buộc khi không áp dụng cho tất cả chi nhánh");

                foreach (var siteId in input.SiteIds)
                {
                    var site = await SiteService.GetFirstById(siteId);
                    if (site == null)
                        throw new InputDataException($"Chi nhánh với Id {siteId} không tồn tại");
                }

                siteIdsToCreate = input.SiteIds;
            }

            if (siteIdsToCreate.Any())
            {
                var productSites = siteIdsToCreate.Select(siteId => new ProductSiteCreateDataAdminDto
                {
                    SiteId = siteId,
                    ProductId = product.Id,
                    State = ProductStates.Active,
                }).ToList();

                await ProductSiteService.BulkCreate(productSites);
            }

            await Db.SaveChangesAsync();
            return product;
        }

        public async Task<Product> Update(Guid id, ProductUpdateDataAdminDto input)
        {
            var product = await GetFirstById(id);
            if (product == null)
                throw new InputDataException($"Sản phẩm với Id {id} không tồn tại");

            var originalCode = input.Code;

            input.Name ??= product.Name;
            input.Code ??= product.Code;
            input.Type ??= product.Type;
            input.SalePrice ??= product.SalePrice;
            input.ProductCategoryId ??= product.ProductCategoryId;
            input.Tag ??= product.Tag;

            if (originalCode.IsNotNullOrEmpty() && originalCode != product.Code)
            {
                input.Code = originalCode.ToUpper();
                var productByCode = await IsExistedCode(id, input.Code);
                if (productByCode)
                    throw new InputDataException($"Mã sản phẩm đã tồn tại");
            }
            else if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code.ToUpper();
            }

            await UpdateWithMapper(product, input, e =>
            {
                e.Fullname = input.Name;
            });
            return product;
        }

        public async Task<Product> BundleUpdate(Guid id, ProductBundleUpdateDataAdminDto input)
        {
            var product = await Update(id, input.Product);

            if (product == null)
                throw new InputDataException("Không thể cập nhật sản phẩm");

            if (input.ProductMedias != null)
            {
                var existingMedias = await Db.ProductMedia
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputIds = input.ProductMedias
                    .Where(x => x.Id.HasValue)
                    .Select(x => x.Id!.Value)
                    .ToHashSet();

                var idsToSoftDelete = existingMedias
                    .Where(x => !inputIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (idsToSoftDelete.Any())
                {
                    await Db.ProductMedia
                        .Where(x => idsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var mediasToCreate = new List<ProductMediaCreateDataAdminDto>();

                foreach (var dto in input.ProductMedias)
                {
                    if (dto.Id.HasValue)
                    {
                        var existing = existingMedias.FirstOrDefault(x => x.Id == dto.Id.Value);
                        if (existing != null)
                        {
                            existing.MimeType = dto.MimeType ?? string.Empty;
                            existing.MediaUrl = dto.MediaUrl ?? string.Empty;
                            existing.Priority = dto.Priority ?? 1;
                            Db.ProductMedia.Update(existing);
                        }
                    }
                    else
                    {
                        mediasToCreate.Add(new ProductMediaCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            MimeType = dto.MimeType ?? string.Empty,
                            MediaUrl = dto.MediaUrl ?? string.Empty,
                            Priority = dto.Priority ?? 1,
                        });
                    }
                }

                if (mediasToCreate.Any())
                {
                    await ProductMediaService.BulkCreate(mediasToCreate);
                }
            }

            if (input.ProductAttributeValues != null)
            {
                var existingAttributeValues = await Db.ProductAttributeValue
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputIds = input.ProductAttributeValues
                    .Where(x => x.Id.HasValue)
                    .Select(x => x.Id!.Value)
                    .ToHashSet();

                var idsToSoftDelete = existingAttributeValues
                    .Where(x => !inputIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (idsToSoftDelete.Any())
                {
                    await Db.ProductAttributeValue
                        .Where(x => idsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var attributeValuesToCreate = new List<ProductAttributeValueCreateDataAdminDto>();

                foreach (var dto in input.ProductAttributeValues)
                {
                    if (dto.Id.HasValue)
                    {
                        var existing = existingAttributeValues.FirstOrDefault(x => x.Id == dto.Id.Value);
                        if (existing != null)
                        {
                            existing.AttributeId = dto.AttributeId;
                            existing.Code = dto.Code;
                            existing.Value = dto.Value;
                            existing.AdjustPrice = dto.AdjustPrice;
                            existing.IsRequired = dto.IsRequired ?? false;
                            existing.IsTerminalProduct = dto.IsTerminalProduct ?? false;
                            Db.ProductAttributeValue.Update(existing);
                        }

                    }
                    else
                    {
                        attributeValuesToCreate.Add(new ProductAttributeValueCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            AttributeId = dto.AttributeId,
                            Code = dto.Code,
                            Name = dto.Name,
                            Value = dto.Value,
                            AdjustPrice = dto.AdjustPrice,
                            IsRequired = dto.IsRequired,
                            IsTerminalProduct = dto.IsTerminalProduct,
                        });
                    }
                }

                if (attributeValuesToCreate.Any())
                {
                    await ProductAttributeValueService.BulkCreate(attributeValuesToCreate);
                }
            }

            if (product.Type == ProductTypes.Combo && input.ProductComboItems != null)
            {
                var existingComboItems = await Db.ProductComboItem
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputIds = input.ProductComboItems
                    .Where(x => x.Id.HasValue)
                    .Select(x => x.Id!.Value)
                    .ToHashSet();

                var idsToSoftDelete = existingComboItems
                    .Where(x => !inputIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (idsToSoftDelete.Any())
                {
                    await Db.ProductComboItem
                        .Where(x => idsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var comboItemsToCreate = new List<ProductComboItemCreateDataAdminDto>();

                foreach (var dto in input.ProductComboItems)
                {
                    if (!dto.ProductAttributeValueId.HasValue)
                        throw new InputDataException("ProductAttributeValueId là bắt buộc");

                    if (dto.Id.HasValue)
                    {
                        var existing = existingComboItems.FirstOrDefault(x => x.Id == dto.Id.Value);
                        if (existing != null)
                        {
                            existing.ProductAttributeValueId = dto.ProductAttributeValueId.Value;
                            existing.ComboId = dto.ComboId;
                            existing.Quantity = dto.Quantity ?? 0;
                            existing.IsGift = dto.IsGift ?? false;
                            Db.ProductComboItem.Update(existing);
                        }

                    }
                    else
                    {
                        // Collect để create
                        comboItemsToCreate.Add(new ProductComboItemCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            ProductAttributeValueId = dto.ProductAttributeValueId,
                            ComboId = dto.ComboId,
                            Quantity = dto.Quantity ?? 0,
                            IsGift = dto.IsGift ?? false,
                        });
                    }
                }

                if (comboItemsToCreate.Any())
                {
                    await ProductComboItemService.BulkCreate(comboItemsToCreate);
                }
            }

            if (product.Type == ProductTypes.Combo && input.ProductComboOptionGroups != null)
            {
                var existingOptionGroups = await Db.ProductComboOptionGroup
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var existingGroupIds = existingOptionGroups.Select(x => x.Id).ToList();
                var allExistingItems = await Db.ProductComboOptionItem
                    .Where(x => existingGroupIds.Contains(x.ComboGroupId))
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputGroupIds = input.ProductComboOptionGroups
                    .Where(x => x.ComboOptionGroup.Id.HasValue)
                    .Select(x => x.ComboOptionGroup.Id!.Value)
                    .ToHashSet();

                var groupIdsToSoftDelete = existingOptionGroups
                    .Where(x => !inputGroupIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (groupIdsToSoftDelete.Any())
                {
                    await Db.ProductComboOptionGroup
                        .Where(x => groupIdsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));

                    await Db.ProductComboOptionItem
                        .Where(x => groupIdsToSoftDelete.Contains(x.ComboGroupId))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var allItemIdsToSoftDelete = new List<Guid>();

                foreach (var groupDto in input.ProductComboOptionGroups)
                {
                    Guid groupId;

                    if (groupDto.ComboOptionGroup.Id.HasValue)
                    {
                        var existingGroup = existingOptionGroups.FirstOrDefault(x => x.Id == groupDto.ComboOptionGroup.Id.Value);
                        if (existingGroup != null)
                        {
                            groupId = existingGroup.Id;

                            existingGroup.Name = groupDto.ComboOptionGroup.Name ?? "Nhóm mặc định";
                            existingGroup.Priority = groupDto.ComboOptionGroup.Priority ?? 1;
                            existingGroup.MinSelection = groupDto.ComboOptionGroup.MinSelection ?? 0;
                            existingGroup.MaxSelection = groupDto.ComboOptionGroup.MaxSelection ?? 1;
                            existingGroup.IsRequired = groupDto.ComboOptionGroup.IsRequired ?? false;
                            existingGroup.Note = groupDto.ComboOptionGroup.Note;
                            Db.ProductComboOptionGroup.Update(existingGroup);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        var newGroupDto = new ProductComboOptionGroupCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            Name = groupDto.ComboOptionGroup.Name ?? "Nhóm mặc định",
                            Priority = groupDto.ComboOptionGroup.Priority ?? 1,
                            MinSelection = groupDto.ComboOptionGroup.MinSelection ?? 0,
                            MaxSelection = groupDto.ComboOptionGroup.MaxSelection ?? 1,
                            IsRequired = groupDto.ComboOptionGroup.IsRequired ?? false,
                            Note = groupDto.ComboOptionGroup.Note,
                        };
                        var newGroup = await ProductComboOptionGroupService.Create(newGroupDto);
                        groupId = newGroup.Id;
                    }

                    if (groupDto.ComboOptionGroupItems != null)
                    {
                        var existingItems = allExistingItems
                            .Where(x => x.ComboGroupId == groupId)
                            .ToList();

                        var inputItemIds = groupDto.ComboOptionGroupItems
                            .Where(x => x.Id.HasValue)
                            .Select(x => x.Id!.Value)
                            .ToHashSet();

                        var itemIdsToSoftDelete = existingItems
                            .Where(x => !inputItemIds.Contains(x.Id))
                            .Select(x => x.Id)
                            .ToList();

                        allItemIdsToSoftDelete.AddRange(itemIdsToSoftDelete);

                        foreach (var itemDto in groupDto.ComboOptionGroupItems)
                        {
                            if (!itemDto.ProductAttributeValueId.HasValue)
                                throw new InputDataException("ProductAttributeValueId là bắt buộc");

                            if (itemDto.Id.HasValue)
                            {
                                var existingItem = existingItems.FirstOrDefault(x => x.Id == itemDto.Id.Value);
                                if (existingItem != null)
                                {
                                    existingItem.ProductAttributeValueId = itemDto.ProductAttributeValueId.Value;
                                    existingItem.ProductName = itemDto.ProductName;
                                    existingItem.AdjustPrice = itemDto.AdjustPrice;
                                    existingItem.IsDefault = itemDto.IsDefault;
                                    Db.ProductComboOptionItem.Update(existingItem);
                                }
                            }
                            else
                            {
                                var newItem = new ProductComboOptionItem
                                {
                                    ComboGroupId = groupId,
                                    ProductAttributeValueId = itemDto.ProductAttributeValueId.Value,
                                    ProductName = itemDto.ProductName,
                                    AdjustPrice = itemDto.AdjustPrice,
                                    IsDefault = itemDto.IsDefault,
                                };
                                await Db.ProductComboOptionItem.AddAsync(newItem);
                            }
                        }
                    }
                }

                if (allItemIdsToSoftDelete.Any())
                {
                    await Db.ProductComboOptionItem
                        .Where(x => allItemIdsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }
            }

            if (input.ProductToppings != null)
            {
                var existingToppings = await Db.ProductTopping
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputIds = input.ProductToppings
                    .Where(x => x.Id.HasValue)
                    .Select(x => x.Id!.Value)
                    .ToHashSet();

                var idsToSoftDelete = existingToppings
                    .Where(x => !inputIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (idsToSoftDelete.Any())
                {
                    await Db.ProductTopping
                        .Where(x => idsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var toppingsToCreate = new List<ProductToppingCreateDataAdminDto>();

                foreach (var dto in input.ProductToppings)
                {
                    if (!dto.ToppingId.HasValue)
                        throw new InputDataException("ToppingId là bắt buộc");

                    if (dto.Id.HasValue)
                    {
                        var existing = existingToppings.FirstOrDefault(x => x.Id == dto.Id.Value);
                        if (existing != null)
                        {
                            existing.ToppingId = dto.ToppingId.Value;
                            existing.AdjustPrice = dto.AdjustPrice ?? 0;
                            existing.MinQuantity = dto.MinQuantity ?? 0;
                            existing.MaxQuantity = dto.MaxQuantity ?? 0;
                            existing.IsRequired = dto.IsRequired ?? false;
                            existing.DefaultValue = dto.DefaultValue;
                            Db.ProductTopping.Update(existing);
                        }
                    }
                    else
                    {
                        toppingsToCreate.Add(new ProductToppingCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            ToppingId = dto.ToppingId.Value,
                            AdjustPrice = dto.AdjustPrice ?? 0,
                            MinQuantity = dto.MinQuantity ?? 0,
                            MaxQuantity = dto.MaxQuantity ?? 0,
                            IsRequired = dto.IsRequired,
                            DefaultValue = dto.DefaultValue,
                        });
                    }
                }

                if (toppingsToCreate.Any())
                {
                    await ProductToppingService.BulkCreate(toppingsToCreate);
                }
            }

            if (input.Recipes != null)
            {
                var existingRecipes = await Db.Recipe
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ToListAsync();

                var inputIds = input.Recipes
                    .Where(x => x.Id.HasValue)
                    .Select(x => x.Id!.Value)
                    .ToHashSet();

                var idsToSoftDelete = existingRecipes
                    .Where(x => !inputIds.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToList();

                if (idsToSoftDelete.Any())
                {
                    await Db.Recipe
                        .Where(x => idsToSoftDelete.Contains(x.Id))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
                }

                var recipesToCreate = new List<RecipeCreateDataAdminDto>();

                foreach (var dto in input.Recipes)
                {
                    if (dto.Id.HasValue)
                    {
                        var existing = existingRecipes.FirstOrDefault(x => x.Id == dto.Id.Value);
                        if (existing != null)
                        {
                            existing.SubProductId = dto.SubProductId;
                            existing.FormulaText = dto.FormulaText;
                            Db.Recipe.Update(existing);
                        }
                    }
                    else
                    {
                        recipesToCreate.Add(new RecipeCreateDataAdminDto
                        {
                            ProductId = product.Id,
                            SubProductId = dto.SubProductId,
                            FormulaText = dto.FormulaText,
                        });
                    }
                }

                if (recipesToCreate.Any())
                {
                    await RecipeService.BulkCreate(recipesToCreate);
                }
            }

            if (input.ApplyToAllSites.HasValue || input.SiteIds != null)
            {
                var existingProductSites = await Db.ProductSite
                    .Where(x => x.ProductId == product.Id)
                    .ToListAsync();

                if (existingProductSites.Any())
                {
                    Db.ProductSite.RemoveRange(existingProductSites);
                }

                List<Guid> siteIdsToCreate = new List<Guid>();

                if (input.ApplyToAllSites == true)
                {
                    var allSites = await Db.Site.WhereNotDeleted().ToListAsync();
                    siteIdsToCreate = allSites.Select(s => s.Id).ToList();
                }
                else if (input.SiteIds != null && input.SiteIds.Any())
                {
                    var existingSiteIds = await Db.Site
                        .Where(x => input.SiteIds.Contains(x.Id))
                        .WhereNotDeleted()
                        .Select(x => x.Id)
                        .ToListAsync();

                    var invalidSiteIds = input.SiteIds.Except(existingSiteIds).ToList();
                    if (invalidSiteIds.Any())
                    {
                        throw new InputDataException($"Chi nhánh với Id {string.Join(", ", invalidSiteIds)} không tồn tại");
                    }

                    siteIdsToCreate = input.SiteIds;
                }

                if (siteIdsToCreate.Any())
                {
                    var productSites = siteIdsToCreate.Select(siteId => new ProductSite
                    {
                        SiteId = siteId,
                        ProductId = product.Id,
                        State = ProductStates.Active,
                    }).ToList();

                    await Db.ProductSite.AddRangeAsync(productSites);
                }
            }

            await Db.SaveChangesAsync();
            return product;
        }

        public async Task<Product> Delete(ProductDeleteDataAdminDto input)
        {
            var product = await GetFirstById(input.ProductId);
            if (product == null)
                throw new InputDataException($"Sản phẩm với Id {input.ProductId} không tồn tại");

            if (input.ApplyToAllSites == true)
            {
                await Db.ProductSite
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeleteAt, DateTime.UtcNow));
            }
            else if (input.ApplyToAllSites == false)
            {
                if (input.SiteIds == null || !input.SiteIds.Any())
                    throw new InputDataException("SiteIds là bắt buộc khi ApplyToAllSites = false");

                var existingSiteIds = await Db.Site
                    .Where(x => input.SiteIds.Contains(x.Id))
                    .WhereNotDeleted()
                    .Select(x => x.Id)
                    .ToListAsync();

                var invalidSiteIds = input.SiteIds.Except(existingSiteIds).ToList();
                if (invalidSiteIds.Any())
                {
                    throw new InputDataException($"Chi nhánh với Id {string.Join(", ", invalidSiteIds)} không tồn tại");
                }

                var productSitesToDelete = await Db.ProductSite
                    .Where(x => x.ProductId == product.Id && input.SiteIds.Contains(x.SiteId))
                    .WhereNotDeleted()
                    .ToListAsync();

                if (productSitesToDelete.Any())
                {
                    Db.ProductSite.RemoveRange(productSitesToDelete);
                }
            }
            else
            {
                return await SoftDelete<Product>(input.ProductId);
            }

            await Db.SaveChangesAsync();
            return product;
        }

        public async Task<Product> Active(ProductActiveDataAdminDto input)
        {
            var product = await GetFirstById(input.ProductId);
            if (product == null)
                throw new InputDataException($"Sản phẩm với Id {input.ProductId} không tồn tại");

            if (input.ApplyToAllSites == true)
            {
                await Db.ProductSite
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.State, ProductStates.Active));
            }
            else if (input.ApplyToAllSites == false)
            {
                if (input.SiteIds == null || !input.SiteIds.Any())
                    throw new InputDataException("SiteIds là bắt buộc khi ApplyToAllSites = false");

                var existingSiteIds = await Db.Site
                    .Where(x => input.SiteIds.Contains(x.Id))
                    .WhereNotDeleted()
                    .Select(x => x.Id)
                    .ToListAsync();

                var invalidSiteIds = input.SiteIds.Except(existingSiteIds).ToList();
                if (invalidSiteIds.Any())
                {
                    throw new InputDataException($"Chi nhánh với Id {string.Join(", ", invalidSiteIds)} không tồn tại");
                }

                await Db.ProductSite
                    .Where(x => x.ProductId == product.Id && input.SiteIds.Contains(x.SiteId))
                    .WhereNotDeleted()
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.State, ProductStates.Active));
            }
            else
            {
                product.State = ProductStates.Active;
                await Db.SaveChangesAsync();
                return await Update(product);
            }

            await Db.SaveChangesAsync();
            return product;
        }

        public async Task<Product> Inactive(ProductInActiveDataAdminDto input)
        {
            var product = await GetFirstById(input.ProductId);
            if (product == null)
                throw new InputDataException($"Sản phẩm với Id {input.ProductId} không tồn tại");

            if (input.ApplyToAllSites == true)
            {
                await Db.ProductSite
                    .Where(x => x.ProductId == product.Id)
                    .WhereNotDeleted()
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.State, ProductStates.Inactive));
            }
            else if (input.ApplyToAllSites == false)
            {
                if (input.SiteIds == null || !input.SiteIds.Any())
                    throw new InputDataException("SiteIds là bắt buộc khi ApplyToAllSites = false");

                var existingSiteIds = await Db.Site
                    .Where(x => input.SiteIds.Contains(x.Id))
                    .WhereNotDeleted()
                    .Select(x => x.Id)
                    .ToListAsync();

                var invalidSiteIds = input.SiteIds.Except(existingSiteIds).ToList();
                if (invalidSiteIds.Any())
                {
                    throw new InputDataException($"Chi nhánh với Id {string.Join(", ", invalidSiteIds)} không tồn tại");
                }

                await Db.ProductSite
                    .Where(x => x.ProductId == product.Id && input.SiteIds.Contains(x.SiteId))
                    .WhereNotDeleted()
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.State, ProductStates.Inactive));
            }
            else
            {
                product.State = ProductStates.Inactive;
                await Db.SaveChangesAsync();
                return await Update(product);
            }

            await Db.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> GetFirstOrDefaultByCode(string code)
        {
            var product = await Db.Product.Where(x => x.Code == code).FirstOrDefaultAsync();
            return product;
        }

        public async Task<bool> IsExistedCode(Guid? id, string code)
        {
            code = code.ToUpper();
            var productByCode = await GetFirstOrDefaultByCode(code);
            if (!id.HasValue)
                return productByCode != null;
            return false;
        }
    }
}
