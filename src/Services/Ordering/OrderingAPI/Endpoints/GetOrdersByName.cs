
using Ordering.Application.Orders.Queries.GetOrdersByName;

namespace OrderingAPI.Endpoints
{
    public record GetOrdersByNameRespone(IEnumerable<OrderDto> Order);

    public class GetOrdersByName : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/{orderName}", async (string orderName, ISender sender) => 
            {
                var result = await sender.Send(new GetOrdersByNameQuery(orderName));

                var response = result.Adapt<GetOrdersByNameRespone>();

                return Results.Ok(response);

            })
            .WithName("GetOrdersByName")
            .Produces<GetOrdersByNameRespone>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithSummary("Get Orders By Name")
            .WithDescription("Get Orders By Name");
        }
    }
}
