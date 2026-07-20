namespace EndPoint_API.Constraints.Routing
{
    public class ULongRouteConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var value))
                return false;

            if (value == null)
                return false;

            return ulong.TryParse(Convert.ToString(value), out _);
        }
    }
}
