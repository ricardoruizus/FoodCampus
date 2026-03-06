using System;

namespace FoodCampus.src.Application.Exceptions;

public class RestaurantClosedException : BusinessRuleException
{
    public RestaurantClosedException(string restaurantName)
        : base($"The restaurant '{restaurantName}' is currently closed and cannot accept orders.") { }

    public RestaurantClosedException(string restaurantName, Exception innerException)
        : base($"The restaurant '{restaurantName}' is currently closed and cannot accept orders.", innerException) { }
}
