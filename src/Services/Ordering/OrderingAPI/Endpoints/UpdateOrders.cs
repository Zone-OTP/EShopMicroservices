
using Ordering.Application.Orders.Commands.UpdateOrder;

namespace OrderingAPI.Endpoints
{
    public record UpdateOrderRequest(OrderDto Order);
    public record UpdateOrderRespone(bool IsSuccess);

    public class UpdateOrders : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPatch("/orders", async (UpdateOrderRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateOrderCommand>();

                var result = await sender.Send(command);

                var response = result.Adapt<UpdateOrderRespone>();

                return Results.Ok(response);

            })
            .WithName("UpdateOrder")
            .Produces<UpdateOrderRespone>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Update Order")
            .WithDescription("UpdateOrder");
        }
    }
}
