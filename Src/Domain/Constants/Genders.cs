namespace Core.Domain.Constants
{
    public enum Genders
    {
        [Description("Nam")]
        [CodeValue("Male")]
        Male = 1,

        [Description("Nữ")]
        [CodeValue("Female")]
        Female = 2,

        [Description("Khác")]
        [CodeValue("Orther")]
        Orther = -1,
    }
}
