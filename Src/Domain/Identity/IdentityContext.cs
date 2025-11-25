#pragma warning disable SA1009 // Closing parenthesis should be spaced correctly

namespace Core.Domain.Identity
{
    public class IdentityContext : BaseIdentityContext
    {
        public IdentityContext(HttpContext? httpContext, IConfiguration configuration)
            : base(httpContext, configuration)
        {
        }

        public string Name { get; set; }

        public string? AvatarLink { get; set; }

        public string? RoleCode { get; set; }

        public Guid? CustomerId { get; set; }

        public Guid? StaffId { get; set; }

        public bool HasAnyScope(params string[] scopes)
        {
            if (scopes.IsNullOrEmpty()) return true;
            if (Scope.IsNullOrEmpty()) return false;
            return scopes.Any(x => Scope.Contains(x));
        }

        protected override void ParseData(IEnumerable<Claim> claims)
        {
            base.ParseData(claims);
            Name = claims.FindFirstValue(nameof(Name).ToCamelCase())!;
            AvatarLink = claims.FindFirstValue(nameof(AvatarLink).ToCamelCase());
            RoleCode = claims.FindFirstValue(nameof(RoleCode).ToCamelCase());

            var customerIdValue = claims.FindFirstValue("customerId");
            if (Guid.TryParse(customerIdValue, out var customerId))
            {
                CustomerId = customerId;
            }

            var staffIdValue = claims.FindFirstValue("staffId");
            if (Guid.TryParse(staffIdValue, out var staffId))
            {
                StaffId = staffId;
            }
        }
    }
}
