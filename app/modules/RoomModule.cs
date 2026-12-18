
using Carter;
using HMSApi.app.models.Requests;
using HMSApi.app.models.Entities;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class RoomModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var rooms = app.MapGroup("/api/rooms")
            .WithTags("Rooms");

        rooms.MapGet("/", async (IRoomService service) =>
        {
            var result = await service.GetAllAsync();
            return Results.Ok(result);
        });

        rooms.MapGet("/{id:int}", async ( int id, IRoomService service) =>
        {
            var room = await service.GetByIdAsync(id);

            return room == null ? Results.NotFound(): Results.Ok(room);
        });

        rooms.MapPost("/", async ( CreateRoomRequest request, IRoomService service) =>
        {
            try
            {
                var room = await service.CreateAsync(request);
                return Results.Created($"/api/rooms/{room.Id}", room);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        rooms.MapPut("/{id:int}", async (int id, UpdateRoomRequest request, IRoomService service) =>
        {
            try
            {
                var room = await service.UpdateAsync(id, request);

                return room == null ? Results.NotFound(): Results.Ok(room);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

      
        rooms.MapDelete("/{id:int}", async ( int id, IRoomService service) =>
        {
            var deleted = await service.DeleteAsync(id);

            return deleted ? Results.NoContent()  : Results.NotFound();
        });

        rooms.MapGet("/filter", async ( RoomType? type, RoomStatus? status, IRoomService service) =>
        {
            var result = await service.FilterAsync(type, status);
            return Results.Ok(result);
        });
    }
}
