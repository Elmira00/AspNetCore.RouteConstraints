namespace AspNetCore.RouteConstraints.Constraints
{
    public class CustomConstraint : IRouteConstraint//mutleq bu  base interface'den torenmelidir.
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey,
            RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.ContainsKey(routeKey)) return false;

            var routeValue = values[routeKey]?.ToString();
            return !string.IsNullOrEmpty(routeValue) && routeValue.StartsWith("FC:");//burda qadaga qoyuruq ki meselen her deyer FC ile baslasin
        }
    }
}
