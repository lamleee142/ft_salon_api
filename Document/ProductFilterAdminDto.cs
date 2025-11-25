namespace PosFnB.Application.Dto.Admins.Product
{
    public class ProductFilterAdminDto : BaseFilterAdminDto<Domain.Entities.Product>
    {
        public BaseStringCustomFilterAdminDto? Code { get; set; }

        public BaseSelectCustomFilterAdminDto<ProductTypes>? Type { get; set; }

        public BaseSelectCustomFilterAdminDto<ProductStates>? State { get; set; }

        public BaseStringCustomFilterAdminDto? Name { get; set; }

        public BaseSelectCustomFilterAdminDto<Guid>? ProductCategory { get; set; }

        public BaseNumberCustomFilterAdminDto<decimal>? SalePrice { get; set; }

        [DisplayName("Sắp xếp")]
        public BaseSortingAdminDto? Sort { get; set; }

        [DisplayName("Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public override async Task<IQueryable<Domain.Entities.Product>> ToQueryable(IQueryable<Domain.Entities.Product> query, IServiceProvider serviceProvider)
        {
            var result = (await base.ToQueryable(query, serviceProvider))
                .WhereIf(Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Code!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Barcode!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Name.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.DescriptionHtml!.ToLower(), $"%{Keyword!.Trim().ToLower()}%") ||
                                                          EF.Functions.Like(x.Note!.ToLower(), $"%{Keyword!.Trim().ToLower()}%"));

            if (Type != null)
            {
                Type.Keyword = Type.Keyword?.Trim().ToLower();
                switch (Type.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => Type.Values!.Contains(x.Type));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !Type.Values!.Contains(x.Type));
                        break;
                    case SelectOperators.IsNull:
                        result = Enumerable.Empty<Domain.Entities.Product>().AsQueryable();
                        break;
                    case SelectOperators.IsNotNull:
                        break;
                    case SelectOperators.Contains:
                        result = result.WhereIf(Type.Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.Type.GetCodeValue().ToLower(), $"%{Type.Keyword}%"));
                        break;
                    case SelectOperators.NotContains:
                        result = result.WhereIf(Type.Keyword.IsNotNullOrEmpty(), x => !EF.Functions.Like(x.Type.GetCodeValue().ToLower(), $"%{Type.Keyword}%"));
                        break;
                }
            }

            if (State != null)
            {
                State.Keyword = State.Keyword?.Trim().ToLower();
                switch (State.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => State.Values!.Contains(x.State));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !State.Values!.Contains(x.State));
                        break;
                    case SelectOperators.IsNull:
                        result = Enumerable.Empty<Domain.Entities.Product>().AsQueryable();
                        break;
                    case SelectOperators.IsNotNull:
                        break;
                    case SelectOperators.Contains:
                        result = result.WhereIf(State.Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.State.GetCodeValue().ToLower(), $"%{State.Keyword}%"));
                        break;
                    case SelectOperators.NotContains:
                        result = result.WhereIf(State.Keyword.IsNotNullOrEmpty(), x => !EF.Functions.Like(x.State.GetCodeValue().ToLower(), $"%{State.Keyword}%"));
                        break;
                }
            }

            if (ProductCategory != null)
            {
                ProductCategory.Keyword = ProductCategory.Keyword?.Trim().ToLower();
                switch (ProductCategory.Operator)
                {
                    case SelectOperators.Is:
                        result = result.Where(x => ProductCategory.Values!.Contains(x.ProductCategoryId!.Value));
                        break;
                    case SelectOperators.IsNot:
                        result = result.Where(x => !ProductCategory.Values!.Contains(x.ProductCategoryId!.Value));
                        break;
                    case SelectOperators.IsNull:
                        result = Enumerable.Empty<Domain.Entities.Product>().AsQueryable();
                        break;
                    case SelectOperators.IsNotNull:
                        break;
                    case SelectOperators.Contains:
                        result = result.WhereIf(ProductCategory.Keyword.IsNotNullOrEmpty(), x => EF.Functions.Like(x.ProductCategory!.Name.ToLower(), $"%{ProductCategory.Keyword}%"));
                        break;
                    case SelectOperators.NotContains:
                        result = result.WhereIf(ProductCategory.Keyword.IsNotNullOrEmpty(), x => !EF.Functions.Like(x.ProductCategory!.Name.ToLower(), $"%{ProductCategory.Keyword}%"));
                        break;
                }
            }

            if (Code != null)
            {
                switch (Code.Operator)
                {
                    case StringOperators.Is:
                        result = result.Where(x => x.Code == Code.Value);
                        break;
                    case StringOperators.IsNot:
                        result = result.Where(x => x.Code != Code.Value);
                        break;
                    case StringOperators.IsNull:
                        result = result.Where(x => x.Code == null);
                        break;
                    case StringOperators.IsNotNull:
                        result = result.Where(x => x.Code != null);
                        break;
                    case StringOperators.Contains:
                        result = result.Where(x => x.Code!.Contains(Code.Value!));
                        break;
                    case StringOperators.NotContains:
                        result = result.Where(x => !x.Code!.Contains(Code.Value!));
                        break;
                }
            }

            if (Name != null)
            {
                switch (Name.Operator)
                {
                    case StringOperators.Is:
                        result = result.Where(x => x.Name == Name.Value);
                        break;
                    case StringOperators.IsNot:
                        result = result.Where(x => x.Name != Name.Value);
                        break;
                    case StringOperators.IsNull:
                        result = result.Where(x => x.Name == null);
                        break;
                    case StringOperators.IsNotNull:
                        result = result.Where(x => x.Name != null);
                        break;
                    case StringOperators.Contains:
                        result = result.Where(x => x.Name!.Contains(Name.Value!));
                        break;
                    case StringOperators.NotContains:
                        result = result.Where(x => !x.Name!.Contains(Name.Value!));
                        break;
                }
            }

            if (SalePrice != null)
            {
                switch (SalePrice.Operator)
                {
                    case NumberOperators.Equal:
                        result = result.Where(x => x.SalePrice == SalePrice.Value);
                        break;
                    case NumberOperators.NotEqual:
                        result = result.Where(x => x.SalePrice != SalePrice.Value);
                        break;
                    case NumberOperators.GreaterThan:
                        result = result.Where(x => x.SalePrice > SalePrice.Value);
                        break;
                    case NumberOperators.GreaterThanOrEqual:
                        result = result.Where(x => x.SalePrice >= SalePrice.Value);
                        break;
                    case NumberOperators.LessThan:
                        result = result.Where(x => x.SalePrice < SalePrice.Value);
                        break;
                    case NumberOperators.LessThanOrEqual:
                        result = result.Where(x => x.SalePrice <= SalePrice.Value);
                        break;
                    case NumberOperators.IsNull:
                        break;
                    case NumberOperators.IsNotNull:
                        break;
                    case NumberOperators.InRange:
                        if (SalePrice.Values != null)
                        {
                            result = result.Where(x => x.SalePrice >= SalePrice.Values.From && x.SalePrice <= SalePrice.Values.To);
                        }

                        break;
                    case NumberOperators.NotInRange:
                        if (SalePrice.Values != null)
                        {
                            result = result.Where(x => x.SalePrice < SalePrice.Values.From || x.SalePrice > SalePrice.Values.To);
                        }

                        break;
                }
            }

            if (Sort != null)
            {
                Sort.ColumnName = char.ToUpper(Sort.ColumnName[0]) + Sort.ColumnName.Substring(1);
                switch (Sort.Direction)
                {
                    case SortingDirections.Ascending:
                        result = result.OrderBy(p => EF.Property<Domain.Entities.Product>(p, Sort.ColumnName));
                        break;
                    case SortingDirections.Descending:
                        result = result.OrderByDescending(p => EF.Property<Domain.Entities.Product>(p, Sort.ColumnName));
                        break;
                }
            }

            return result;
        }
    }
}
