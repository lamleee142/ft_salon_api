namespace Core.Application.Helpers
{
    public static class FormDataHelper
    {
        public static Dictionary<string, string> ToFormData(this object obj)
        {
            var dict = new Dictionary<string, string>();

            var props = obj.GetType().GetProperties();

            foreach (var prop in props)
            {
                var value = prop.GetValue(obj);
                if (value == null) continue;

                var attr = prop.GetCustomAttributes(typeof(Newtonsoft.Json.JsonPropertyAttribute), false)
                               .FirstOrDefault() as Newtonsoft.Json.JsonPropertyAttribute;

                var key = attr?.PropertyName ?? prop.Name;

                dict[key] = value.ToString() !;
            }

            return dict;
        }
    }
}
